using System.Globalization;

namespace Heroes.Element;

/// <summary>
/// Represents a data source for the ability links of a JSON document (<see cref="DataType.AbilLinkData"/>), which give the <c>id</c> of an ability from its index.
/// <para>
/// The index is the one the game gives an ability link while it loads the game data (e.g. the <c>m_abilLink</c> of a replay's game events),
/// so the same index can be a different ability in a different build or on a different map.
/// </para>
/// <para>
/// Unlike the other data documents, its items are keyed by the index, and the value of each is the <c>id</c> of the ability link.
/// The items are read when the document is loaded.
/// </para>
/// </summary>
public class AbilLinkDataDocument : IDisposable
{
    private readonly Dictionary<int, string> _idByAbilLink = [];
    private readonly Dictionary<string, int> _abilLinkById = new(StringComparer.Ordinal);

    private bool _disposed;

    private AbilLinkDataDocument(JsonDocument dataDocument)
    {
        JsonDocument = dataDocument;

        JsonSerializerOptions jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new JsonStringEnumConverter(),
                new HeroesDataVersionConverter(),
            },
        };

        Meta = GetMetaProperties(jsonSerializerOptions, out JsonElement itemsElement);

        ValidateTypes();
        SetItems(itemsElement);
    }

    /// <summary>
    /// Gets the JSON document.
    /// </summary>
    public JsonDocument JsonDocument { get; }

    /// <summary>
    /// Gets the meta properties.
    /// </summary>
    public MetaDataProperties Meta { get; }

    /// <summary>
    /// Gets the number of ability links.
    /// </summary>
    public int Count => _idByAbilLink.Count;

    /// <summary>
    /// Creates a new instance of <see cref="AbilLinkDataDocument"/> from the specified JSON document.
    /// </summary>
    /// <param name="dataDocument">The JSON document containing the data.</param>
    /// <returns>An <see cref="AbilLinkDataDocument"/> object initialized with the data from the provided JSON document.</returns>
    /// <exception cref="JsonException">
    /// The JSON document is not ability link data, or an item's key is not an index (a whole number of <c>0</c> or more) or its value is not a string.
    /// </exception>
    public static AbilLinkDataDocument Load(JsonDocument dataDocument)
    {
        return new AbilLinkDataDocument(dataDocument);
    }

    /// <summary>
    /// Gets the <c>id</c> of an ability link from its index, if the index has one.
    /// </summary>
    /// <param name="abilLink">The index of the ability link.</param>
    /// <param name="id">When this method returns, contains the <c>id</c> of the ability link, if found; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the index has an <c>id</c>; otherwise, <see langword="false"/>.</returns>
    public bool TryGetAbilLinkId(int abilLink, [NotNullWhen(true)] out string? id) => _idByAbilLink.TryGetValue(abilLink, out id);

    /// <summary>
    /// Gets the <c>id</c> of an ability link from its index.
    /// </summary>
    /// <param name="abilLink">The index of the ability link.</param>
    /// <returns>The <c>id</c> of the ability link.</returns>
    /// <exception cref="KeyNotFoundException">The index has no <c>id</c>.</exception>
    public string GetAbilLinkId(int abilLink)
    {
        if (TryGetAbilLinkId(abilLink, out string? id))
            return id;

        throw new KeyNotFoundException($"The given ability link '{abilLink}' was not present in items.");
    }

    /// <summary>
    /// Gets the index of an ability link from its <c>id</c>, if it has one.
    /// </summary>
    /// <param name="id">The <c>id</c> of the ability link (e.g. <c>AlarakDiscordStrike</c>). This is case-sensitive.</param>
    /// <param name="abilLink">When this method returns, contains the index of the ability link, if found; otherwise, <c>0</c>.</param>
    /// <returns><see langword="true"/> if the <c>id</c> has an index; otherwise, <see langword="false"/>.</returns>
    public bool TryGetAbilLink(string id, out int abilLink) => _abilLinkById.TryGetValue(id, out abilLink);

    /// <summary>
    /// Gets the index of an ability link from its <c>id</c>.
    /// </summary>
    /// <param name="id">The <c>id</c> of the ability link (e.g. <c>AlarakDiscordStrike</c>). This is case-sensitive.</param>
    /// <returns>The index of the ability link.</returns>
    /// <exception cref="KeyNotFoundException">The <c>id</c> has no index.</exception>
    public int GetAbilLink(string id)
    {
        if (TryGetAbilLink(id, out int abilLink))
            return abilLink;

        throw new KeyNotFoundException($"The given id '{id}' was not present in items.");
    }

    /// <summary>
    /// Gets the ability links, the index and the <c>id</c> of each, in index order.
    /// </summary>
    /// <returns>A collection of the index and the <c>id</c> of each ability link.</returns>
    public IEnumerable<KeyValuePair<int, string>> GetAbilLinks() => _idByAbilLink.OrderBy(x => x.Key);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the object and, optionally, releases the managed resources.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> to release both managed and unmanaged resources; <see langword="false"/> to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                JsonDocument.Dispose();
            }

            _disposed = true;
        }
    }

    private MetaDataProperties GetMetaProperties(JsonSerializerOptions jsonSerializerOptions, out JsonElement itemsElement)
    {
        if (JsonDocument.RootElement.TryGetProperty(Constants.RootMetaPropertyName, out JsonElement metaElement) && JsonDocument.RootElement.TryGetProperty(Constants.ItemsPropertyName, out itemsElement))
        {
            return metaElement.Deserialize<MetaDataProperties>(jsonSerializerOptions) ?? throw new JsonException("Could not deserialize 'meta' object");
        }

        throw new JsonException("No 'meta' or 'items' property found");
    }

    private void ValidateTypes()
    {
        if (Meta.ItemsType != ItemsType.Data)
            throw new JsonException($"The JSON document items type '{Meta.ItemsType}' does not match the expected items type '{ItemsType.Data}'.");

        if (Meta.DataType != DataType.AbilLinkData)
            throw new JsonException($"The JSON document data type '{Meta.DataType}' does not match the expected data type '{DataType.AbilLinkData}'.");
    }

    private void SetItems(JsonElement itemsElement)
    {
        if (itemsElement.ValueKind != JsonValueKind.Object)
            throw new JsonException("The 'items' property is not an object.");

        foreach (JsonProperty property in itemsElement.EnumerateObject())
        {
            if (!int.TryParse(property.Name, NumberStyles.None, CultureInfo.InvariantCulture, out int abilLink))
                throw new JsonException($"The item key '{property.Name}' is not an ability link index.");

            if (property.Value.ValueKind != JsonValueKind.String)
                throw new JsonException($"The value of the ability link '{abilLink}' is not a string.");

            string id = property.Value.GetString()!;

            _idByAbilLink[abilLink] = id;

            // an id is only given one index, but if it is in the items more than once, the first index is kept
            _abilLinkById.TryAdd(id, abilLink);
        }
    }
}
