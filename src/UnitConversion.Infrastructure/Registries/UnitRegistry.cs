using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Interfaces;

namespace UnitConversion.Infrastructure.Registries;


public sealed class UnitRegistry : IUnitRegistry
{
    private readonly IReadOnlyDictionary<string, UnitDefinition> _units;

    public UnitRegistry()
    {
        _units = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase)
        {
            ["meter"] = new UnitDefinition { Name = "Meter", Symbol = "m", Category = UnitCategory.Length, BaseFactor = 1.0 },
            ["kilometer"] = new UnitDefinition { Name = "Kilometer", Symbol = "km", Category = UnitCategory.Length, BaseFactor = 1000.0 },
            ["centimeter"] = new UnitDefinition { Name = "Centimeter", Symbol = "cm", Category = UnitCategory.Length, BaseFactor = 0.01 },
            ["millimeter"] = new UnitDefinition { Name = "Millimeter", Symbol = "mm", Category = UnitCategory.Length, BaseFactor = 0.001 },
            ["inch"] = new UnitDefinition { Name = "Inch", Symbol = "in", Category = UnitCategory.Length, BaseFactor = 0.0254 },
            ["foot"] = new UnitDefinition { Name = "Foot", Symbol = "ft", Category = UnitCategory.Length, BaseFactor = 0.3048 },
            ["yard"] = new UnitDefinition { Name = "Yard", Symbol = "yd", Category = UnitCategory.Length, BaseFactor = 0.9144 },
            ["mile"] = new UnitDefinition { Name = "Mile", Symbol = "mi", Category = UnitCategory.Length, BaseFactor = 1609.344 },

            ["gram"] = new UnitDefinition { Name = "Gram", Symbol = "g", Category = UnitCategory.Weight, BaseFactor = 1.0 },
            ["kilogram"] = new UnitDefinition { Name = "Kilogram", Symbol = "kg", Category = UnitCategory.Weight, BaseFactor = 1000.0 },
            ["pound"] = new UnitDefinition { Name = "Pound", Symbol = "lb", Category = UnitCategory.Weight, BaseFactor = 453.59237 },
            ["ounce"] = new UnitDefinition { Name = "Ounce", Symbol = "oz", Category = UnitCategory.Weight, BaseFactor = 28.349523125 },

            ["celsius"] = new UnitDefinition { Name = "Celsius", Symbol = "°C", Category = UnitCategory.Temperature, BaseFactor = 1.0 },
            ["fahrenheit"] = new UnitDefinition { Name = "Fahrenheit", Symbol = "°F", Category = UnitCategory.Temperature, BaseFactor = 1.0 },
            ["kelvin"] = new UnitDefinition { Name = "Kelvin", Symbol = "K", Category = UnitCategory.Temperature, BaseFactor = 1.0 }
        };
    }

    public IReadOnlyCollection<UnitDefinition> Units => _units.Values.ToArray();

    public UnitDefinition? GetUnit(string name) => _units.TryGetValue(name, out var unit) ? unit : null;

    public IEnumerable<UnitDefinition> GetUnits(UnitCategory category) => _units.Values.Where(x => x.Category == category);

    public bool Exists(string name) => _units.ContainsKey(name);
}
