using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzz
{
    public class FizzBuzzDetector
    {
        public FizzBuzzResult GetOverlappings(string input, bool keepPunctuation = true)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input string cannot be empty or null.");
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input string length must be between 7 and 100 characters.");
            }

            StringBuilder result = new StringBuilder();
            StringBuilder currentWord = new StringBuilder();

            int position = 0;
            int fizz = 0;
            int buzz = 0;
            int fizzBuzz = 0;

            foreach (char character in input + " ")
            {
                if (char.IsLetterOrDigit(character) || character == '\'')
                {
                    currentWord.Append(character);
                    continue;
                }

                if (currentWord.Length > 0)
                {
                    position++;

                    string word = currentWord.ToString();
                    currentWord.Clear();

                    if (position % 15 == 0)
                    {
                        word = "FizzBuzz";
                    }
                    else if (position % 3 == 0)
                    {
                        word = "Fizz";
                    }
                    else if (position % 5 == 0)
                    {
                        word = "Buzz";
                    }

                    if (word == "FizzBuzz")
                    {
                        fizzBuzz++;
                    }
                    else if (word == "Fizz")
                    {
                        fizz++;
                    }
                    else if (word == "Buzz")
                    {
                        buzz++;
                    }

                    result.Append(word);
                }

                if (char.IsWhiteSpace(character) || keepPunctuation && ".,!?".Contains(character))
                {
                    result.Append(character);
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
