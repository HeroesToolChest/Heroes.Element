namespace Heroes.Element.Tests;

[TestClass]
public class AbilLinkDataDocumentTests
{
    private readonly string _defaultArrangeJson =
    """
    {
      "meta": {
        "hdpVersion": "5.3.0",
        "itemsType": "Data",
        "dataType": "AbilLinkData",
        "totalItems": 3
      },
      "items": {
        "1": "AttackAbil",
        "2": "MoveAbil",
        "10": "AlarakDiscordStrike"
      }
    }
    """;

    [TestMethod]
    public void Load_DefaultJson_HasMetaAndCount()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        int count = document.Count;

        // assert
        count.Should().Be(3);
        document.Meta.DataType.Should().Be(DataType.AbilLinkData);
        document.Meta.ItemsType.Should().Be(ItemsType.Data);
        document.Meta.TotalItems.Should().Be(3);
    }

    [TestMethod]
    [DataRow(1, "AttackAbil")]
    [DataRow(2, "MoveAbil")]
    [DataRow(10, "AlarakDiscordStrike")]
    public void TryGetAbilLinkId_IndexExists_ReturnsId(int abilLink, string expectedId)
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        bool result = document.TryGetAbilLinkId(abilLink, out string? id);

        // assert
        result.Should().BeTrue();
        id.Should().Be(expectedId);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(3)]
    [DataRow(-1)]
    public void TryGetAbilLinkId_IndexDoesNotExist_ReturnsFalse(int abilLink)
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        bool result = document.TryGetAbilLinkId(abilLink, out string? id);

        // assert
        result.Should().BeFalse();
        id.Should().BeNull();
    }

    [TestMethod]
    public void GetAbilLinkId_IndexExists_ReturnsId()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        string id = document.GetAbilLinkId(10);

        // assert
        id.Should().Be("AlarakDiscordStrike");
    }

    [TestMethod]
    public void GetAbilLinkId_IndexDoesNotExist_ThrowsKeyNotFoundException()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        Action act = () => document.GetAbilLinkId(3);

        // assert
        act.Should().Throw<KeyNotFoundException>();
    }

    [TestMethod]
    public void TryGetAbilLink_IdExists_ReturnsIndex()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        bool result = document.TryGetAbilLink("AlarakDiscordStrike", out int abilLink);

        // assert
        result.Should().BeTrue();
        abilLink.Should().Be(10);
    }

    [TestMethod]
    [DataRow("alarakdiscordstrike")]
    [DataRow("Other")]
    public void TryGetAbilLink_IdDoesNotExist_ReturnsFalse(string id)
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        bool result = document.TryGetAbilLink(id, out int abilLink);

        // assert
        result.Should().BeFalse();
        abilLink.Should().Be(0);
    }

    [TestMethod]
    public void GetAbilLink_IdExists_ReturnsIndex()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        int abilLink = document.GetAbilLink("MoveAbil");

        // assert
        abilLink.Should().Be(2);
    }

    [TestMethod]
    public void GetAbilLink_IdDoesNotExist_ThrowsKeyNotFoundException()
    {
        // arrange
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(_defaultArrangeJson));

        // act
        Action act = () => document.GetAbilLink("Other");

        // assert
        act.Should().Throw<KeyNotFoundException>();
    }

    [TestMethod]
    public void TryGetAbilLink_IdInItemsTwice_ReturnsFirstIndex()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          },
          "items": {
            "4": "AttackAbil",
            "7": "AttackAbil"
          }
        }
        """;

        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(json));

        // act
        bool result = document.TryGetAbilLink("AttackAbil", out int abilLink);

        // assert
        result.Should().BeTrue();
        abilLink.Should().Be(4);
        document.GetAbilLinkId(7).Should().Be("AttackAbil");
    }

    [TestMethod]
    public void GetAbilLinks_ItemsNotInIndexOrder_ReturnsInIndexOrder()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          },
          "items": {
            "10": "AlarakDiscordStrike",
            "2": "MoveAbil",
            "1": "AttackAbil"
          }
        }
        """;

        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(json));

        // act
        List<KeyValuePair<int, string>> abilLinks = [.. document.GetAbilLinks()];

        // assert
        abilLinks.Should().Equal(
            new KeyValuePair<int, string>(1, "AttackAbil"),
            new KeyValuePair<int, string>(2, "MoveAbil"),
            new KeyValuePair<int, string>(10, "AlarakDiscordStrike"));
    }

    [TestMethod]
    public void Load_ItemsIsEmpty_CountIsZero()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          },
          "items": {}
        }
        """;

        // act
        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(json));

        // assert
        document.Count.Should().Be(0);
        document.GetAbilLinks().Should().BeEmpty();
    }

    [TestMethod]
    public void Load_WrongDataType_ThrowsJsonException()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "HeroData"
          },
          "items": {}
        }
        """;

        using JsonDocument jsonDocument = JsonDocument.Parse(json);

        // act
        Action act = () => AbilLinkDataDocument.Load(jsonDocument);

        // assert
        act.Should().Throw<JsonException>();
    }

    [TestMethod]
    public void Load_WrongItemsType_ThrowsJsonException()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "GameStrings",
            "dataType": "AbilLinkData"
          },
          "items": {}
        }
        """;

        using JsonDocument jsonDocument = JsonDocument.Parse(json);

        // act
        Action act = () => AbilLinkDataDocument.Load(jsonDocument);

        // assert
        act.Should().Throw<JsonException>();
    }

    [TestMethod]
    public void Load_WithoutItemsProperty_ThrowsJsonException()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          }
        }
        """;

        using JsonDocument jsonDocument = JsonDocument.Parse(json);

        // act
        Action act = () => AbilLinkDataDocument.Load(jsonDocument);

        // assert
        act.Should().Throw<JsonException>();
    }

    [TestMethod]
    [DataRow("AttackAbil")]
    [DataRow("-1")]
    [DataRow("1.5")]
    [DataRow(" 1")]
    public void Load_ItemKeyIsNotAnIndex_ThrowsJsonException(string key)
    {
        // arrange
        string json =
        $$"""
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          },
          "items": {
            "{{key}}": "AttackAbil"
          }
        }
        """;

        using JsonDocument jsonDocument = JsonDocument.Parse(json);

        // act
        Action act = () => AbilLinkDataDocument.Load(jsonDocument);

        // assert
        act.Should().Throw<JsonException>();
    }

    [TestMethod]
    public void Load_ItemValueIsNotAString_ThrowsJsonException()
    {
        // arrange
        string json =
        """
        {
          "meta": {
            "itemsType": "Data",
            "dataType": "AbilLinkData"
          },
          "items": {
            "1": { "id": "AttackAbil" }
          }
        }
        """;

        using JsonDocument jsonDocument = JsonDocument.Parse(json);

        // act
        Action act = () => AbilLinkDataDocument.Load(jsonDocument);

        // assert
        act.Should().Throw<JsonException>();
    }

    [TestMethod]
    public void Serialize_RootAbilLinkDataElement_ItemsInIndexOrder()
    {
        // arrange
        RootAbilLinkDataElement root = new()
        {
            Meta = new MetaDataProperties()
            {
                ItemsType = ItemsType.Data,
                DataType = DataType.AbilLinkData,
                TotalItems = 3,
            },
        };

        root.Items[10] = "AlarakDiscordStrike";
        root.Items[2] = "MoveAbil";
        root.Items[1] = "AttackAbil";

        JsonSerializerOptions options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter(), new HeroesDataVersionConverter() },
        };

        // act
        string json = JsonSerializer.Serialize(root, options);

        // assert
        using JsonDocument jsonDocument = JsonDocument.Parse(json);
        jsonDocument.RootElement.GetProperty("items").EnumerateObject().Select(x => x.Name).Should().Equal("1", "2", "10");

        using AbilLinkDataDocument document = AbilLinkDataDocument.Load(JsonDocument.Parse(json));
        document.GetAbilLinkId(10).Should().Be("AlarakDiscordStrike");
    }
}
