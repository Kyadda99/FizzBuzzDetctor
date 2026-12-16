using FizzBuzz;
using Xunit;

public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector;

    public FizzBuzzDetectorTests()
    {
        _detector = new FizzBuzzDetector();
    }

    [Fact]
    public void TestThirdWord()
    {
        // Test checks if third word is Fizz
        var result = _detector.GetOverlappings("one two three");

        Assert.Equal("one two Fizz", result.Output);
    }

    [Fact]
    public void TestFifthWord()
    {
        // Test checks if fifth word is Buzz
        var result = _detector.GetOverlappings("one two three four five");

        Assert.Equal("one two Fizz four Buzz", result.Output);
    }

    [Fact]
    public void TestFifteenthWord()
    {
        // Test checks if fifteenth word is FizzBuzz
        string words = string.Join(" ", System.Linq.Enumerable.Repeat("word", 15));

        var result = _detector.GetOverlappings(words);

        Assert.Equal(1, result.FizzBuzz);
    }

    [Fact]
    public void TestCounts()
    {
        // Test checks if all replacement counts are correct
        string words = string.Join(" ", System.Linq.Enumerable.Repeat("word", 15));

        var result = _detector.GetOverlappings(words);

        Assert.Equal(4, result.Fizz);
        Assert.Equal(2, result.Buzz);
        Assert.Equal(1, result.FizzBuzz);
        Assert.Equal(7, result.Count);
    }

    [Fact]
    public void TestPunctuationFalse()
    {
        // Test checks punctuation when keepPunctuation is false
        var result = _detector.GetOverlappings("one, two! three.", keepPunctuation: false);

        Assert.Equal("one two Fizz", result.Output);
    }

    [Fact]
    public void TestPunctuationTrue()
    {
        // Test checks punctuation when keepPunctuation is true
        var result = _detector.GetOverlappings("one, two three", keepPunctuation: true);

        Assert.Equal("one, two Fizz", result.Output);
    }

    [Fact]
    public void TestOverlengthString()
    {
        // Test checks if strings longer than 100 characters raise an error
        string longString = string.Join(" ",System.Linq.Enumerable.Repeat("word", 101));

        Assert.Throws<System.ArgumentException>(() => _detector.GetOverlappings(longString));
    }

    [Fact]
    public void TestShortString()
    {
        // Test checks if strings shorter than 7 characters raise an error
        string shortString = "123456";

        Assert.Throws<System.ArgumentException>(() => _detector.GetOverlappings(shortString));
    }

    [Fact]
    public void TestAssignmentExample()
    {
        // Test checks output and count for the example from the assignment
        var result = _detector.GetOverlappings("Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow");

        Assert.Equal("Mary had Fizz little Buzz\nFizz lamb, little Fizz\nBuzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz", result.Output);
        Assert.Equal(9, result.Count);
    }

    [Fact]
    public void TestCommasWithoutSpaces()
    {
        // Test checks if commas separate words
        var result = _detector.GetOverlappings("one,two,three four five");

        Assert.Equal("one,two,Fizz four Buzz", result.Output);
    }

    [Fact]
    public void TestFizzBuzzInInput()
    {
        // Test checks if Fizz and Buzz already in input are counted
        var result = _detector.GetOverlappings("Fizz Buzz three");

        Assert.Equal("Fizz Buzz Fizz", result.Output);
        Assert.Equal(3, result.Count);
    }
}
