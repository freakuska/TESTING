using NUnit.Framework;
using Core;

namespace Core.Tests.NUnit;

[TestFixture]
public class ValidatorTests
{
    [TestCase("a@b.com", true)]
    [TestCase("test@example.com", true)]
    [TestCase("no_at_symbol", false)]
    [TestCase("invalid@", false)]
    [TestCase("", false)]
    public void IsValidEmail_Works(string email, bool expected)
        => Assert.That(Validator.IsValidEmail(email), Is.EqualTo(expected));

    [Test]
    public void EnsureAdult_Throws_WhenMinor()
        => Assert.Throws<ArgumentException>(() => Validator.EnsureAdult(17));

    [Test]
    public void EnsureAdult_DoesNotThrow_WhenAdult()
        => Validator.EnsureAdult(18);

    [TestCase("valid_login", true)]
    [TestCase("user123", true)]
    [TestCase("abc", false)]
    [TestCase("invalid-login", false)]
    public void IsValidLogin_Works(string login, bool expected)
        => Assert.That(Validator.IsValidLogin(login), Is.EqualTo(expected));
}