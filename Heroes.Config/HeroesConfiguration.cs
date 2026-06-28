using System;
using System.IO;
using System.Text.Json;

using Heroes.Config.Exceptions;

using NLog;

namespace Heroes.Config;

public record HeroesConfiguration
{
    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
    
    public WarriorConfiguration WarriorConfiguration { get; init; }
    public MageConfiguration MageConfiguration{ get ;init; }

    public static HeroesConfiguration GetFromFile(string path = "heroes_configuration.json")
    {
        GlobalDiagnosticsContext.Set("ProjectName", $"{typeof(HeroesConfiguration).Assembly.GetName().Name}");
        
        try
        {
            Logger.Info($"Чтение файла конфигурации: '{path}'");
            var json = File.ReadAllText(path);
            Logger.Debug($"Прочитаны данные из конфигурационного JSON-файла: \n'{json}'.");
            
            Logger.Info("Десериализация...");
            var config = JsonSerializer.Deserialize<HeroesConfiguration>(json);
            Logger.Debug($"Десереиализованные данные: \n'{config}");
            
            return config ?? throw new NullReferenceException("десериализация не удалась");
        }
        catch (Exception e)
        {
            Logger.Error(e);
            throw new FileConfigurationException(e);
        }
    }
}