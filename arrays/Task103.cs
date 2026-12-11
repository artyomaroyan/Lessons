namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 103. այն տարրերի միջին թվաբանականը , որոնց ինդեքսը որևէ բնական թվի քառակուսի է ;
 */
public class Task103 {
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static double Solution(int[] array) {
        var sum = 0;
        var count = 0;

        for (var i = 1; i * i < array.Length; i++) {
            sum += array[i * i];
            count++;
        }
        return count != 0 ? (double)sum / count : 0;
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}