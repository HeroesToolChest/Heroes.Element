namespace Heroes.Element.Models;

/// <summary>
/// Contains the meta and the items of the ability link data (<see cref="DataType.AbilLinkData"/>).
/// <para>
/// Unlike <see cref="RootDataElement{TElement}"/>, the items are keyed by the index of the ability link, and the value of each is the <c>id</c> of the ability link.
/// </para>
/// </summary>
public class RootAbilLinkDataElement
{
    /// <summary>
    /// Gets or sets the meta properties.
    /// </summary>
    [JsonPropertyName(Constants.RootMetaPropertyName)]
    public MetaDataProperties Meta { get; set; } = new();

    /// <summary>
    /// Gets or sets the <c>id</c>s of the ability links by their index, sorted by the index.
    /// </summary>
    [JsonPropertyName(Constants.ItemsPropertyName)]
    public SortedDictionary<int, string> Items { get; set; } = [];
}
