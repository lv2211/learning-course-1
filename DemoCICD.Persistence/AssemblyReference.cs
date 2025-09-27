using System.Reflection;

namespace DemoCICD.Persistence;
public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
