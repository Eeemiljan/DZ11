using Dz11.Lab13.Interfaces;
using Dz11.Lab13.Models;

namespace Dz11.Lab13.Classes;

public class BuildingCollection : IBuildingCollection
{
    private readonly Building[] buildings = new Building[10];
    private int count;

    public bool Add(Building building)
    {
        if (count == buildings.Length || this[building.Number] != null)
        {
            return false;
        }

        buildings[count] = building;
        count++;
        return true;
    }

    public Building? this[int number]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (buildings[i].Number == number)
                {
                    return buildings[i];
                }
            }

            return null;
        }
    }
}
