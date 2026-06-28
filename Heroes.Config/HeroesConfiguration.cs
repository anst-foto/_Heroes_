using System;
using System.IO;
using System.Text.Json;

using Heroes.Config.Exceptions;

namespace Heroes.Config;

public partial class HeroesConfiguration
{
    public WarriorConfiguration WarriorConfiguration { get; init; }
    public MageConfiguration MageConfiguration{ get ;init; }

    public static HeroesConfiguration GetFromFile(string path = "heroes_configuration.json")
    {
        try
        {
            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<HeroesConfiguration>(json);
            return config ?? throw new NullReferenceException("десериализация не удалась");
        }
        catch (Exception e)
        {
            throw new FileConfigurationException(e);
        }
    }
}