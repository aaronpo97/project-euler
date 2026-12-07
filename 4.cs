/*
Largest Palindrome Product
Problem 4

A palindromic number reads the same both ways. The largest palindrome made from the product of two
2-digit numbers is 9009 = 91 × 99.

Find the largest palindrome made from the product of two 3-digit numbers.
*/

public class Program
{
    private const long FactorMin = 1;
    private const long FactorMax = 99999999;

    private static bool IsNumericPalindrome(long num)
    {
        List<long> digits = [];

        while (num > 0)
        {
            long remainder = num % 10;
            digits.Add(remainder);
            num /= 10;
        }

        List<long> reversed = [.. digits.AsEnumerable().Reverse()];

        return digits.SequenceEqual(reversed);
    }

    private record Multiplication(long FirstFactor, long SecondFactor)
    {
        public long Product()
        {
            return checked(FirstFactor * SecondFactor);
        }
    }

    public static void Main(string[] args)
    {
        var timer = new System.Diagnostics.Stopwatch();
        timer.Start();

        long best = long.MinValue;
        Multiplication? bestMultiplication = null;

        for (long a = FactorMax; a >= FactorMin; --a)
        {
            // early exit if the maximum possible product with 'a' is less than or equal to the best found so far
            if (a * FactorMax <= best)
                break;

            for (long b = FactorMax; b >= a; --b)
            {
                Multiplication multiplication = new(a, b);

                long product = multiplication.Product();
                if (multiplication.Product() <= best)
                    break;

                if (IsNumericPalindrome(product))
                {
                    best = product;
                    bestMultiplication = multiplication;
                }
            }
        }

        Console.WriteLine(
            $"""
            The maximum palindromic product of two integers:
                a, b ∈ [{FactorMin}, {FactorMax}]

            is {best}, which is the product of:
                {bestMultiplication?.FirstFactor} × {bestMultiplication?.SecondFactor}
            """
        );

        timer.Stop();

        Console.WriteLine($"\n\nExecution time: {timer.ElapsedMilliseconds} ms");
    }
}
