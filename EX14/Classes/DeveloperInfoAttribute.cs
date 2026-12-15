namespace Dz11.Lab14.Classes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class DeveloperInfoAttribute : Attribute
{
    public string Name { get; }
    public string? DevelopmentDate { get; set; }

    public DeveloperInfoAttribute(string name)
    {
        Name = name;
    }
}
