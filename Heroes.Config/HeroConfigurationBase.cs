namespace Heroes.Config;

public abstract record HeroConfigurationBase
{
    public uint Health { get; init; }
    public uint Damage { get ;init; }
}