using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PartnerManagementSystem.Tests
{
    [TestClass]
    public class MaterialsCalculatorTests
    {
        private int CalculateRequiredMaterials (int productQuantity,
                                            double param1, double param2,
                                            double coefficient, double defectPercentage)
        {
            // Проверка корректности входных параметров
            if (productQuantity <= 0 || param1 <= 0 || param2 <= 0 || coefficient <= 0 || defectPercentage < 0)
                return -1;

            // Расчет количества материала на одну единицу продукции
            double materialPerUnit = param1 * param2 * coefficient;

            // Расчет общего количества материала с учетом брака
            double totalMaterial = materialPerUnit * productQuantity;
            double materialWithDefect = totalMaterial * (1 + defectPercentage / 100);

            // Округление до целого числа в большую сторону
            return (int)System.Math.Ceiling (materialWithDefect);
        }

        [TestMethod]
        public void CalculateMaterials_ValidInputs_ReturnsCorrectValue()
        {
            int result = CalculateRequiredMaterials(100, 2.0, 0.1, 1.5, 5.0);
            Assert.AreEqual(32, result);
        }

        [TestMethod]
        public void CalculateMaterials_ZeroQuantity_ReturnsError()
        {
            int result = CalculateRequiredMaterials(0, 1.0, 1.0, 1.0, 5.0);
            Assert.AreEqual(-1, result);
        }

    }
}