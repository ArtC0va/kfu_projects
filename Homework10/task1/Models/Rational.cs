namespace Homework10.task1.Models;

public class Rational
{
    public long Numerator { get; }

    public long Denominator { get; }

    public Rational(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
        }

        long divisor = Gcd(Math.Abs(numerator), Math.Abs(denominator));

        if (denominator < 0)
        {
            divisor = -divisor;
        }

        Numerator = numerator / divisor;
        Denominator = denominator / divisor;
    }

    private static long Gcd(long first, long second)
    {
        while (second != 0)
        {
            long remainder = first % second;
            first = second;
            second = remainder;
        }

        return first;
    }

    private static int Compare(Rational first, Rational second)
    {
        return (first.Numerator * second.Denominator).CompareTo(second.Numerator * first.Denominator);
    }

    public static Rational operator +(Rational first, Rational second)
    {
        return new Rational(
            first.Numerator * second.Denominator + second.Numerator * first.Denominator,
            first.Denominator * second.Denominator);
    }

    public static Rational operator -(Rational first, Rational second)
    {
        return new Rational(
            first.Numerator * second.Denominator - second.Numerator * first.Denominator,
            first.Denominator * second.Denominator);
    }

    public static Rational operator *(Rational first, Rational second)
    {
        return new Rational(first.Numerator * second.Numerator, first.Denominator * second.Denominator);
    }

    public static Rational operator /(Rational first, Rational second)
    {
        return new Rational(first.Numerator * second.Denominator, first.Denominator * second.Numerator);
    }

    public static Rational operator %(Rational first, Rational second)
    {
        Rational quotient = first / second;
        long whole = quotient.Numerator / quotient.Denominator;
        return first - second * new Rational(whole, 1);
    }

    public static Rational operator ++(Rational value)
    {
        return new Rational(value.Numerator + value.Denominator, value.Denominator);
    }

    public static Rational operator --(Rational value)
    {
        return new Rational(value.Numerator - value.Denominator, value.Denominator);
    }

    public static bool operator <(Rational first, Rational second)
    {
        return Compare(first, second) < 0;
    }

    public static bool operator >(Rational first, Rational second)
    {
        return Compare(first, second) > 0;
    }

    public static bool operator <=(Rational first, Rational second)
    {
        return Compare(first, second) <= 0;
    }

    public static bool operator >=(Rational first, Rational second)
    {
        return Compare(first, second) >= 0;
    }

    public static bool operator ==(Rational? first, Rational? second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.Numerator == second.Numerator && first.Denominator == second.Denominator;
    }

    public static bool operator !=(Rational? first, Rational? second)
    {
        return !(first == second);
    }

    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    public static explicit operator int(Rational value)
    {
        return (int)(value.Numerator / value.Denominator);
    }

    public static implicit operator float(Rational value)
    {
        return (float)value.Numerator / value.Denominator;
    }

    public static explicit operator Rational(float value)
    {
        return new Rational((long)Math.Round((double)value * 1_000_000), 1_000_000);
    }

    public override bool Equals(object? obj)
    {
        return obj is Rational other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public override string ToString()
    {
        return Denominator == 1 ? $"{Numerator}" : $"{Numerator}/{Denominator}";
    }
}