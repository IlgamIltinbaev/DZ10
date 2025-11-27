namespace ComplexClass
{
    public class Complex
    {
        public double Real { get; }
        public double Imaginary { get; }
        public Complex(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }
        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Real * b.Real - a.Imaginary * b.Imaginary, a.Real * b.Imaginary + a.Imaginary * b.Real);
        }
        public override bool Equals(object obj)
        {
            if (obj is Complex c)
            {
                return (this.Real == c.Real) && (this.Imaginary==c.Imaginary);
            }
            return false;
        }
        public override string ToString()
        { 
            return $"{Real} + {Imaginary}i";
        }
    }
}