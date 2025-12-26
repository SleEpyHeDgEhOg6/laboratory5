using System;
public class MyMatrix
{
    private int[,] matrix;
    private int rows;
    private int cols;
    private static Random random = new Random();

    public MyMatrix(int rows, int cols, int minValue, int maxValue)
    {
        this.rows = rows;
        this.cols = cols;
        matrix = new int[rows, cols];
        Fill(minValue, maxValue);
    }
    public void Fill(int minValue, int maxValue) 
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = random.Next(minValue, maxValue + 1);
            }
        }
    }
    public void ChangeSize(int newRows, int newCols, int minValue, int maxValue)
    {
        int[,] newMatrix = new int[newRows, newCols];
        
        for (int i = 0; i < Math.Min(rows, newRows); i++)
        {
            for (int j = 0; j < Math.Min(cols, newCols); j++)
            {
                newMatrix[i, j] = matrix[i, j];
            }
        }
        
        for (int i = 0; i < newRows; i++) 
        {
            for (int j = 0; j < newCols; j++)
            {
                if (i >= rows || j >= cols)
                {
                    newMatrix[i, j] = random.Next(minValue, maxValue + 1);
                }
            }
        }
        
        matrix = newMatrix;
        rows = newRows;
        cols = newCols;
    }
    
    public void ShowPartialy(int startRow, int endRow, int startCol, int endCol)  //показывает матрицу в определенных границах
    {
        Console.WriteLine($"Строка/столбец матрицы [{startRow}:{endRow}, {startCol}:{endCol}]:");
        for (int i = startRow; i <= endRow && i < rows; i++)
        {
            for (int j = startCol; j <= endCol && j < cols; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    
    public void Show()
    {
        Console.WriteLine($"Вся матрица {rows}x{cols}:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    
    public int this[int row, int col]
    {
        get 
        {
            if (row < 0 || row >= rows || col < 0 || col >= cols)
                throw new IndexOutOfRangeException("Индекс не входит в матрицу");
            return matrix[row, col];
        }
        set 
        {
            if (row < 0 || row >= rows || col < 0 || col >= cols)
                throw new IndexOutOfRangeException("Индекс не входит в матрицу");
            matrix[row, col] = value;
        }
    }
    
    public int Rows => rows;
    public int Cols => cols;
}

class Program
{
    static void Main()
    {
        Console.Write("Введите минимальное значение: ");
        int min = int.Parse(Console.ReadLine());
        
        Console.Write("Введите максимальное значение: ");
        int max = int.Parse(Console.ReadLine());

        Console.WriteLine("\n1. Создаем матрицу 3x3:");
        MyMatrix matrix = new MyMatrix(3, 3, min, max);
        matrix.Show();

        Console.WriteLine($"matrix[0,0] = {matrix[0, 0]}");
        Console.WriteLine($"matrix[1,1] = {matrix[1, 1]}");
        Console.WriteLine($"matrix[2,2] = {matrix[2, 2]}");
        
        Console.WriteLine("\n3. Изменяем matrix[1,1] на 14:");
        matrix[1, 1] = 14;
        matrix.Show();
        
        Console.WriteLine("Часть матрицы :");
        matrix.ShowPartialy(0, 1, 1, 2);
        
        Console.WriteLine("Увеличиваем матрицу до 4x5:");
        matrix.ChangeSize(4, 5, min, max);
        matrix.Show();

        Console.WriteLine("Уменьшаем матрицу до 2x2:");
        matrix.ChangeSize(2, 2, min, max);
        matrix.Show();
        
        Console.WriteLine("Перезаполняем матрицу случайными числами:");
        matrix.Fill(min, max);
        matrix.Show();

    }
}
