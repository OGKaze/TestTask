using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask
{
    internal class StatisticsAnalyzer
    {
            /// <summary>
            /// Анализ одиночных букв (регистрозависимый)
            /// </summary>
            public IList<LetterStats> AnalyzeSingleLetters(IReadOnlyStream stream)
            {
                var stats = new Dictionary<string, int>();

                stream.ResetPositionToStart();

                while (!stream.IsEof)
                {
                    try
                    {
                        char c = stream.ReadNextChar();

                        if (CharHelper.IsLetter(c))
                        {
                            string key = c.ToString();
                            if (stats.ContainsKey(key))
                                stats[key]++;
                            else
                                stats[key] = 1;
                        }
                    }
                    catch (EndOfStreamException)
                    {
                        break;
                    }
                }

                return stats.Select(kvp => new LetterStats(kvp.Key, kvp.Value)).ToList();
            }

            /// <summary>
            /// Анализ парных букв (без учета регистра)
            /// </summary>
            public IList<LetterStats> AnalyzeDoubleLetters(IReadOnlyStream stream)
            {
                var stats = new Dictionary<string, int>();
                char? previousChar = null;

                stream.ResetPositionToStart();

                while (!stream.IsEof)
                {
                    try
                    {
                        char currentChar = stream.ReadNextChar();

                        if (previousChar.HasValue &&
                            CharHelper.IsLetter(previousChar.Value) &&
                            CharHelper.IsLetter(currentChar))
                        {
                            if (CharHelper.ToUpperInvariant(previousChar.Value) ==
                                CharHelper.ToUpperInvariant(currentChar))
                            {
                                string key = $"{CharHelper.ToUpperInvariant(currentChar)}{CharHelper.ToUpperInvariant(currentChar)}";

                                if (stats.ContainsKey(key))
                                    stats[key]++;
                                else
                                    stats[key] = 1;
                            }
                        }

                        previousChar = currentChar;
                    }
                    catch (EndOfStreamException)
                    {
                        break;
                    }
                }

                return stats.Select(kvp => new LetterStats(kvp.Key, kvp.Value)).ToList();
            }

            /// <summary>
            /// Удаление статистики по типу букв
            /// </summary>
            public void RemoveStatsByType(IList<LetterStats> letters, CharType charType)
            {
                for (int i = letters.Count - 1; i >= 0; i--)
                {
                    var stat = letters[i];

                    if (string.IsNullOrEmpty(stat.Letter))
                        continue;

                    if (stat.Letter.Length == 1)
                    {
                        char c = stat.Letter[0];
                        bool shouldRemove = charType == CharType.Vowel
                            ? CharHelper.IsVowel(c)
                            : CharHelper.IsConsonant(c);

                        if (shouldRemove)
                            letters.RemoveAt(i);
                    }
                    else if (stat.Letter.Length == 2)
                    {
                        char c1 = stat.Letter[0];
                        char c2 = stat.Letter[1];

                        bool bothVowels = CharHelper.IsVowel(c1) && CharHelper.IsVowel(c2);
                        bool bothConsonants = CharHelper.IsConsonant(c1) && CharHelper.IsConsonant(c2);

                        bool shouldRemove = charType == CharType.Vowel
                            ? bothVowels
                            : bothConsonants;

                        if (shouldRemove)
                            letters.RemoveAt(i);
                    }
                }
            }

            /// <summary>
            /// Вывод статистики
            /// </summary>
            public void PrintStatistics(IEnumerable<LetterStats> letters, string title = "Статистика")
            {
                Console.WriteLine($"\n=== {title} ===");

                var orderedStats = letters.OrderBy(s => s.Letter);
                int total = 0;

                foreach (var stat in orderedStats)
                {
                    Console.WriteLine($"{stat.Letter} : {stat.Count}");
                    total += stat.Count;
                }

                Console.WriteLine($"ИТОГО: {total}");
            }
        }
    
}

