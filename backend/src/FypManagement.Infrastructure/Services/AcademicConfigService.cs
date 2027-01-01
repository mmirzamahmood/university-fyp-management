using FypManagement.Application.Common;
using FypManagement.Application.Contracts;
using FypManagement.Application.Services;
using FypManagement.Domain.Entities;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;
using FypManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FypManagement.Infrastructure.Services;

public sealed class AcademicConfigService(
    ApplicationDbContext db,
    ICurrentUser currentUser,
    IAuditWriter audit) : IAcademicConfigService
{
    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default) =>
        await db.Departments.AsNoTracking()
            .OrderBy(d => d.Code)
            .Select(d => new DepartmentDto(d.Id, d.Code, d.Name, d.IsActive))
            .ToListAsync(cancellationToken);

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.Departments.AnyAsync(d => d.Code == code, cancellationToken))
        {
            throw new ConflictException($"Department code '{code}' already exists.");
        }

        var entity = new Department { Code = code, Name = request.Name.Trim(), IsActive = true };
        db.Departments.Add(entity);
        audit.Add("config.department_created", "Department", entity.Id.ToString(), AuditOutcome.Succeeded, $"Created department {code}");
        await db.SaveChangesAsync(cancellationToken);

        return new DepartmentDto(entity.Id, entity.Code, entity.Name, entity.IsActive);
    }

    public async Task<IReadOnlyList<DegreeProgramDto>> GetProgramsAsync(Guid? departmentId, CancellationToken cancellationToken = default)
    {
        var query = db.DegreePrograms.AsNoTracking();
        if (departmentId.HasValue)
        {
            query = query.Where(p => p.DepartmentId == departmentId.Value);
        }

        return await query
            .OrderBy(p => p.Code)
            .Select(p => new DegreeProgramDto(p.Id, p.DepartmentId, p.Code, p.Name, p.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<DegreeProgramDto> CreateProgramAsync(CreateDegreeProgramRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();
        var entity = new DegreeProgram
        {
            DepartmentId = request.DepartmentId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            IsActive = true
        };
        db.DegreePrograms.Add(entity);
        audit.Add("config.program_created", "DegreeProgram", entity.Id.ToString(), AuditOutcome.Succeeded, $"Created program {entity.Code}");
        await db.SaveChangesAsync(cancellationToken);

        return new DegreeProgramDto(entity.Id, entity.DepartmentId, entity.Code, entity.Name, entity.IsActive);
    }

    public async Task<IReadOnlyList<ProjectCategoryDto>> GetCategoriesAsync(Guid? departmentId, CancellationToken cancellationToken = default)
    {
        var query = db.ProjectCategories.AsNoTracking();
        if (departmentId.HasValue)
        {
            query = query.Where(c => c.DepartmentId == departmentId.Value);
        }

        return await query
            .OrderBy(c => c.Name)
            .Select(c => new ProjectCategoryDto(c.Id, c.DepartmentId, c.Name, c.Description, c.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectCategoryDto> CreateCategoryAsync(CreateProjectCategoryRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();
        var entity = new ProjectCategory
        {
            DepartmentId = request.DepartmentId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsActive = true
        };
        db.ProjectCategories.Add(entity);
        audit.Add("config.category_created", "ProjectCategory", entity.Id.ToString(), AuditOutcome.Succeeded, $"Created category {entity.Name}");
        await db.SaveChangesAsync(cancellationToken);

        return new ProjectCategoryDto(entity.Id, entity.DepartmentId, entity.Name, entity.Description, entity.IsActive);
    }

    public async Task<IReadOnlyList<AcademicSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default) =>
        await db.AcademicSessions.AsNoTracking()
            .OrderByDescending(s => s.StartDateUtc)
            .Select(s => new AcademicSessionDto(s.Id, s.Name, s.StartDateUtc, s.EndDateUtc, s.IsActive))
            .ToListAsync(cancellationToken);

    public async Task<AcademicSessionDto> CreateSessionAsync(CreateAcademicSessionRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();
        if (request.EndDateUtc <= request.StartDateUtc)
        {
            throw new ValidationFailedException(new Dictionary<string, string[]>
            {
                ["endDateUtc"] = ["End date must be after start date."]
            });
        }

        var entity = new AcademicSession
        {
            Name = request.Name.Trim(),
            StartDateUtc = request.StartDateUtc.ToUniversalTime(),
            EndDateUtc = request.EndDateUtc.ToUniversalTime(),
            IsActive = true
        };
        db.AcademicSessions.Add(entity);
        audit.Add("config.session_created", "AcademicSession", entity.Id.ToString(), AuditOutcome.Succeeded, $"Created session {entity.Name}");
        await db.SaveChangesAsync(cancellationToken);

        return new AcademicSessionDto(entity.Id, entity.Name, entity.StartDateUtc, entity.EndDateUtc, entity.IsActive);
    }

    public async Task<IReadOnlyList<FypCycleDto>> GetCyclesAsync(CancellationToken cancellationToken = default) =>
        await db.FypCycles.AsNoTracking()
            .Include(c => c.Session)
            .Include(c => c.Department)
            .OrderByDescending(c => c.ProposalOpenUtc)
            .Select(c => ToDto(c))
            .ToListAsync(cancellationToken);

    public async Task<FypCycleDto> GetCycleByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cycle = await db.FypCycles.AsNoTracking()
            .Include(c => c.Session)
            .Include(c => c.Department)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("FYP cycle not found.");

        return ToDto(cycle);
    }

    public async Task<FypCycleDto> CreateCycleAsync(CreateFypCycleRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();

        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.FypCycles.AnyAsync(c => c.Code == code, cancellationToken))
        {
            throw new ConflictException($"FYP cycle code '{code}' already exists.");
        }

        var cycle = new FypCycle
        {
            SessionId = request.SessionId,
            DepartmentId = request.DepartmentId,
            Code = code,
            Name = request.Name.Trim(),
            MinGroupSize = request.MinGroupSize,
            MaxGroupSize = request.MaxGroupSize,
            ProposalOpenUtc = request.ProposalOpenUtc.ToUniversalTime(),
            ProposalCloseUtc = request.ProposalCloseUtc.ToUniversalTime(),
            AllowRejectedResubmission = request.AllowRejectedResubmission,
            AllowCoSupervision = request.AllowCoSupervision,
            Status = FypCycleStatus.Draft
        };
        cycle.ValidateGroupSizeRange();
        cycle.ValidateDates();

        db.FypCycles.Add(cycle);
        audit.Add("config.cycle_created", "FypCycle", cycle.Id.ToString(), AuditOutcome.Succeeded, $"Created cycle {cycle.Code}");
        await db.SaveChangesAsync(cancellationToken);

        return await GetCycleByIdAsync(cycle.Id, cancellationToken);
    }

    public async Task<FypCycleDto> UpdateCycleAsync(Guid id, UpdateFypCycleRequest request, CancellationToken cancellationToken = default)
    {
        RequireConfigManager();

        var cycle = await db.FypCycles.FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("FYP cycle not found.");

        if (!string.IsNullOrWhiteSpace(request.RowVersionBase64))
        {
            db.Entry(cycle).Property(x => x.RowVersion).OriginalValue = Convert.FromBase64String(request.RowVersionBase64);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            cycle.Name = request.Name.Trim();
        }

        if (request.MinGroupSize.HasValue)
        {
            cycle.MinGroupSize = request.MinGroupSize.Value;
        }

        if (request.MaxGroupSize.HasValue)
        {
            cycle.MaxGroupSize = request.MaxGroupSize.Value;
        }

        if (request.ProposalOpenUtc.HasValue)
        {
            cycle.ProposalOpenUtc = request.ProposalOpenUtc.Value.ToUniversalTime();
        }

        if (request.ProposalCloseUtc.HasValue)
        {
            cycle.ProposalCloseUtc = request.ProposalCloseUtc.Value.ToUniversalTime();
        }

        if (request.AllowRejectedResubmission.HasValue)
        {
            cycle.AllowRejectedResubmission = request.AllowRejectedResubmission.Value;
        }

        if (request.AllowCoSupervision.HasValue)
        {
            cycle.AllowCoSupervision = request.AllowCoSupervision.Value;
        }

        if (request.Status.HasValue)
        {
            cycle.Status = request.Status.Value;
        }

        cycle.ValidateGroupSizeRange();
        cycle.ValidateDates();

        audit.Add("config.cycle_updated", "FypCycle", cycle.Id.ToString(), AuditOutcome.Succeeded, $"Updated cycle {cycle.Code} (Status={cycle.Status})");
        await db.SaveChangesAsync(cancellationToken);

        return await GetCycleByIdAsync(cycle.Id, cancellationToken);
    }

    private void RequireConfigManager()
    {
        if (!currentUser.IsInAnyRole(SystemRoles.FypCoordinator, SystemRoles.HodAdmin))
        {
            throw new ForbiddenException("Only FYP Coordinators or HOD Administrators can manage academic configuration.");
        }
    }

    private static FypCycleDto ToDto(FypCycle c) => new(
        c.Id,
        c.SessionId,
        c.Session?.Name ?? string.Empty,
        c.DepartmentId,
        c.Department?.Name ?? string.Empty,
        c.Code,
        c.Name,
        c.MinGroupSize,
        c.MaxGroupSize,
        c.ProposalOpenUtc,
        c.ProposalCloseUtc,
        c.AllowRejectedResubmission,
        c.AllowCoSupervision,
        c.Status,
        Convert.ToBase64String(c.RowVersion));
}
