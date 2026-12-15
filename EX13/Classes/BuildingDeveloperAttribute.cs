namespace Dz11.Lab13.Classes;

[AttributeUsage(AttributeTargets.Class)]
public sealed class BuildingDeveloperAttribute : Attribute
{
    public string Name { get; }
    public string Organization { get; }

    public BuildingDeveloperAttribute(string name, string organization)
    {
        Name = name;
        Organization = organization;
    }
}
