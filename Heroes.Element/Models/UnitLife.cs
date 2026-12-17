namespace Heroes.Element.Models;

/// <summary>
/// Contains the unit life data.
/// </summary>
public class UnitLife
{
    /// <summary>
    /// Gets or sets the amount of life the unit has.
    /// </summary>
    [JsonPropertyName("amount")]
    public double LifeMax { get; set; }

    /// <summary>
    /// Gets or sets the life scaling.
    /// </summary>
    [JsonPropertyName("scale")]
    public double LifeMaxScaling { get; set; }

    /// <summary>
    /// Gets or sets the formula that works out the amount of life at a level, e.g. <c>scaled(1442,0.0400390625)</c>.
    /// It is <see langword="null"/> if the life doesn't scale.
    /// </summary>
    /// <remarks>
    /// <c>scaled(base,scaling)</c> is the base value scaled one level at a time, rounding down to a step of 1/4096 after each level, with the scaling the game stores.
    /// The game shows the amount rounded up to a whole number.
    /// </remarks>
    [JsonPropertyName("amountFormula")]
    public string? LifeMaxFormula { get; set; }

    /// <summary>
    /// Gets or sets the life regeneration rate of the unit.
    /// </summary>
    [JsonPropertyName("regenRate")]
    public double LifeRegenerationRate { get; set; }

    /// <summary>
    /// Gets or sets the life regeneration rate scaling.
    /// </summary>
    [JsonPropertyName("regenScale")]
    public double LifeRegenerationRateScaling { get; set; }

    /// <summary>
    /// Gets or sets the formula that works out the life regeneration rate per second at a level, e.g. <c>scaledRegen(0.1875,0.0400390625)*16</c>.
    /// It is <see langword="null"/> if the rate doesn't scale.
    /// </summary>
    /// <remarks>
    /// The game stores the rate per game loop (16 per second) and scales that, so the formula scales the stored rate per game loop
    /// with <c>scaledRegen</c> and multiplies it by 16. The game shows it to 2 decimals, rounding a tie to even.
    /// <para>
    /// <c>scaledRegen(base,scaling)</c> scales the rate per game loop one level at a time: at each level, the rate times 16 is scaled
    /// and rounded down to a step of 1/4096, then divided by 16 rounding toward zero to a step. For a positive rate this gives the same as
    /// <c>scaled</c> (see <see cref="LifeMaxFormula"/>). For a negative rate, such as a unit that loses life over time, e.g. <c>scaledRegen(-3.125,0.044921875)*16</c>,
    /// the game rounds back toward zero at each level, which <c>scaled</c> can't express.
    /// </para>
    /// </remarks>
    [JsonPropertyName("regenRateFormula")]
    public string? LifeRegenerationRateFormula { get; set; }

    /// <summary>
    /// Gets or sets the life type.
    /// </summary>
    [JsonPropertyName("type")]
    public GameStringText? LifeType { get; set; }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"Life: {LifeMax} (+{LifeMaxScaling * 100}% per level) - RegenRate: {LifeRegenerationRate} (+{LifeRegenerationRateScaling * 100}% per level)";
    }
}
