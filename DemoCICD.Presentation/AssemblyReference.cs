using System.Reflection;

namespace DemoCICD.Presentation;
public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
