namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 106. այն տարրերի քանակը , որոնց արժեքի և ինդեքսի տարբերությունը բացարձակ արժեքով մեծ է տրված k թվից ;
 */
public class Task106 {
    private static readonly int K = Random.Shared.Next(1, 9);
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");
        Console.WriteLine($"K: {K}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static int Solution(int[] array) {
        var count = 0;
        
        for (var i = 0; i < array.Length; i++) {
            var difference = Math.Abs(array[i] - i);
            if (difference <= K) continue;
            count++;
        }
        return count;
        // return array.Select((t, i) => Math.Abs(t - i)).Count(difference => difference > K);
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}