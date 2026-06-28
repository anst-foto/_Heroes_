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
}