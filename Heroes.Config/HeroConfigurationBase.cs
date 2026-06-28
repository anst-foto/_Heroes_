using System;

namespace Heroes.Config;

public abstract class HeroConfigurationBase : IEquatable<HeroConfigurationBase>
{
    public uint Health { get; init; }
    public uint Damage { get ;init; }

    public bool Equals(HeroConfigurationBase? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Health == other.Health && Damage == other.Damage;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
        {
            return false;
        }

        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj.GetType() != GetType())
        {
            return false;
        }

        return Equals((HeroConfigurationBase)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Health, Damage);
    }

    public static bool operator ==(HeroConfigurationBase? left, HeroConfigurationBase? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(HeroConfigurationBase? left, HeroConfigurationBase? right)
    {
        return !Equals(left, right);
    }
}