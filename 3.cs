/*
Largest Prime Factor
Problem 3

The prime factors of 13195 are 5, 7, 13 and 29.

What is the largest prime factor of the number 600851475143?
*/

public class Program
{
    /*
    algorithm Sieve of Eratosthenes is
        input:  an integer n > 1
        output: all prime numbers from 2 through n

        let A be an array of Boolean values, indexed by integers 2 to n,
            initially all set to true

        for i = 2, 3, 4, ..., not exceeding √n do
            if A[i] is true then
                for j = i2, i2+i, i2+2i, i2+3i, ..., not exceeding n do
                    set A[j] := false

        return all i such that A[i] is true
    */
    // OH NO! possible OOM on large n 😭
    static IEnumerable<long> SieveOfEratosthenes(long n)
    {
        if (n < 2)
            return [];

        bool[] isPrime = new bool[n + 1];
        Array.Fill(isPrime, true);

        isPrime[0] = false;
        isPrime[1] = false;

        for (long i = 2; i <= Math.Sqrt(n); ++i)
        {
            if (isPrime[i])
            {
                for (long j = i * i; j <= n; j += i)
                {
                    isPrime[j] = false;
                }
            }
        }

        return Enumerable.Range(2, (int)n - 1).Where(i => isPrime[i]).Select(i => (long)i);
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("The prime numbers between 1 and 100 are:");
        foreach (var prime in SieveOfEratosthenes(100))
        {
            Console.WriteLine(prime);
        }
    }
}
