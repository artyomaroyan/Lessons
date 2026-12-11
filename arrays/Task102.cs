namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 102. այն տարրերի քառակուսիների գումարը , որոնց արժեքների և ինդեքսների գումարը առանց մնացորդի բաժանվում է 3-ի ;
 */
public class Task102 {
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static int Solution(int[] array) {
        var sum = 0;

        for (var i = 0; i < array.Length; i++) {
            var indexSum = array[i] + i;

            if (indexSum % 3 != 0) continue;
            var square = array[i] * array[i];
            sum += square;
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