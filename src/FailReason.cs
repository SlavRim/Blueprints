// FailReason.cs
// Copyright Karel Kroeze, 2019-2019

namespace Blueprints;

public struct FailReason : IEquatable<FailReason>
{
    public bool success;
    public string reason;

    public FailReason(bool success, string reason = null)
    {
        this.reason = reason;
        this.success = success;
    }

    public FailReason(string reason) : this(false, reason)
    {
    }

    public static implicit operator FailReason(string reason) => new(reason);

    public static implicit operator FailReason(bool success) => new(success);

    public static implicit operator bool(FailReason failReason) => failReason.success;

    public readonly bool Equals(FailReason other) => success == other.success && string.Equals(reason, other.reason);

    public override readonly bool Equals(object obj) => obj is FailReason other && Equals(other);

    public override int GetHashCode()
    {
        unchecked
        {
            return (success.GetHashCode() * 397) ^ (reason is not null ? reason.GetHashCode() : 0);
        }
    }

    public static bool operator ==(FailReason left, FailReason right) => left.Equals(right);

    public static bool operator !=(FailReason left, FailReason right) => !left.Equals(right);
}
