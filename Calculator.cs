public class Calculator {
    public char[,] Transpose(char[,] input) {
        var inputRows = input.GetLength(0);
        var inputColumns = input.GetLength(1);

        if (inputRows <= 0 || inputColumns <= 0) {
            throw new ArgumentException("Матриця пуста.");
        }

        char[,] result = new char[inputColumns, inputRows];

        for (int i = 0; i < inputRows; i++) {
            for (int j = 0; j < inputColumns; j++) {
                result[j, i] = input[i, j];
            }
        }

        return result;
    }

    public char[] GetColumnsAverage(char[,] input) {
        var rows = input.GetLength(0);
        var columns = input.GetLength(1);

        if (rows <= 0 || columns <= 0) {
            throw new ArgumentException("Матриця пуста.");
        }

        char[] result = new char[columns];

        for (int i = 0; i < columns; i++) {
            int sum = 0;
            for (int j = 0; j < rows; j++) {
                sum += input[j, i];
            }
            result[i] = (char)(sum / rows);
        }

        return result;
    }
}
