using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzz
{
    public class FizzBuzzDetector
    {
        public FizzBuzzResult GetOverlappings(string input, bool keepPunctuation = false)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input string cannot be empty or null.");
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input string length must be between 7 and 100 characters.");
            }

            List<string> words = new List<string>();
            StringBuilder currentWord = new StringBuilder();
            List<int> newLines = new List<int>();

            foreach (char character in input)
            {
                if (char.IsLetterOrDigit(character))
                {
                    currentWord.Append(character);
                }
                else if (character == '\n')
                {
                    if (currentWord.Length > 0)
                    {
                        words.Add(currentWord.ToString() + " ");
                        currentWord.Clear();
                    }

                    newLines.Add(words.Count);
                }
                else
                {
                    if (character == ' ')
                    {
                        if (currentWord.Length > 0)
                        {
                            words.Add(currentWord.ToString() + " ");
                            currentWord.Clear();
                        }
                    }
                    else if (keepPunctuation && ".,!?".Contains(character))
                    {
                        currentWord.Append(character);
                    }
                }
            }

            if (currentWord.Length > 0)
            {
                words.Add(currentWord.ToString());
            }

            if (words.Count > 0)
            {
                words[words.Count - 1] = words[words.Count - 1].Trim();
            }

            StringBuilder result = new StringBuilder();

            int fizz = 0;
            int buzz = 0;
            int fizzBuzz = 0;

            for (int i = 0; i < words.Count; i++)
            {
                int position = i + 1;

                if (position % 15 == 0)
                {
                    result.Append("FizzBuzz ");
                    fizzBuzz++;
                }
                else if (position % 3 == 0)
                {
                    result.Append("Fizz ");
                    fizz++;
                }
                else if (position % 5 == 0)
                {
                    result.Append("Buzz ");
                    buzz++;
                }
                else
                {
                    result.Append(words[i]);
                }

                if (newLines.Contains(position))
                {
                    result.Append('\n');
                }
            }

            return new FizzBuzzResult
            {
                Output = result.ToString().Trim(),
                Fizz = fizz,
                Buzz = buzz,
                FizzBuzz = fizzBuzz,
                Count = fizz + buzz + fizzBuzz
            };
        }
    }
}
