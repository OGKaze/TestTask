using System;
using System.Collections.Generic;
using System.IO;

namespace TestTask
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Проверка аргументов
                if (args.Length < 2)
                {
                    Console.WriteLine("Ошибка: Укажите пути к двум файлам!");
                    Console.WriteLine("Пример: TestTask.exe file1.txt file2.txt");
                    WaitForExit();
                    return;
                }

                // Проверка существования файлов
                if (!File.Exists(args[0]))
                {
                    Console.WriteLine($"Ошибка: Файл не найден - {args[0]}");
                    WaitForExit();
                    return;
                }

                if (!File.Exists(args[1]))
                {
                    Console.WriteLine($"Ошибка: Файл не найден - {args[1]}");
                    WaitForExit();
                    return;
                }

                var analyzer = new StatisticsAnalyzer();

                // Анализ первого файла (одиночные буквы)
                Console.WriteLine("Анализ одиночных букв (регистрозависимо)...");
                using (var stream = StreamFactory.CreateFileStream(args[0]))
                {
                    var singleStats = analyzer.AnalyzeSingleLetters(stream);
                    analyzer.RemoveStatsByType(singleStats, CharType.Vowel);
                    analyzer.PrintStatistics(singleStats, "Согласные буквы");
                }

                // Анализ второго файла (парные буквы)
                Console.WriteLine("\nАнализ парных букв (без учета регистра)...");
                using (var stream = StreamFactory.CreateFileStream(args[1]))
                {
                    var doubleStats = analyzer.AnalyzeDoubleLetters(stream);
                    analyzer.RemoveStatsByType(doubleStats, CharType.Consonants);
                    analyzer.PrintStatistics(doubleStats, "Парные гласные");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nКритическая ошибка: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            WaitForExit();
        }

        private static void WaitForExit()
        {
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}