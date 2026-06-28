using System;

namespace Heroes.Config;

public partial class HeroesConfiguration : IEquatable<HeroesConfiguration>
{
    public bool Equals(HeroesConfiguration? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return WarriorConfiguration.Equals(other.WarriorConfiguration) && MageConfiguration.Equals(other.MageConfiguration);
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

        return Equals((HeroesConfiguration)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(WarriorConfiguration, MageConfiguration);
    }

    public static bool operator ==(HeroesConfiguration? left, HeroesConfiguration? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(HeroesConfiguration? left, HeroesConfiguration? right)
    {
        return !Equals(left, right);
    }
}