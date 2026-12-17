namespace Heroes.Element.Models;

/// <summary>
/// Contains the unit shield data.
/// </summary>
public class UnitShield
{
    /// <summary>
    /// Gets or sets the max number of shields the unit has.
    /// </summary>
    [JsonPropertyName("amount")]
    public double ShieldMax { get; set; }

    /// <summary>
    /// Gets or sets the shield scaling.
    /// </summary>
    [JsonPropertyName("scale")]
    public double ShieldMaxScaling { get; set; }

    /// <summary>
    /// Gets or sets the formula that works out the max number of shields at a level, e.g. <c>scaled(760,0.0400390625)</c>.
    /// It is <see langword="null"/> if the shields don't scale.
    /// </summary>
    /// <remarks>
    /// <c>scaled(base,scaling)</c> is the base value scaled one level at a time, rounding down to a step of 1/4096 after each level, with the scaling the game stores.
    /// The game shows the shields rounded down to a whole number.
    /// </remarks>
    [JsonPropertyName("amountFormula")]
    public string? ShieldMaxFormula { get; set; }

    /// <summary>
    /// Gets or sets the shiled regneration rate.
    /// </summary>
    [JsonPropertyName("regenRate")]
    public double ShieldRegenerationRate { get; set; }

    /// <summary>
    /// Gets or sets the shield regeneration rate scaling.
    /// </summary>
    [JsonPropertyName("regenScale")]
    public double ShieldRegenerationRateScaling { get; set; }

    /// <summary>
    /// Gets or sets the formula that works out the shield regeneration rate per second at a level, e.g. <c>scaledRegen(4.75,0.0400390625)*16</c>.
    /// It is <see langword="null"/> if the rate doesn't scale.
    /// </summary>
    /// <remarks>
    /// The rate is taken to be stored per game loop (16 per second) and scaled there, as the life regeneration rate is,
    /// so the formula scales the stored rate per game loop with <c>scaledRegen</c> (see <see cref="UnitLife.LifeRegenerationRateFormula"/>) and multiplies it by 16.
    /// </remarks>
    [JsonPropertyName("regenRateFormula")]
    public string? ShieldRegenerationRateFormula { get; set; }

    /// <summary>
    /// Gets or sets the shield regeneration delay.
    /// </summary>
    [JsonPropertyName("regenDelay")]
    public double ShieldRegenerationDelay { get; set; }

    /// <summary>
    /// Gets or sets the type of shield.
    /// </summary>
    [JsonPropertyName("type")]
    public GameStringText? ShieldType { get; set; }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"Shield: {ShieldMax} (+{ShieldMaxScaling * 100}% per level) - RegenRate: {ShieldRegenerationRate} (+{ShieldRegenerationRateScaling * 100}% per level)";
    }
}
