using Microsoft.VisualStudio.TestTools.UnitTesting;
using Core;

namespace Core.Tests.MSTest
{
    [TestClass]
    public class ValidatorTests
    {
        [DataTestMethod]
        [DataRow("a@b.com", true)]
        [DataRow("test@example.com", true)]
        [DataRow("no_at_symbol", false)]
        [DataRow("invalid@", false)]
        [DataRow("nodomain.com", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void IsValidEmail_VariousEmails_ReturnsExpected(string email, bool expected)
            => Assert.AreEqual(expected, Validator.IsValidEmail(email));

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void EnsureAdult_Throws_WhenMinor()
            => Validator.EnsureAdult(17);

        [TestMethod]
        public void EnsureAdult_DoesNotThrow_WhenAdult()
            => Validator.EnsureAdult(18);

        [DataTestMethod]
        [DataRow("valid_login", true)]
        [DataRow("user123", true)]
        [DataRow("test_user", true)]
        [DataRow("abc", false)]
        [DataRow("invalid-login", false)]
        [DataRow("user@name", false)]
        [DataRow("", false)]
        public void IsValidLogin_VariousLogins_ReturnsExpected(string login, bool expected)
            => Assert.AreEqual(expected, Validator.IsValidLogin(login));
    }
}
