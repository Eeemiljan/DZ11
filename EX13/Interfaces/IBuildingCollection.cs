using Dz11.Lab13.Models;

namespace Dz11.Lab13.Interfaces;

public interface IBuildingCollection
{
    bool Add(Building building);
    Building? this[int number] { get; }
}
