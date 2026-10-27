namespace Calculator
{
    public class Math
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            return a / b;
        }

        public long Factorial(int n)
        {
            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result = result * i;
            }
            return result;
        }

        public long Mod(long a, long b)
        {
            return a % b;
        }

        public long Div(long a, long b)
        {
            return a / b;
        }

        public double Percent(double number, double percent)
        {
            return number * percent / 100;
        }

        public double DPercent(double part, double whole)
        {
            return part / whole * 100;
        }
    }
}
