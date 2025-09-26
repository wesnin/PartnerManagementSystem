using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PartnerManagementSystem.Tests
{
    [TestClass]
    public class AuthenticationTests
    {
        private bool Authenticate (string username, string password, out string role)
        {
            role = null;

            if (username == "admin" && password == "admin12345")
            {
                role = "Администратор";
                return true;
            }
            if (username == "kladovshik" && password == "klad123456")
            {
                role = "Кладовщик";
                return true;
            }
            if (username == "partner" && password == "partner123")
            {
                role = "Партнер";
                return true;
            }

            return false;
        }

        [TestMethod]
        public void ValidAdminCredentials_ShouldReturnAdminRole ()
        {
            bool result = Authenticate ("admin", "admin12345", out string role);
            Assert.IsTrue (result);
            Assert.AreEqual ("Администратор", role);
        }

        [TestMethod]
        public void NonExistentUser_ShouldFail ()
        {
            bool result = Authenticate ("unknown", "any", out string role);
            Assert.IsFalse (result);
            Assert.IsNull (role);
        }
    }
}