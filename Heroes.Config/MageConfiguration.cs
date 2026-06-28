using System;

namespace Heroes.Config;

public class MageConfiguration : HeroConfigurationBase, IEquatable<MageConfiguration>
{
    public uint Mana { get; init; }

    #region IEquatable
    public bool Equals(MageConfiguration? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return base.Equals(other) && Mana == other.Mana;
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

        return Equals((MageConfiguration)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Mana);
    }

    public static bool operator ==(MageConfiguration? left, MageConfiguration? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(MageConfiguration? left, MageConfiguration? right)
    {
        return !Equals(left, right);
    }
    #endregion
}