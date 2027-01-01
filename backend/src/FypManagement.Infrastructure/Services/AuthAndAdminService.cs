using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Infrastructure.Services;

public sealed class AuthAndAdminService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ICurrentUser currentUser,
    IAuditWriter audit,
    INotificationSender notificationSender,
    ISystemClock clock) : IAuthService
{
    public async Task<CurrentUserDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["email"] = ["Email and password are required."]
            });
        }

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive)
        {
            audit.Add("auth.login_failed", "User", request.Email.Trim(), AuditOutcome.Denied, "Invalid credentials or inactive account.", user?.Id);
            await db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessAppException("Invalid email or password.");
        }

        var signInResult = await signInManager.PasswordSignInAsync(user, request.Password, isPersistent: false, lockoutOnFailure: true);
        if (signInResult.IsLockedOut)
        {
            audit.Add("auth.lockout", "User", user.Id.ToString(), AuditOutcome.Denied, "Account locked out after repeated failed sign-in attempts.", user.Id);
            await db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessAppException("Account is temporarily locked due to repeated failed attempts. Try again later.");
        }

        if (!signInResult.Succeeded)
        {
            audit.Add("auth.login_failed", "User", user.Id.ToString(), AuditOutcome.Denied, "Failed sign-in attempt.", user.Id);
            await db.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessAppException("Invalid email or password.");
        }

        audit.Add("auth.login", "User", user.Id.ToString(), AuditOutcome.Succeeded, "User signed in.", user.Id);
        await db.SaveChangesAsync(cancellationToken);

        return await BuildCurrentUserDtoAsync(user, cancellationToken);
    }

    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId;
        await signInManager.SignOutAsync();
        if (userId.HasValue)
        {
            audit.Add("auth.logout", "User", userId.Value.ToString(), AuditOutcome.Succeeded, "User signed out.", userId);
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        // Always return generic message to avoid account enumeration.
        const string genericMessage = "If an active account matches that email address, a password reset link has been sent.";

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return new ForgotPasswordResponse(genericMessage, null);
        }

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive)
        {
            return new ForgotPasswordResponse(genericMessage, null);
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        await notificationSender.SendAsync(user.Email!, "ProMent Password Reset", $"Use this single-use token to reset your password: {token}", cancellationToken);

        audit.Add("auth.password_reset_requested", "User", user.Id.ToString(), AuditOutcome.Succeeded, "Password reset token issued.", user.Id);
        await db.SaveChangesAsync(cancellationToken);

        var isDev = string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development", StringComparison.OrdinalIgnoreCase);
        return new ForgotPasswordResponse(genericMessage, isDev ? token : null);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token) || string.IsNullOrWhiteSpace(request.NewPassword))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["password"] = ["Email, token, and new password are required."]
            });
        }

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !user.IsActive)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["token"] = ["Invalid or expired password reset token."]
            });
        }

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.GroupBy(e => e.Code).ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
            throw new ValidationFailedException(errors, "Password reset failed.");
        }

        audit.Add("auth.password_reset_completed", "User", user.Id.ToString(), AuditOutcome.Succeeded, "Password reset completed.", user.Id);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var user = await RequireCurrentUserEntityAsync();
        return await BuildCurrentUserDtoAsync(user, cancellationToken);
    }

    public async Task<CurrentUserDto> UpdateMyProfileAsync(UpdateMyProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await RequireCurrentUserEntityAsync();

        if (!string.IsNullOrWhiteSpace(request.FullName))
        {
            user.FullName = request.FullName.Trim();
            await userManager.UpdateAsync(user);
        }

        var student = await db.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken);
        if (student is not null)
        {
            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                student.FullName = request.FullName.Trim();
            }

            if (request.ContactPhone is not null)
            {
                student.ContactPhone = request.ContactPhone.Trim();
            }
        }

        var supervisor = await db.SupervisorProfiles.FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken);
        if (supervisor is not null)
        {
            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                supervisor.FullName = request.FullName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.ExpertiseSummary))
            {
                supervisor.ExpertiseSummary = request.ExpertiseSummary.Trim();
            }
        }

        audit.Add("user.profile_updated", "User", user.Id.ToString(), AuditOutcome.Succeeded, "User updated own profile.", user.Id);
        await db.SaveChangesAsync(cancellationToken);

        return await BuildCurrentUserDtoAsync(user, cancellationToken);
    }

    public async Task<PagedResponse<AdminUserDto>> ListUsersAsync(PaginationQuery query, string? search, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInAnyRole(SystemRoles.SystemAdmin, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException();
        }

        var pq = query.Normalize();
        var usersQuery = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            usersQuery = usersQuery.Where(u => u.FullName.ToLower().Contains(term) || (u.Email != null && u.Email.ToLower().Contains(term)));
        }

        var total = await usersQuery.CountAsync(cancellationToken);
        var users = await usersQuery
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Id)
            .Skip((pq.Page - 1) * pq.PageSize)
            .Take(pq.PageSize)
            .ToListAsync(cancellationToken);

        var items = new List<AdminUserDto>(users.Count);
        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            items.Add(new AdminUserDto(u.Id, u.Email ?? string.Empty, u.FullName, u.IsActive, roles.OrderBy(r => r).ToArray(), u.CreatedAtUtc));
        }

        return PagedResponse<AdminUserDto>.Create(items, pq.Page, pq.PageSize, total, currentUser.CorrelationId);
    }

    public async Task<AdminUserDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInRole(SystemRoles.SystemAdmin))
        {
            throw new ForbiddenException("Only System Administrators can activate or deactivate accounts.");
        }

        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException("User account not found.");

        if (user.Id == currentUser.UserId && !request.IsActive)
        {
            throw new ConflictException("Administrators cannot deactivate their own active account.", "self_deactivation_blocked");
        }

        user.IsActive = request.IsActive;
        if (!request.IsActive)
        {
            user.LockoutEnd = clock.UtcNow.AddYears(100);
        }
        else
        {
            user.LockoutEnd = null;
        }

        await userManager.UpdateAsync(user);
        audit.Add(
            request.IsActive ? "admin.user_activated" : "admin.user_deactivated",
            "User",
            user.Id.ToString(),
            AuditOutcome.Succeeded,
            $"Set IsActive={request.IsActive}. Reason: {request.Reason ?? "N/A"}");
        await db.SaveChangesAsync(cancellationToken);

        var roles = await userManager.GetRolesAsync(user);
        return new AdminUserDto(user.Id, user.Email ?? string.Empty, user.FullName, user.IsActive, roles.OrderBy(r => r).ToArray(), user.CreatedAtUtc);
    }

    public async Task<AdminUserDto> UpdateUserRolesAsync(Guid userId, UpdateUserRolesRequest request, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsInRole(SystemRoles.SystemAdmin))
        {
            throw new ForbiddenException("Only System Administrators can assign roles.");
        }

        var user = await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException("User account not found.");

        var requestedRoles = request.Roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (requestedRoles.Length == 0 || requestedRoles.Any(r => !SystemRoles.All.Contains(r)))
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["roles"] = [$"Roles must be one or more of: {string.Join(", ", SystemRoles.All)}."]
            });
        }

        // Separation of duties (SRS §3.1): SystemAdmin cannot self-grant academic roles.
        if (user.Id == currentUser.UserId && requestedRoles.Any(r => r != SystemRoles.SystemAdmin))
        {
            throw new ForbiddenException("System Administrators cannot self-grant academic review or grading roles.");
        }

        var existingRoles = await userManager.GetRolesAsync(user);
        var toRemove = existingRoles.Except(requestedRoles, StringComparer.Ordinal).ToArray();
        var toAdd = requestedRoles.Except(existingRoles, StringComparer.Ordinal).ToArray();

        if (toRemove.Length > 0)
        {
            await userManager.RemoveFromRolesAsync(user, toRemove);
        }

        if (toAdd.Length > 0)
        {
            await userManager.AddToRolesAsync(user, toAdd);
        }

        audit.Add(
            "admin.roles_updated",
            "User",
            user.Id.ToString(),
            AuditOutcome.Succeeded,
            $"Roles updated to [{string.Join(", ", requestedRoles)}]. Reason: {request.Reason ?? "N/A"}");
        await db.SaveChangesAsync(cancellationToken);

        return new AdminUserDto(user.Id, user.Email ?? string.Empty, user.FullName, user.IsActive, requestedRoles.OrderBy(r => r).ToArray(), user.CreatedAtUtc);
    }

    private async Task<ApplicationUser> RequireCurrentUserEntityAsync()
    {
        if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
        {
            throw new UnauthorizedAccessAppException();
        }

        var user = await userManager.FindByIdAsync(currentUser.UserId.Value.ToString());
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessAppException();
        }

        return user;
    }

    private async Task<CurrentUserDto> BuildCurrentUserDtoAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var roles = await userManager.GetRolesAsync(user);

        var student = await db.StudentProfiles.AsNoTracking()
            .Include(s => s.Program)
            .FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken);

        var supervisor = await db.SupervisorProfiles.AsNoTracking()
            .Include(s => s.Department)
            .FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken);

        var activeSupCount = supervisor is null
            ? 0
            : await db.SupervisorAllocations.AsNoTracking()
                .CountAsync(a => a.SupervisorProfileId == supervisor.Id && a.IsActive, cancellationToken);

        return new CurrentUserDto(
            user.Id,
            user.Email ?? string.Empty,
            user.FullName,
            user.IsActive,
            roles.OrderBy(r => r).ToArray(),
            student is null
                ? null
                : new StudentProfileDto(
                    student.Id,
                    student.UserId,
                    student.StudentNumber,
                    student.FullName,
                    student.Email,
                    student.ProgramId,
                    student.Program?.Code ?? string.Empty,
                    student.Cohort,
                    student.ContactPhone),
            supervisor is null
                ? null
                : new SupervisorProfileDto(
                    supervisor.Id,
                    supervisor.UserId,
                    supervisor.DepartmentId,
                    supervisor.Department?.Name ?? string.Empty,
                    supervisor.FullName,
                    supervisor.Email,
                    supervisor.ExpertiseSummary,
                    supervisor.MaxCapacity,
                    activeSupCount));
    }
}
