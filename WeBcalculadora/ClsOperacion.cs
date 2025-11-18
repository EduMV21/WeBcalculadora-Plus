using System;

namespace WeBcalculadora
{
    public class ClsOperacionAritmetica
    {
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }

        public ClsOperacionAritmetica(double n1, double n2 = 0)
        {
            Numero1 = n1;
            Numero2 = n2;
        }

        // --- OPERACIONES BÁSICAS ---
        public double Sumar() => Numero1 + Numero2;
        public double Restar() => Numero1 - Numero2;
        public double Multiplicar() => Numero1 * Numero2;

        public double Dividir()
        {
            if (Numero2 == 0)
                throw new Exception("No se puede dividir entre cero.");
            return Numero1 / Numero2;
        }

        // --- OPERACIONES AVANZADAS ---

        public double Potencia2() => Math.Pow(Numero1, 2);
        public double Potencia3() => Math.Pow(Numero1, 3);
        public double RaizCuadrada()
        {
            if (Numero1 < 0)
                throw new Exception("No se puede calcular raíz de número negativo.");
            return Math.Sqrt(Numero1);
        }

        public long Factorial()
        {
            if (Numero1 < 0)
                throw new Exception("Factorial no aplica para negativos.");

            long n = (long)Numero1;
            long result = 1;

            for (int i = 1; i <= n; i++)
                result *= i;

            return result;
        }

        public long Fibonacci()
        {
            if (Numero1 < 0)
                throw new Exception("Fibonacci no aplica para negativos.");

            int n = (int)Numero1;

            if (n == 0) return 0;
            if (n == 1) return 1;

            long a = 0, b = 1, c = 0;

            for (int i = 2; i <= n; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }

            return c;
        }
    }
}