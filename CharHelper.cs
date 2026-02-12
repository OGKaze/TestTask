using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTask
{
   
        public static class CharHelper
        {
            private static readonly HashSet<char> _vowels = new HashSet<char>(
                new char[] {
                'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я',
                'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я',
                'a', 'e', 'i', 'o', 'u', 'y',
                'A', 'E', 'I', 'O', 'U', 'Y'
                }
            );

            public static bool IsLetter(char c)
            {
                return char.IsLetter(c);
            }

            public static bool IsVowel(char c)
            {
                return _vowels.Contains(c);
            }

            public static bool IsConsonant(char c)
            {
                return char.IsLetter(c) && !IsVowel(c);
            }

            public static char ToUpperInvariant(char c)
            {
                return char.ToUpperInvariant(c);
            }
        }
    
}
