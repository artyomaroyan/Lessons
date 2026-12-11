namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 99. տրված m թվին բազմապատիկ տարրերի արտադրյալը ;
 */
public class Task099 {
    private static readonly int M = Random.Shared.Next(1, 9);
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");
        Console.WriteLine($"M: {M}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static int Solution(int[] array) {
        var product = 1;

        foreach (var e in array) {
            if (e % M != 0) continue;
            product *= e;
        }
        return product;
        // return array.Where(e => e % M == 0).Aggregate(1, (current, e) => current * e);
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}