internal static class Program {
    private static void Main() {
        var calculator = new Calculator();

        char[,] b = {
            {'a', 'b', 'c', 'd', 'e'},
            {(char)1, (char)2, (char)3, (char)4, (char)5},
            {(char)6, (char)7, (char)8, (char)9, (char)10},
        };

        Console.WriteLine("Задана матриця B:");
        DumpMatrix(b);

        var c = calculator.Transpose(b);

        Console.WriteLine("Траспонована матриця C:");
        DumpMatrix(c);

        var averages = calculator.GetColumnsAverage(c);

        Console.WriteLine("Середнє значення елементів кожного стовпчика матриці C:");
        for (int i = 0; i < averages.Length; i++) {
            Console.Write($"{(int)averages[i]}\t");
        }
        Console.WriteLine();
    }

    private static void DumpMatrix(char[,] matrix) {
        for (int i = 0; i < matrix.GetLength(0); i++) {
            for (int j = 0; j < matrix.GetLength(1); j++) {
                Console.Write($"{(int)matrix[i, j]}\t");
            }
            Console.WriteLine();
        }
    }
}
