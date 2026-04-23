using Gamestore.Application.Common.Slug;

namespace Gamestore.Tests.Application;

public class SlugGeneratorTests
{
    [Theory]
    [InlineData("Super Game Name", "super-game-name")]
    [InlineData("   spaced   name   ", "spaced-name")]
    public void GenerateProducesExpectedSlug(string input, string expected)
    {
        var actual = SlugGenerator.From(input);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("valid-slug-123")]
    [InlineData("abc")]
    public void IsValidReturnsTrueForValid(string key)
    {
        Assert.True(SlugGenerator.IsValid(key));
    }

    [Theory]
    [InlineData("")]
    [InlineData("UPPER-CASE")]
    [InlineData("bad slug")]
    [InlineData("xx")]
    public void IsValidReturnsFalseForInvalid(string key)
    {
        Assert.False(SlugGenerator.IsValid(key));
    }
}