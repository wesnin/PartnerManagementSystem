using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Mail;

namespace PartnerManagementSystem.Tests
{
    [TestClass]
    public class EmailValidationTests
    {
        [TestMethod]
        public void IsValidEmail_CorrectEmail_ReturnsTrue ()
        {
            // Arrange
            string email = "partner@example.com";

            // Act
            bool result = IsValidEmail (email);

            // Assert
            Assert.IsTrue (result, "Корректный email должен быть принят");
        }

        //Проверяет, что email без символа @ отклоняется.
        [TestMethod]
        public void IsValidEmail_NoAtSymbol_ReturnsFalse ()
        {
            string email = "invalid-email.com";
            bool result = IsValidEmail (email);
            Assert.IsFalse (result, "Email без @ должен быть отклонён");
        }

        private bool IsValidEmail (string email)
        {
            try
            {
                var addr = new MailAddress (email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}