namespace RationalClass
{
    public class Rational
    {
        private int _numerator;
        private int _denominator;
        public int Numerator
        {
            get => _numerator;
            private set => _numerator = value;
        }
        public int Denominator
        {
            get => _denominator;
            private set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменатель не может быть равен нулю");
                _denominator = value;
            }
        }
        public Rational(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
            Normalize();
        }
        public Rational(int numerator)
        {

            Numerator = numerator;
            Denominator = 1;
        }
        private void Normalize()
        {
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }

            int gcd = GCD(Math.Abs(Numerator), Denominator);
            Numerator /= gcd;
            Denominator /= gcd;
        }
        private void Normalize(Rational a)
        {
            if (a.Denominator < 0)
            {
                a.Numerator = -a.Numerator;
                a.Denominator = -a.Denominator;
            }

            int gcd = GCD(Math.Abs(a.Numerator), a.Denominator);
            a.Numerator /= gcd;
            a.Denominator /= gcd;
        }
        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        } //Наибольший общий делитель
        private static int LCM(int a, int b)
        {
            return Math.Abs(a * b) / GCD(a, b);
        } //Наименьшее общее кратное
        public static Rational operator +(Rational a, Rational b)
        {
            int lcm = LCM(a.Denominator, b.Denominator);
            int numerator = a.Numerator * (lcm / a.Denominator) + b.Numerator * (lcm / b.Denominator);
            return new Rational(numerator, lcm);
        }
        public static Rational operator -(Rational a, Rational b)
        {
            int lcm = LCM(a.Denominator, b.Denominator);
            int numerator = a.Numerator * (lcm / a.Denominator) - b.Numerator * (lcm / b.Denominator);
            return new Rational(numerator, lcm);
        }
        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
        }
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Деление на нулевую дробь");

            return new Rational(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
        }
        public static Rational operator %(Rational a, Rational b)
        {
            // Для дробей: a % b = a - (b * floor(a/b))
            Rational quotient = a / b;
            return a - (b * quotient);
        }
        public static Rational operator ++(Rational a)
        {
            return a + new Rational(1);
        }
        public static Rational operator --(Rational a)
        {
            return a - new Rational(1);
        }
        public static bool operator ==(Rational a, Rational b)
        {
            return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
        }
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }
        public static bool operator <(Rational a, Rational b)
        {
            return (a.Numerator * b.Denominator) < (b.Numerator * a.Denominator);
        }
        public static bool operator >(Rational a, Rational b)
        {
            return (a.Numerator * b.Denominator) > (b.Numerator * a.Denominator);
        }
        public static bool operator <=(Rational a, Rational b)
        {
            return (a < b) || (a == b);
        }
        public static bool operator >=(Rational a, Rational b)
        {
            return (a > b) || (a == b);
        }
        public static explicit operator float(Rational value)
        {
            return (float)value.Numerator / value.Denominator;
        }  // явное из Rational в float
        public static explicit operator int(Rational value)
        {
            return (int)Math.Round((float)value.Numerator / value.Denominator);
        } // Явное из Rational в int 
        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Rational))
                return false;
            return this == (Rational)obj;
        }
        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();

            if (Numerator == 0)
                return "0";

            return $"{Numerator}/{Denominator}";
        }
        public Rational Abs()
        {
            return new Rational(Math.Abs(Numerator/Denominator)*Denominator, Denominator);
        }
        public Rational Reciprocal()
        {
            return new Rational(Denominator, Numerator);
        }
        public Rational Pow(int exponent)
        {
            if (exponent == 0)
                return new Rational(1);
            if (exponent > 0)
                return new Rational((int)Math.Pow(Numerator, exponent), (int)Math.Pow(Denominator, exponent));
            exponent = -exponent;
            return new Rational((int)Math.Pow(Denominator, exponent), (int)Math.Pow(Numerator, exponent));
        }
    }
}