namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 105. այն տարրերի գումարը , որոնց արժեքի և ինդեքսի գումարի քառակուսին առանց մնացորդի բաժանվում է տրված k ամբողջ թվին ;
 */
public class Task105 {
    private static readonly int K = Random.Shared.Next(1, 9);
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");
        Console.WriteLine($"K: {K}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static int Solution(int[] array) {
        var sum = 0;

        for (var i = 0; i < array.Length; i++) {
            var sumOfValInd = array[i] + i;
            var sumOfSquare = sumOfValInd * sumOfValInd;
            
            if (sumOfSquare % K != 0) continue;
            sum += array[i];
        }
        return sum;
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}