namespace Lessons.arrays;

/*
 * Կազմել ծրագրեր , որոնք կհաշվեն և կտպեն n հատ ամբողջ տիպի տարրեր պարունակող միաչափ զանգվածի
 * 107. այն տարրերի քառակուսիների արտադրյալը , որոնց արժեքների և ինդեքսների արտադրյալը , 3-ի բաժանելիս կմնա 2 մնացորդ ;
 */
public class Task107 {
    public static void Main() {
        var numbers = GenerateRandomArray(10);
        Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

        var result = Solution(numbers);
        Console.WriteLine($"Result: {result}");
    }

    private static int Solution(int[] array) {
        var product = 1;

        for (var i = 0; i < array.Length; i++) {
            var prodOfValInd = array[i] * i;
            
            if (prodOfValInd % 3 != 2) continue;
            product *= array[i];
        }
        return product;
    }
    
    private static int[] GenerateRandomArray(int n) {
        var numbers = new int[n];
        for (var i = 0; i < numbers.Length; i++) {
            numbers[i] = Random.Shared.Next(-100, 100);
        }
        return numbers;
    }
}