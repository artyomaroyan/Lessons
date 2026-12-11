namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 104. այն տարրերի միջին քառակուսայինը , որոնց արժեքը մեծ է ինդեքսի արժեքից ;
 */
public class Task104 {
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static double Solution(int[] array) {
        var average = 0;
        var count = 0;
        var sumOfSquares = 0;

        for (var i = 0; i < array.Length; i++) {
            if (array[i] <= i) continue;
            sumOfSquares += array[i] * array[i];
            count++;
            average = sumOfSquares / count;
        }
        return count == 0 ? 0 : Math.Sqrt(average);
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}