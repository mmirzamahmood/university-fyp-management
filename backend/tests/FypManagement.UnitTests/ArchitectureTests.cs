using FypManagement.Application.Common;
using FypManagement.Domain.Common;

namespace FypManagement.UnitTests;

public sealed class ArchitectureTests
{
    [Fact]
    public void DomainAssembly_HasNoForbiddenFrameworkOrLayerDependencies()
    {
        var referencedAssemblies = typeof(BaseEntity).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToArray();

        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("FypManagement.Application", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("FypManagement.Infrastructure", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("FypManagement.Api", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ApplicationAssembly_DoesNotDependOnInfrastructureOrApi()
    {
        var referencedAssemblies = typeof(ISystemClock).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToArray();

        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("FypManagement.Infrastructure", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("FypManagement.Api", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(referencedAssemblies, name => name.StartsWith("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase));
    }
}
