namespace Heroes.Config;

public record MageConfiguration : HeroConfigurationBase
{
    public uint Mana { get; init; }
}