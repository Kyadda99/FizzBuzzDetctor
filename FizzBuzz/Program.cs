
using FizzBuzz;

FizzBuzzDetector detector = new FizzBuzzDetector();

string input = "one two three four five";

FizzBuzzResult result = detector.GetOverlappings(input);

Console.WriteLine("Output:");
Console.WriteLine(result.Output);

Console.WriteLine("Fizz: " + result.Fizz);
Console.WriteLine("Buzz: " + result.Buzz);
Console.WriteLine("FizzBuzz: " + result.FizzBuzz);
Console.WriteLine("Count: " + result.Count);


