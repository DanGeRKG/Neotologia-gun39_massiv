namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            // Первые 8 чисел Фибоначчи
            int[] fibonacci = { 0, 1, 1, 2, 3, 5, 8, 13 };
            Console.WriteLine("Задание 1: числа Фибоначчи");
            Console.WriteLine(string.Join(", ", fibonacci));
            Console.WriteLine();

            // Задание 2 
            // Названия 12 месяцев года
            string[] months = {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            };
            Console.WriteLine("Задание 2: месяцы");
            Console.WriteLine(string.Join(", ", months));
            Console.WriteLine();

            // Задание 3
            // Матрица 3x3 степени чисел 2, 3, 4
            int[,] matrix = new int[3, 3]
            {
                { (int)Math.Pow(2, 1), (int)Math.Pow(3, 1), (int)Math.Pow(4, 1) },
                { (int)Math.Pow(2, 2), (int)Math.Pow(3, 2), (int)Math.Pow(4, 2) },
                { (int)Math.Pow(2, 3), (int)Math.Pow(3, 3), (int)Math.Pow(4, 3) }
            };
            Console.WriteLine("Задание 3: матрица 3x3");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    Console.Write(matrix[i, j] + " ");
                Console.WriteLine();
            }
            Console.WriteLine();

            //Задание 4
            // Ломанный массив
            double[][] jaggedArray = new double[3][];
            jaggedArray[0] = new double[] { 1, 2, 3, 4, 5 };
            jaggedArray[1] = new double[] { Math.E, Math.PI };
            jaggedArray[2] = new double[]
            {
                Math.Log10(1),
                Math.Log10(10),
                Math.Log10(100),
                Math.Log10(1000)
            };

            Console.WriteLine("Задание 4: ломанный массив (jagged array)");
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                Console.WriteLine($"Массив {i + 1}: " + string.Join(", ", jaggedArray[i]));
            }
            Console.WriteLine();

            // Задание 5
            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            Array.Copy(array, array2, 3);

            Console.WriteLine("Задание 5: после копирования");
            Console.WriteLine("array2 = " + string.Join(", ", array2));
            Console.WriteLine();

            // Задание 6
            Array.Resize(ref array, array.Length * 2);

            Console.WriteLine("Задание 6: после изменения размера array");
            Console.WriteLine("array = " + string.Join(", ", array));
            Console.WriteLine($"Новая длина массива: {array.Length}");
        }
    }
}