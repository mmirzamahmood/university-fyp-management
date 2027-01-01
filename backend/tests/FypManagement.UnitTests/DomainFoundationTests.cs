using FypManagement.Application.Common;
using FypManagement.Domain.Common;
using FypManagement.Domain.Enums;
using FypManagement.Domain.Security;

namespace FypManagement.UnitTests;

public sealed class DomainFoundationTests
{
    private sealed class SampleEntity : BaseEntity;

    [Fact]
    public void BaseEntity_GeneratesUniqueUuidV7Ids()
    {
        var first = new SampleEntity();
        var second = new SampleEntity();

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(7, first.Id.Version);
        Assert.Equal(7, second.Id.Version);
    }

    [Fact]
    public void SystemRoles_ContainsAllSixCanonicalRoles()
    {
        Assert.Equal(6, SystemRoles.All.Count);
        Assert.Contains(SystemRoles.Student, SystemRoles.All);
        Assert.Contains(SystemRoles.Supervisor, SystemRoles.All);
        Assert.Contains(SystemRoles.FypCoordinator, SystemRoles.All);
        Assert.Contains(SystemRoles.HodAdmin, SystemRoles.All);
        Assert.Contains(SystemRoles.PanelEvaluator, SystemRoles.All);
        Assert.Contains(SystemRoles.SystemAdmin, SystemRoles.All);
    }

    [Fact]
    public void ProjectStatus_ContainsAppendixALifecycleStates()
    {
        var names = Enum.GetNames<ProjectStatus>();
        Assert.Equal(
            [
                "Draft",
                "ProposalSubmitted",
                "UnderReview",
                "RevisionRequired",
                "Approved",
                "Active",
                "Completed",
                "Cancelled",
                "Rejected"
            ],
            names);
    }

    [Fact]
    public void PaginationQuery_Normalize_ClampsOutOfRangeValues()
    {
        var query = new PaginationQuery(Page: -3, PageSize: 500, SortBy: " title ", SortDirection: "DESC");
        var normalized = query.Normalize();

        Assert.Equal(1, normalized.Page);
        Assert.Equal(PaginationQuery.MaxPageSize, normalized.PageSize);
        Assert.Equal("title", normalized.SortBy);
        Assert.Equal("desc", normalized.SortDirection);
    }

    [Fact]
    public void PagedResponse_Create_ComputesTotalPagesAccurately()
    {
        var response = PagedResponse<string>.Create(["a", "b"], page: 1, pageSize: 20, totalCount: 142, traceId: "trace-1");

        Assert.Equal(1, response.Page);
        Assert.Equal(20, response.PageSize);
        Assert.Equal(142, response.TotalCount);
        Assert.Equal(8, response.TotalPages);
        Assert.Equal("trace-1", response.TraceId);
    }

    [Fact]
    public void DomainException_PreservesErrorCode()
    {
        var exception = new DomainException("Invalid transition.", "invalid_status_transition");

        Assert.Equal("Invalid transition.", exception.Message);
        Assert.Equal("invalid_status_transition", exception.ErrorCode);
    }
}
