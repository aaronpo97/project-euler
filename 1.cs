/*
Multiples of 3 or 5
Problem 1

If we list all the natural numbers below 10 that are multiples of 3 or 5, we get 3, 5, 6 and 9.
The sum of these multiples is 23.

Find the sum of all the multiples of 3 or 5 below 1000.
*/

using System;

public class Program
{
    private const int UpperBound = 1000000;

    private static readonly int[] Divisors = [2, 3, 5];

    private static bool IsMultipleOf(int value, int divisor)
    {
        // value is a multiple of divisor
        // iff
        // value % divisor == 0

        if (divisor == 0)
            throw new ArgumentOutOfRangeException(nameof(divisor), "Divisor must be non-zero.");

        return value % divisor == 0;
    }

    public static void Main(string[] args)
    {
        int sum = 0;

        for (int candidate = 0; candidate < UpperBound; ++candidate)
        {
            foreach (int divisor in Divisors)
            {
                if (!IsMultipleOf(candidate, divisor))
                    continue;

                sum += candidate;
                break; // short circuit if a multiple in the list is found
            }
        }
        Console.WriteLine();
        Console.WriteLine(sum);
    }
}
