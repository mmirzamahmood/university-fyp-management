namespace FypManagement.Domain.Security;

/// <summary>
/// Canonical application role names defined in SRS v1.1 §3 and §7.1.
/// </summary>
public static class SystemRoles
{
    public const string Student = "Student";
    public const string Supervisor = "Supervisor";
    public const string FypCoordinator = "FypCoordinator";
    public const string HodAdmin = "HodAdmin";
    public const string PanelEvaluator = "PanelEvaluator";
    public const string SystemAdmin = "SystemAdmin";

    public static readonly IReadOnlyList<string> All =
    [
        Student,
        Supervisor,
        FypCoordinator,
        HodAdmin,
        PanelEvaluator,
        SystemAdmin
    ];
}
