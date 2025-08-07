using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vowel_Replacer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> originalWords = new List<string>();
            List<string> modifiedWords = new List<string>();

            Console.WriteLine("Enter words (one per line, blank line to finish):");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(input))
                {
                    break;
                }

                originalWords.Add(input);

                char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
                char[] wordChars = input.ToCharArray();

                for (int i = 0; i < wordChars.Length; i++)
                {
                    if (Array.IndexOf(vowels, wordChars[i]) >= 0)
                    {
                        wordChars[i] = '*';
                    }
                }

                modifiedWords.Add(new string(wordChars));
            }
            Console.WriteLine("\nOriginal\tModified");

            for (int i = 0; i < originalWords.Count; i++)
            {
                Console.WriteLine($"{originalWords[i]}\t\t{modifiedWords[i]}");
            }

        }
    }
}
