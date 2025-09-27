using System.Reflection;

namespace DemoCICD.Domain;
public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
