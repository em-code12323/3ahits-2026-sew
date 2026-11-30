// ------------------------------
// Uebung_3_1
// ------------------------------

namespace Uebung_3_1;

using System;
using System.Reflection;

public class Complex
{
    private readonly double re;   // Realteil
    private readonly double im;   // Imaginärteil

    public Complex(double real, double imag)
    {
        re = real;
        im = imag;
    }

    public override string ToString()
    {

        return re + " + " + im + "i";
    }

    public double Abs()
    {
        double abs = Math.Sqrt(re * re + im * im);
        return abs;


    }

    public Complex Plus(Complex b)
    {
        return new Complex(re + b.re, im + b.im);

    }

    public Complex Times(Complex b)
    {
        return new Complex((re * b.re - (im * b.im)) + ((re * b.im) + (im * b.re)));


    }
    // lernen mehr lernen nicht vergessen

}
class Program
{
    static void Main(string[] args)
    {
    }
}
