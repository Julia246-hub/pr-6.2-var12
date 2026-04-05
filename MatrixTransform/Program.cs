using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // 1. Открываем файл input.txt для чтения
            StreamReader reader = new StreamReader("input.txt");

            // 2. Читаем первую строку: количество строк и столбцов
            string firstLine = reader.ReadLine();
            if (firstLine == null)
            {
                Console.WriteLine("Файл пуст!");
                reader.Close();
                return;
            }

            string[] dimensions = firstLine.Split(' ');
            int rows = int.Parse(dimensions[0]);
            int cols = int.Parse(dimensions[1]);

            // 3. Создаём матрицу
            int[,] matrix = new int[rows, cols];

            // 4. Заполняем матрицу из остальных строк
            for (int i = 0; i < rows; i++)
            {
                string line = reader.ReadLine();
                if (line == null)
                {
                    Console.WriteLine("Недостаточно строк в файле!");
                    reader.Close();
                    return;
                }
                string[] numbers = line.Split(' ');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(numbers[j]);
                }
            }
            reader.Close();

            // 5. Обработка матрицы: поиск удвоенных нечётных чисел и замена
            int count = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int val = matrix[i, j];
                    // Проверка: чётное и половина нечётная
                    if (val % 2 == 0 && (val / 2) % 2 != 0)
                    {
                        count++;
                        matrix[i, j] = val / 2; // замена на нечётное число
                    }
                }
            }

            // 6. Запись результата в output.txt
            StreamWriter writer = new StreamWriter("output.txt");
            // Сначала записываем количество
            writer.WriteLine(count);
            // Затем преобразованную матрицу
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    writer.Write(matrix[i, j]);
                    if (j < cols - 1) writer.Write(" ");
                }
                writer.WriteLine();
            }
            writer.Close();

            // 7. Вывод на экран (для контроля)
            Console.WriteLine($"Найдено удвоенных нечётных чисел: {count}");
            Console.WriteLine("Преобразованная матрица записана в output.txt");
            Console.WriteLine("Содержимое output.txt:");
            StreamReader outputReader = new StreamReader("output.txt");
            Console.WriteLine(outputReader.ReadToEnd());
            outputReader.Close();
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Ошибка: файл input.txt не найден. Поместите его в папку с программой.");
        }
        catch (Exception e)
        {
            Console.WriteLine("Ошибка: " + e.Message);
        }
    }
}