using System.Reflection;

namespace Infrastructure;

public class InfrastructureAssemblyReference
{
    internal static readonly Assembly Assembly = typeof(InfrastructureAssemblyReference).Assembly;
}
