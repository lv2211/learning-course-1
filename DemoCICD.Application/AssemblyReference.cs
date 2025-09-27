using System.Reflection;

namespace DemoCICD.Application;
public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
