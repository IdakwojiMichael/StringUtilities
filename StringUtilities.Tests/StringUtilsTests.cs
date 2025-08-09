using Xunit;

namespace StringUtilities.Tests
{
    public class StringUtilsTests
    {
        [Fact]
        public void IsPalindrome_WithPalindromeInput_ReturnsTrue()
        {
            // Arrange
            var input = "madam";

            // Act
            var result = StringUtilities.StringUtils.IsPalindrome(input);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsPalindrome_WithNonPalindromeInput_ReturnsFalse()
        {
            // Arrange
            var input = "hello";

            // Act
            var result = StringUtilities.StringUtils.IsPalindrome(input);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Reverse_WithInput_ReturnsReversedString()
        {
            // Arrange
            var input = "hello";

            // Act
            var result = StringUtilities.StringUtils.Reverse(input);

            // Assert
            Assert.Equal("olleh", result);
        }

        [Fact]
        public void CountVowels_WithInput_ReturnsCorrectCount()
        {
            // Arrange
            var input = "hello world";

            // Act
            var result = StringUtilities.StringUtils.CountVowels(input);

            // Assert
            Assert.Equal(3, result);  // 'e', 'o', 'o' are vowels
        }
    }
}
