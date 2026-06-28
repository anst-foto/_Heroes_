using System.Text.Json;

using Heroes.Config.Exceptions;

using Xunit;

namespace Heroes.Config.Test;

public class HeroesConfiguration_Test
{
    [Fact]
    public void GetFromFile_PositiveTest()
    {
        var expected = new HeroesConfiguration
        {
            WarriorConfiguration = new WarriorConfiguration { Health = 100, Damage = 10 },
            MageConfiguration = new MageConfiguration { Health = 80, Damage = 15, Mana = 100 }
        };

        var actual = HeroesConfiguration.GetFromFile("valid_config.json");
        
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetFromFile_NegativeTest_InvalidFile_JsonException()
    {
        var ex = Assert.Throws<FileConfigurationException>(() => HeroesConfiguration.GetFromFile("invalid_config.json"));
        Assert.IsType<JsonException>(ex.InnerException);
    }
}