namespace SunamoRegex.Tests;

/// <summary>
/// Tests of the br tag expression.
/// </summary>
public class BrTagRegexTests
{
    /// <summary>
    /// The br tag is matched in any casing.
    /// </summary>
    [Theory]
    [InlineData("<br>")]
    [InlineData("<BR />")]
    [InlineData("<Br/>")]
    public void BrTagIsCaseInsensitive(string tag)
    {
        Assert.Matches(RegexHelper.BrTagCaseInsensitiveRegex, tag);
    }
}
