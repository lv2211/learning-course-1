using System.Reflection;

namespace DemoCICD.Infrastructure;
public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
