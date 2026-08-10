using Xunit;
using Core;

namespace Core.Tests.Xunit;

public class ValidatorTests
{
    [Theory]
    [InlineData("a@b.com", true)]
    [InlineData("test@example.com", true)]
    [InlineData("no_at_symbol", false)]
    [InlineData("invalid@", false)]
    [InlineData("", false)]
    public void IsValidEmail_Works(string email, bool expected)
        => Assert.Equal(expected, Validator.IsValidEmail(email));

    [Fact]
    public void EnsureAdult_Throws_WhenMinor()
        => Assert.Throws<ArgumentException>(() => Validator.EnsureAdult(17));

    [Fact]
    public void EnsureAdult_DoesNotThrow_WhenAdult()
        => Validator.EnsureAdult(18);

    [Theory]
    [InlineData("valid_login", true)]
    [InlineData("user123", true)]
    [InlineData("abc", false)]
    [InlineData("invalid-login", false)]
    public void IsValidLogin_Works(string login, bool expected)
        => Assert.Equal(expected, Validator.IsValidLogin(login));
}