namespace Heroes.Element.JsonTypeInfoResolvers.Tests;

[TestClass]
public class JsonTypeInfoModifiersTests
{
    [TestMethod]
    public void SerializationModifiers_IEnumerableHasValue_PropertyShouldBeSerialized()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id");
        hero.Attributes.Add("attr1");
        hero.Attributes.Add("attr2");

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.TryGetProperty("attributes", out _).Should().BeTrue();
    }

    [TestMethod]
    public void SerializationModifiers_IEnumerableHasNoValue_PropertyShouldNotBeSerialized()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id");
        hero.Attributes.Clear();

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.TryGetProperty("attributes", out _).Should().BeFalse();
    }

    [TestMethod]
    [DataRow("SortedSet", false)]
    [DataRow("SortedSet", true)]
    [DataRow("HashSet", false)]
    [DataRow("HashSet", true)]
    [DataRow("EnumerableOnly", false)]
    [DataRow("EnumerableOnly", true)]
    public void SerializationModifiers_IEnumerableCollectionKinds_PropertyShouldBeSerializedOnlyWithItems(string collectionKind, bool hasItem)
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        // the kinds go through each way of checking for items: the non-generic ICollection, the covariant IReadOnlyCollection, and the enumerator
        ISet<string> attributes = collectionKind switch
        {
            "SortedSet" => new SortedSet<string>(StringComparer.Ordinal),
            "HashSet" => new HashSet<string>(StringComparer.Ordinal),
            "EnumerableOnly" => new EnumerableOnlySet(),
            _ => throw new ArgumentException($"Unknown collection kind {collectionKind}", nameof(collectionKind)),
        };

        if (hasItem)
            attributes.Add("attr1");

        Hero hero = new("id")
        {
            Attributes = attributes,
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.TryGetProperty("attributes", out _).Should().Be(hasItem);

        if (attributes is EnumerableOnlySet enumerableOnlySet)
            enumerableOnlySet.OpenEnumerators.Should().Be(0);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SerializationModifiers_ListAndDictionary_PropertyShouldBeSerializedOnlyWithItems(bool hasItem)
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Unit unit = new("unitId");

        if (hasItem)
        {
            unit.Weapons.Add(new UnitWeapon());
            unit.Armor.Add(ArmorSet.Hero, new UnitArmor { BasicArmor = 10 });
        }

        string json = JsonSerializer.Serialize(unit, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.TryGetProperty("weapons", out _).Should().Be(hasItem);
        jsonDocument.RootElement.TryGetProperty("armor", out _).Should().Be(hasItem);
    }

    [TestMethod]
    [DataRow(LocalizedTextOption.None)]
    [DataRow(LocalizedTextOption.Copy)]
    [DataRow(LocalizedTextOption.Extract)]
    public void SerializationModifiers_GameStringTextSetHasNoValue_PropertyShouldNotBeSerialized(LocalizedTextOption localizedTextOption)
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, localizedTextOption);

        Hero hero = new("heroId");
        Emoticon emoticon = new("emoticonId");

        string heroJson = JsonSerializer.Serialize(hero, jsonSerializerOptions);
        string emoticonJson = JsonSerializer.Serialize(emoticon, jsonSerializerOptions);

        // act
        JsonDocument heroJsonDocument = JsonDocument.Parse(heroJson);
        JsonDocument emoticonJsonDocument = JsonDocument.Parse(emoticonJson);

        // assert
        heroJsonDocument.RootElement.TryGetProperty("roles", out _).Should().BeFalse();
        emoticonJsonDocument.RootElement.TryGetProperty("localizedAliases", out _).Should().BeFalse();
        gameStringItemDictionary.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow(LocalizedTextOption.None, true)]
    [DataRow(LocalizedTextOption.Copy, true)]
    [DataRow(LocalizedTextOption.Extract, false)]
    public void SerializationModifiers_GameStringTextSetHasValue_PropertyShouldBeSerializedUnlessExtracted(LocalizedTextOption localizedTextOption, bool shouldSerialize)
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, localizedTextOption);

        Hero hero = new("heroId")
        {
            Roles =
            {
                new GameStringText("Role1"),
            },
        };
        Emoticon emoticon = new("emoticonId");
        emoticon.LocalizedAliases.Add(new GameStringText("alias1"));

        string heroJson = JsonSerializer.Serialize(hero, jsonSerializerOptions);
        string emoticonJson = JsonSerializer.Serialize(emoticon, jsonSerializerOptions);

        // act
        JsonDocument heroJsonDocument = JsonDocument.Parse(heroJson);
        JsonDocument emoticonJsonDocument = JsonDocument.Parse(emoticonJson);

        // assert
        heroJsonDocument.RootElement.TryGetProperty("roles", out _).Should().Be(shouldSerialize);
        emoticonJsonDocument.RootElement.TryGetProperty("localizedAliases", out _).Should().Be(shouldSerialize);
    }

    [TestMethod]
    public void SerializationModifiers_HeroProtraitPartyFrames_PropertyShouldBeSerialized()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id");
        hero.HeroPortraits.PartyFrames.Clear();

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.GetProperty("portraits").TryGetProperty("partyFrames", out _).Should().BeTrue();
    }

    [TestMethod]
    [DataRow(0.0, 0.0, 0.0, false)]
    [DataRow(1, 1, 1, true)]
    public void SerializationModifiers_LifeEnergyShieldModifiers_(double life, double energy, double shield, bool shouldSerialize)
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id");
        {
            hero.Life = new UnitLife
            {
                LifeMax = life,
            };
            hero.Energy = new UnitEnergy
            {
                EnergyMax = energy,
            };
            hero.Shield = new UnitShield
            {
                ShieldMax = shield,
            };
        }

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json);

        // assert
        jsonDocument.RootElement.TryGetProperty("life", out _).Should().Be(shouldSerialize);
        jsonDocument.RootElement.TryGetProperty("energy", out _).Should().Be(shouldSerialize);
        jsonDocument.RootElement.TryGetProperty("shield", out _).Should().Be(shouldSerialize);
    }

    [TestMethod]
    public void SerializationModifiers_ExtractGameStringTextPropertyIsNull_PropertyShouldNotBeExtracted()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id")
        {
            Name = null,
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeFalse();
        gameStringItemDictionary.Should().BeEmpty();
    }

    [TestMethod]
    public void SerializationModifiers_ExtractGameStringTextPropertyHasValue_PropertyShouldBeExtracted()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("id")
        {
            Name = new GameStringText("value"),
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeFalse();
        gameStringItemDictionary.Should().ContainSingle();
    }

    [TestMethod]
    public void SerializationModifiers_NoneGameStringTextPropertyIsNull_PropertyShouldNotBeCopied()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.None);

        Hero hero = new("id")
        {
            Name = null,
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeFalse();
        gameStringItemDictionary.Should().BeEmpty();
    }

    [TestMethod]
    public void SerializationModifiers_CopyGameStringTextPropertyIsNull_PropertyShouldNotBeCopied()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Copy);

        Hero hero = new("id")
        {
            Name = null,
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeFalse();
        gameStringItemDictionary.Should().BeEmpty();
    }

    [TestMethod]
    public void SerializationModifiers_CopyGameStringTextPropertyHasValue_PropertyShouldBeCopied()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Copy);

        Hero hero = new("id")
        {
            Name = new GameStringText("value"),
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeTrue();
        gameStringItemDictionary.Should().ContainSingle();
    }

    [TestMethod]
    public void SerializationModifiers_NoneGameStringTextPropertyHasValue_PropertyShouldNotBeExtracted()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.None);

        Hero hero = new("id")
        {
            Name = new GameStringText("value"),
        };

        string json = JsonSerializer.Serialize(hero, jsonSerializerOptions);

        // act
        JsonDocument jsonDocument = JsonDocument.Parse(json); // read the result json to verify the SerialiazationModifiers

        // assert
        jsonDocument.RootElement.TryGetProperty("name", out _).Should().BeTrue();
        gameStringItemDictionary.Should().BeEmpty();
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsIElementObject_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Unit unit = new("unitId")
        {
            Name = new GameStringText("value"),
        };

        // act
        JsonSerializer.Serialize(unit, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["unit"]["name"].KeyValuePairs["unitId"].RawText.Should().Be("value");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsHero_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("heroId")
        {
            Name = new GameStringText("heroName"),
        };

        // act
        JsonSerializer.Serialize(hero, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["hero"]["name"].KeyValuePairs["heroId"].RawText.Should().Be("heroName");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsAnnouncerPack_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        AnnouncerPack announcer = new("announcerId")
        {
            Name = new GameStringText("Announcer name"),
        };

        // act
        JsonSerializer.Serialize(announcer, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["announcerPack"]["name"].KeyValuePairs["announcerId"].RawText.Should().Be("Announcer name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsBanner_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Banner banner = new("bannerId")
        {
            Name = new GameStringText("Banner name"),
        };

        // act
        JsonSerializer.Serialize(banner, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["banner"]["name"].KeyValuePairs["bannerId"].RawText.Should().Be("Banner name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsBundle_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Bundle bundle = new("bundleId")
        {
            Name = new GameStringText("Bundle name"),
        };

        // act
        JsonSerializer.Serialize(bundle, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["bundle"]["name"].KeyValuePairs["bundleId"].RawText.Should().Be("Bundle name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsLootChest_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        LootChest lootChest = new("lootChestId")
        {
            Name = new GameStringText("Loot Chest name"),
        };

        // act
        JsonSerializer.Serialize(lootChest, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["lootChest"]["name"].KeyValuePairs["lootChestId"].RawText.Should().Be("Loot Chest name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsVoiceLine_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        VoiceLine voiceLine = new("voiceLineId")
        {
            Name = new GameStringText("Voice Line name"),
        };

        // act
        JsonSerializer.Serialize(voiceLine, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["voiceLine"]["name"].KeyValuePairs["voiceLineId"].RawText.Should().Be("Voice Line name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsSpray_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Spray spray = new("sprayId")
        {
            Name = new GameStringText("Spray name"),
        };

        // act
        JsonSerializer.Serialize(spray, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["spray"]["name"].KeyValuePairs["sprayId"].RawText.Should().Be("Spray name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsMatchAward_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        MatchAward matchAward = new("matchAwardId")
        {
            ScoreScreenName = new GameStringText("Match Award name"),
        };

        // act
        JsonSerializer.Serialize(matchAward, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["matchAward"]["scoreScreenName"].KeyValuePairs["matchAwardId"].RawText.Should().Be("Match Award name");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsMap_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Map map = new("mapId")
        {
            Name = new GameStringText("Map name"),
            MapObjectives =
            {
                new MapObjective()
                {
                    Title = new GameStringText("Map Objective name 1"),
                    Description = new GameStringText("Map Objective description 1"),
                },
                new MapObjective()
                {
                    Title = new GameStringText("Map Objective name 2"),
                    Description = new GameStringText("Map Objective description 2"),
                },
            },
        };

        // act
        JsonSerializer.Serialize(map, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["map"]["name"].KeyValuePairs["mapId"].RawText.Should().Be("Map name");
        gameStringItemDictionary["map"]["objectiveTitle"].KeyArrayPairs["mapId"][0].RawText.Should().Be("Map Objective name 1");
        gameStringItemDictionary["map"]["objectiveTitle"].KeyArrayPairs["mapId"][1].RawText.Should().Be("Map Objective name 2");
        gameStringItemDictionary["map"]["objectiveDescription"].KeyArrayPairs["mapId"][0].RawText.Should().Be("Map Objective description 1");
        gameStringItemDictionary["map"]["objectiveDescription"].KeyArrayPairs["mapId"][1].RawText.Should().Be("Map Objective description 2");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsEmoticon_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Emoticon emoticon = new("emoticonId")
        {
            Description = new GameStringText("Emoticon description"),
            SearchText = new GameStringText("Emoticon search"),
        };
        emoticon.LocalizedAliases.Add(new GameStringText("alias1"));
        emoticon.LocalizedAliases.Add(new GameStringText("alias2"));

        // act
        JsonSerializer.Serialize(emoticon, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["emoticon"]["description"].KeyValuePairs["emoticonId"].RawText.Should().Be("Emoticon description");
        gameStringItemDictionary["emoticon"]["searchText"].KeyValuePairs["emoticonId"].RawText.Should().Be("Emoticon search");
        gameStringItemDictionary["emoticon"]["localizedAliases"].KeyArrayPairs["emoticonId"].Should().HaveCount(2);
        gameStringItemDictionary["emoticon"]["localizedAliases"].KeyArrayPairs["emoticonId"][0].RawText.Should().Be("alias1");
        gameStringItemDictionary["emoticon"]["localizedAliases"].KeyArrayPairs["emoticonId"][1].RawText.Should().Be("alias2");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsAbility_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Unit unit = new("unitId")
        {
            Abilities =
            {
                {
                    AbilityTier.Heroic,
                    [
                        new Ability()
                        {
                            AbilityElementId = "abil1",
                            ButtonElementId = "button1",
                            AbilityType = AbilityType.Q,
                            Name = new GameStringText("value"),
                        },
                    ]
                },
            },
        };

        // act
        JsonSerializer.Serialize(unit, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["ability"]["name"].KeyValuePairs["abil1|button1|Q"].RawText.Should().Be("value");
    }

    [TestMethod]
    public void SerializationModifiers_PropertyIsTalent_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("heroId")
        {
            Name = new GameStringText("heroName"),
            Talents =
            {
                {
                    TalentTier.Level4,
                    [
                        new Talent()
                        {
                            TalentElementId = "talent1",
                            ButtonElementId = "button1",
                            AbilityType = AbilityType.Q,
                            Tier = TalentTier.Level4,
                            Name = new GameStringText("talentName"),
                        },
                    ]
                },
            },
        };

        // act
        JsonSerializer.Serialize(hero, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["talent"]["name"].KeyValuePairs["talent1|button1|Q|Level4"].RawText.Should().Be("talentName");
    }

    [TestMethod]
    public void SerializationModifiers_HeroInnerGameStringTextProperties_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero = new("heroId")
        {
            Name = new GameStringText("heroName"),
            Life =
            {
                LifeMax = 110,
                LifeType = new GameStringText("Health"),
            },
            Energy =
            {
                EnergyMax = 120,
                EnergyType = new GameStringText("Energy"),
            },
            Shield =
            {
                ShieldMax = 130,
                ShieldType = new GameStringText("Shield"),
            },
        };

        // act
        JsonSerializer.Serialize(hero, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["hero"]["lifeType"].KeyValuePairs["heroId"].RawText.Should().Be("Health");
        gameStringItemDictionary["hero"]["energyType"].KeyValuePairs["heroId"].RawText.Should().Be("Energy");
        gameStringItemDictionary["hero"]["shieldType"].KeyValuePairs["heroId"].RawText.Should().Be("Shield");
    }

    [TestMethod]
    public void SerializationModifiers_UnitInnerGameStringTextProperties_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Unit unit = new("unitId")
        {
            Name = new GameStringText("unitName"),
            Life =
            {
                LifeMax = 110,
                LifeType = new GameStringText("Health"),
            },
            Energy =
            {
                EnergyMax = 120,
                EnergyType = new GameStringText("Energy"),
            },
            Shield =
            {
                ShieldMax = 130,
                ShieldType = new GameStringText("Shield"),
            },
        };

        // act
        JsonSerializer.Serialize(unit, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["unit"]["lifeType"].KeyValuePairs["unitId"].RawText.Should().Be("Health");
        gameStringItemDictionary["unit"]["energyType"].KeyValuePairs["unitId"].RawText.Should().Be("Energy");
        gameStringItemDictionary["unit"]["shieldType"].KeyValuePairs["unitId"].RawText.Should().Be("Shield");
    }

    [TestMethod]
    public void SerializationModifiers_IEnumerableGameStringText_GameStringItemDictionaryHasPropertyName()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Hero hero1 = new("heroId1")
        {
            Name = new GameStringText("heroName"),
            Roles =
            {
                new GameStringText("Role1"),
            },
        };

        Hero hero2 = new("heroId2")
        {
            Name = new GameStringText("heroName"),
            Roles =
            {
                new GameStringText("Role11"),
                new GameStringText("Role22"),
            },
        };

        // act
        JsonSerializer.Serialize(hero1, jsonSerializerOptions); // serialize to get the gameStringItemDictionary
        JsonSerializer.Serialize(hero2, jsonSerializerOptions); // serialize to get the gameStringItemDictionary

        // assert
        gameStringItemDictionary["hero"]["roles"].KeyArrayPairs["heroId1"].Should().ContainSingle();
        gameStringItemDictionary["hero"]["roles"].KeyArrayPairs["heroId1"][0].RawText.Should().Be("Role1");

        gameStringItemDictionary["hero"]["roles"].KeyArrayPairs["heroId2"].Should().HaveCount(2);
        gameStringItemDictionary["hero"]["roles"].KeyArrayPairs["heroId2"][0].RawText.Should().Be("Role11");
        gameStringItemDictionary["hero"]["roles"].KeyArrayPairs["heroId2"][1].RawText.Should().Be("Role22");
    }

    [TestMethod]
    public void SerializationModifiers_SerializingMultipleElements_SetsGameStringItemDictionary()
    {
        // arrange
        GameStringItemDictionary gameStringItemDictionary = [];
        JsonSerializerOptions jsonSerializerOptions = GetExtractSerializerOptions(gameStringItemDictionary, LocalizedTextOption.Extract);

        Unit unit1 = new("unitId1")
        {
            Name = new GameStringText("value1"),
            Abilities =
            {
                {
                    AbilityTier.Mount,
                    [
                        new Ability()
                        {
                            AbilityElementId = "Mount",
                            ButtonElementId = "SummonMount",
                            AbilityType = AbilityType.Z,
                            CooldownText = new GameStringText("Cooldown: 4 seconds"),
                        },
                    ]
                },
            },
        };
        Unit unit2 = new("unitId2")
        {
            Name = new GameStringText("value2"),
            Description = new GameStringText("desc2"),
            Abilities =
            {
                {
                    AbilityTier.Mount,
                    [
                        new Ability()
                        {
                            AbilityElementId = "Mount",
                            ButtonElementId = "SummonMount",
                            AbilityType = AbilityType.Z,
                            CooldownText = new GameStringText("Cooldown: 6 seconds"),
                        },
                    ]
                },
            },
        };

        // act
        JsonSerializer.Serialize(unit1, jsonSerializerOptions);
        JsonSerializer.Serialize(unit2, jsonSerializerOptions);

        // assert
        gameStringItemDictionary["unit"]["name"].KeyValuePairs["unitId1"].RawText.Should().Be("value1");
        gameStringItemDictionary["unit"]["name"].KeyValuePairs["unitId2"].RawText.Should().Be("value2");
        gameStringItemDictionary["unit"]["description"].KeyValuePairs["unitId2"].RawText.Should().Be("desc2");
        gameStringItemDictionary["ability"]["cooldownText"].KeyValuePairs["Mount|SummonMount|Z"].RawText.Should().Be("Cooldown: 6 seconds");
    }

    private static JsonSerializerOptions GetExtractSerializerOptions(GameStringItemDictionary gameStringItemDictionary, LocalizedTextOption localizedTextOption)
    {
        JsonSerializerOptions jsonSerializerOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters =
            {
                new JsonStringEnumConverter(),
                new GameStringTextConverter(new GameStringTextConverterOptions() { GameStringTextType = GameStringTextType.RawText }),
            },
            TypeInfoResolver = new HeroesElementResolver()
            {
                Modifiers =
                {
                    typeInfo => JsonTypeInfoModifiers.SerializationModifiers(typeInfo, localizedTextOption, gameStringItemDictionary),
                },
            },
        };
        return jsonSerializerOptions;
    }

    // a set with neither a non-generic ICollection nor an IReadOnlyCollection, so its items can only be found with an enumerator
    // it counts the enumerators that are not disposed
    private sealed class EnumerableOnlySet : ISet<string>
    {
        private readonly HashSet<string> _items = new(StringComparer.Ordinal);

        public int OpenEnumerators { get; private set; }

        public int Count => _items.Count;

        public bool IsReadOnly => false;

        public bool Add(string item) => _items.Add(item);

        public void Clear() => _items.Clear();

        public bool Contains(string item) => _items.Contains(item);

        public void CopyTo(string[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

        public void ExceptWith(IEnumerable<string> other) => _items.ExceptWith(other);

        public IEnumerator<string> GetEnumerator()
        {
            OpenEnumerators++;

            return new TrackedEnumerator(this, _items.GetEnumerator());
        }

        public void IntersectWith(IEnumerable<string> other) => _items.IntersectWith(other);

        public bool IsProperSubsetOf(IEnumerable<string> other) => _items.IsProperSubsetOf(other);

        public bool IsProperSupersetOf(IEnumerable<string> other) => _items.IsProperSupersetOf(other);

        public bool IsSubsetOf(IEnumerable<string> other) => _items.IsSubsetOf(other);

        public bool IsSupersetOf(IEnumerable<string> other) => _items.IsSupersetOf(other);

        public bool Overlaps(IEnumerable<string> other) => _items.Overlaps(other);

        public bool Remove(string item) => _items.Remove(item);

        public bool SetEquals(IEnumerable<string> other) => _items.SetEquals(other);

        public void SymmetricExceptWith(IEnumerable<string> other) => _items.SymmetricExceptWith(other);

        public void UnionWith(IEnumerable<string> other) => _items.UnionWith(other);

        void ICollection<string>.Add(string item) => _items.Add(item);

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        private sealed class TrackedEnumerator(EnumerableOnlySet owner, IEnumerator<string> inner) : IEnumerator<string>
        {
            public string Current => inner.Current;

            object System.Collections.IEnumerator.Current => inner.Current;

            public bool MoveNext() => inner.MoveNext();

            public void Reset() => inner.Reset();

            public void Dispose()
            {
                owner.OpenEnumerators--;
                inner.Dispose();
            }
        }
    }
}