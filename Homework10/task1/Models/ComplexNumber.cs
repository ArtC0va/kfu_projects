namespace Homework10.task1.Models;

public class ComplexNumber
{
    public double Real { get; }

    public double Imaginary { get; }

    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public static ComplexNumber operator +(ComplexNumber first, ComplexNumber second)
    {
        return new ComplexNumber(first.Real + second.Real, first.Imaginary + second.Imaginary);
    }

    public static ComplexNumber operator -(ComplexNumber first, ComplexNumber second)
    {
        return new ComplexNumber(first.Real - second.Real, first.Imaginary - second.Imaginary);
    }

    public static ComplexNumber operator *(ComplexNumber first, ComplexNumber second)
    {
        double real = first.Real * second.Real - first.Imaginary * second.Imaginary;
        double imaginary = first.Real * second.Imaginary + first.Imaginary * second.Real;
        return new ComplexNumber(real, imaginary);
    }

    public static bool operator ==(ComplexNumber? first, ComplexNumber? second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.Real == second.Real && first.Imaginary == second.Imaginary;
    }

    public static bool operator !=(ComplexNumber? first, ComplexNumber? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        return obj is ComplexNumber other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public override string ToString()
    {
        string sign = Imaginary < 0 ? "-" : "+";
        return $"{Real} {sign} {Math.Abs(Imaginary)}i";
    }
}