using System;

namespace OOPLAST_ASSIGNMENT
{
    internal class Complex
    {
        public double real { get; set; }
        public double imaginary { get; set; }
        public Complex(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }
        public static Complex operator +(Complex r1, Complex i2)
        {
            return new Complex(r1.real + i2.real, r1.imaginary + i2.imaginary);
        }
        public static Complex operator -(Complex r1, Complex i2)
        {
            return new Complex(r1.real - i2.real, r1.imaginary - i2.imaginary);
        }
        public override string ToString()
        {
              return $"{real} + {imaginary}";
        }
    }
}
