namespace Heroes.Element.Models;

/// <summary>
/// Contains the unit weapon data.
/// </summary>
public class UnitWeapon
{
    /// <summary>
    /// Gets or sets the unique id of the weapon.
    /// </summary>
    public string NameId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the weapon is disabled.
    /// </summary>
    public bool IsDisabled { get; set; }

    /// <summary>
    /// Gets or sets the maximum distance of the attack.
    /// </summary>
    public double Range { get; set; }

    /// <summary>
    /// Gets or sets the minimum distance of the attack.
    /// </summary>
    public double MinimumRange { get; set; }

    /// <summary>
    /// Gets or sets the time between attacks.
    /// </summary>
    public double Period { get; set; }

    /// <summary>
    /// Gets or sets the amount of damage the attack deals.
    /// </summary>
    public double Damage { get; set; }

    /// <summary>
    /// Gets or sets the damage scaling per level.
    /// </summary>
    [JsonPropertyName("damageScale")]
    public double DamageScaling { get; set; }

    /// <summary>
    /// Gets or sets the formula that works out the damage at a level, e.g. <c>scaled(26,0.0400390625)</c>.
    /// It is <see langword="null"/> if the damage doesn't scale.
    /// </summary>
    /// <remarks>
    /// <c>scaled(base,scaling)</c> is the base value scaled one level at a time, rounding down to a step of 1/4096 after each level, with the scaling the game stores.
    /// The game shows the damage to 1 decimal.
    /// </remarks>
    [JsonPropertyName("damageFormula")]
    public string? DamageFormula { get; set; }

    /// <summary>
    /// Gets or sets a collection of attribute factors. These are the damage value by the attribute.
    /// </summary>
    [JsonPropertyName("damageFactors")]
    public IDictionary<string, double> AttributeFactors { get; set; } = new SortedDictionary<string, double>(StringComparer.Ordinal);

    /// <summary>
    /// Gets or sets a collection of vital costs.
    /// </summary>
    public IDictionary<VitalType, double> VitalCost { get; set; } = new SortedDictionary<VitalType, double>();

    /// <summary>
    /// Gets the attacks per second.
    /// </summary>
    /// <returns>A value indicating the number of attacks per second.</returns>
    [JsonIgnore]
    public double AttacksPerSecond
    {
        get
        {
            if (Period <= 0)
                return 0;

            return 1 / Period;
        }
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return NameId;
    }
}
