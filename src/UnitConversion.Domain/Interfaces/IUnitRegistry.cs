using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Interfaces;


public interface IUnitRegistry
{
    IReadOnlyCollection<UnitDefinition> Units { get; }

    UnitDefinition? GetUnit(string name);

    IEnumerable<UnitDefinition> GetUnits(UnitCategory category);

    bool Exists(string name);
}
