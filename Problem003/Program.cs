/*
Largest Prime Factor
Problem 3

The prime factors of 13195 are 5, 7, 13 and 29.

What is the largest prime factor of the number 600851475143?
*/

public class Program
{
    // // OH NO! possible OOM on large n 😭
    // static IEnumerable<long> SieveOfEratosthenes(long n)
    // {
    //     if (n < 2)
    //         return [];

    //     bool[] isPrime = new bool[n + 1];
    //     Array.Fill(isPrime, true);

    //     isPrime[0] = false;
    //     isPrime[1] = false;

    //     for (long i = 2; i <= Math.Sqrt(n); ++i)
    //     {
    //         if (isPrime[i])
    //         {
    //             for (long j = i * i; j <= n; j += i)
    //             {
    //                 isPrime[j] = false;
    //             }
    //         }
    //     }

    //     return Enumerable.Range(2, (int)n - 1).Where(i => isPrime[i]).Select(i => (long)i);
    // }

    /*
        1. Handle edge cases: If n ≤ 1, there are no prime factors.
        2. Divide out 2: While n is even (n mod 2 = 0), record 2 as a prime factor and set n = n / 2.
        3. Check odd divisors up to √n: Start with divisor d = 3. While d × d ≤ n:
            • While n mod d = 0, record d as a prime factor and set n = n / d.
            • Increment d by 2 (d = d + 2).
        4. Check remaining factor: After the loop ends, if n > 2 (or n > 1), the remaining n is itself a prime factor—record it.
    */

    private static IEnumerable<long> GetPrimeFactors(long n)
    {
        if (n <= 1) // edge case: if n <= 1, there are no prime factors
            yield break;

        // Step 2: divide out 2 while n is even
        while (n % 2 == 0)
        {
            yield return 2;
            n /= 2;
        }

        long d = 3;

        while (d * d <= n)
        {
            while (n % d == 0)
            {
                yield return d;
                n /= d;
            }
            d += 2;
        }

        if (n > 1)
        {
            yield return n; // remaining n is a prime factor
        }
    }

    public static void Main()
    {
        long testNumber = 13195;
        IList<long> testPrimeFactors = [.. GetPrimeFactors(testNumber)];
        Console.WriteLine(
            $"The prime factors of {testNumber} are: {string.Join(", ", testPrimeFactors)}"
        );

        long number = 600851475143;
        long largestPrimeFactor = GetPrimeFactors(number).Max();
        Console.WriteLine($"The largest prime factor of {number} is: {largestPrimeFactor}");
    }
}
