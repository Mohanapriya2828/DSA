using System;

namespace RecursiveAlgorithms.Models
{
    public class FactorialModel
    {
        public int Number { get; set; }

        public FactorialModel(int number)
        {
            Number = number;
        }
        public long CalculateFactorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * CalculateFactorial(n - 1);
        }
    }
}
