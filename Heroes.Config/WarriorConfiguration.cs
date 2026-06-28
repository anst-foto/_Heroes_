using System;

namespace Heroes.Config;

public class WarriorConfiguration : HeroConfigurationBase, IEquatable<WarriorConfiguration>
{
    public bool Equals(WarriorConfiguration? other)
    {
        return base.Equals(other);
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

        return Equals((WarriorConfiguration)obj);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public static bool operator ==(WarriorConfiguration? left, WarriorConfiguration? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(WarriorConfiguration? left, WarriorConfiguration? right)
    {
        return !Equals(left, right);
    }
}