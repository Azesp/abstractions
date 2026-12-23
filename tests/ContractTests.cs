using System.Reflection;
using Xunit;

public class ContractTests
{
    [Fact, Trait("Category", "Contract")]
    [Trait("Description", "The reserved Abstractions assembly exposes no unapproved public types.")]
    public void PublicBoundaryRemainsEmpty()
    {
        var assembly = Assembly.Load("Azesp.Abstractions");
        Assert.Empty(assembly.GetExportedTypes());
        Assert.Equal("Azesp.Abstractions", assembly.GetName().Name);
    }
}
