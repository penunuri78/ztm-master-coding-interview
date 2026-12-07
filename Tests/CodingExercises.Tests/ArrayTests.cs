namespace CodingExercises.Tests;

public class ArraysTests
{
    [Theory]
    [InlineData(true, 2, 0, null, "a,b")]
    [InlineData(false, 2, 0, null, "a,b,c,d")]
    [InlineData(false, 2, 0, "x", "a,b,x,c,d")]
    [InlineData(false, 2, 1, null, "a,b,d")]
    [InlineData(false, 2, 1, "x", "a,b,x,d")]
    [InlineData(false, 2, 2, null, "a,b")]
    [InlineData(false, 2, 2, "x", "a,b,x")]
    [InlineData(false, 0, 1, null, "b,c,d")]
    [InlineData(false, 0, 1, "x", "x,b,c,d")]
    [InlineData(false, 0, 2, null, "c,d")]
    [InlineData(false, 0, 2, "x", "x,c,d")]
    [InlineData(false, 0, 3, null, "d")]
    [InlineData(false, 0, 3, "x", "x,d")]
    [InlineData(false, 0, 4, null, "")]
    [InlineData(false, 0, 4, "x", "x")]
    public void Splice_ReturnsExpectedArray(
        bool omitCount,
        int index,
        int count,
        string? newElement,
        string expectedItems)
    {
        string[] input = ["a", "b", "c", "d"];

        var result = omitCount
            ? Arrays.StaticArrays.Splice(input, index)
            : Arrays.StaticArrays.Splice(input, index, count, newElement);

        var expected = expectedItems.Length == 0 ? Array.Empty<string>() : expectedItems.Split(',');
        Assert.Equal(expected, result);
    }
}
