using Dz11.Lab13.Classes;

namespace Dz11.Lab13.Models;

[BuildingDeveloper("Эмиль", "КФУ")]
public class Building
{
    private static int lastNumber;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    public int Number { get; }

    public double Height
    {
        get { return height; }
        set
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Высота должна быть положительным числом.");
            }

            height = value;
        }
    }

    public int Floors
    {
        get { return floors; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Должен быть хотя бы один этаж.");
            }

            floors = value;
        }
    }

    public int Apartments
    {
        get { return apartments; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Должна быть хотя бы одна квартира.");
            }

            apartments = value;
        }
    }

    public int Entrances
    {
        get { return entrances; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Должен быть хотя бы один подъезд.");
            }

            entrances = value;
        }
    }

    public double FloorHeight
    {
        get { return Height / Floors; }
    }

    public int ApartmentsPerEntrance
    {
        get { return Apartments / Entrances; }
    }

    public int ApartmentsPerFloor
    {
        get { return ApartmentsPerEntrance / Floors; }
    }

    public Building(double height, int floors, int apartments, int entrances)
    {
        Height = height;
        Floors = floors;
        Apartments = apartments;
        Entrances = entrances;

        lastNumber++;
        Number = lastNumber;
    }
}
