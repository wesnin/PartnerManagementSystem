using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class MaterialsCalculatorForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=ДЭЗахарченко;Integrated Security=True";

        public MaterialsCalculatorForm ()
        {
            InitializeComponent ();
            InitializeForm ();
            LoadProductTypes ();
            LoadMaterialTypes ();
        }

        private void InitializeForm ()
        {
            this.Text = "Калькулятор материалов для производства";
            this.BackColor = Color.White;
            this.Font = new Font ("Segoe UI", 9);

            lblTitle.ForeColor = Color.FromArgb (103, 186, 128);
            lblTitle.Font = new Font ("Segoe UI", 12, FontStyle.Bold);

            // Стилизация кнопки расчета
            btnCalculate.BackColor = Color.FromArgb (103, 186, 128);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;

            // Установка значений по умолчанию
            nudProductQuantity.Value = 100;
            nudParam1.Value = 1.0m;
            nudParam2.Value = 1.0m;
            nudCoefficient.Value = 1.0m;
            nudDefectPercentage.Value = 5.0m;
        }

        private void LoadProductTypes ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    // Используем реальные поля из таблицы Продукты
                    string query = "SELECT ProductID, Name FROM Продукты";
                    SqlDataAdapter adapter = new SqlDataAdapter (query, connection);
                    DataTable table = new DataTable ();
                    adapter.Fill (table);

                    cmbProductType.DataSource = table;
                    cmbProductType.DisplayMember = "Name";
                    cmbProductType.ValueMember = "ProductID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка загрузки типов продукции: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMaterialTypes ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    // Используем реальные поля из таблицы Материалы
                    string query = "SELECT MaterialID, Name FROM Материалы";
                    SqlDataAdapter adapter = new SqlDataAdapter (query, connection);
                    DataTable table = new DataTable ();
                    adapter.Fill (table);

                    cmbMaterialType.DataSource = table;
                    cmbMaterialType.DisplayMember = "Name";
                    cmbMaterialType.ValueMember = "MaterialID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка загрузки типов материалов: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int CalculateRequiredMaterials (int productTypeId, int materialTypeId, int productQuantity,
                                            double param1, double param2, double coefficient, double defectPercentage)
        {
            try
            {
                // Проверка существования типов продукции и материалов
                if (!ProductTypeExists (productTypeId) || !MaterialTypeExists (materialTypeId))
                    return -1;

                // Проверка корректности входных параметров
                if (productQuantity <= 0 || param1 <= 0 || param2 <= 0 || coefficient <= 0 || defectPercentage < 0)
                    return -1;

                // Расчет количества материала на одну единицу продукции
                double materialPerUnit = param1 * param2 * coefficient;

                // Расчет общего количества материала с учетом брака
                double totalMaterial = materialPerUnit * productQuantity;
                double materialWithDefect = totalMaterial * (1 + defectPercentage / 100);

                // Округление до целого числа в большую сторону
                return (int)Math.Ceiling (materialWithDefect);
            }
            catch
            {
                return -1;
            }
        }

        private bool ProductTypeExists (int productTypeId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = "SELECT COUNT(*) FROM Продукты WHERE ProductID = @ProductTypeId";
                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@ProductTypeId", productTypeId);
                    return (int)command.ExecuteScalar () > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool MaterialTypeExists (int materialTypeId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = "SELECT COUNT(*) FROM Материалы WHERE MaterialID = @MaterialTypeId";
                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@MaterialTypeId", materialTypeId);
                    return (int)command.ExecuteScalar () > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void btnCalculate_Click (object sender, EventArgs e)
        {
            try
            {
                if (cmbProductType.SelectedValue == null || cmbMaterialType.SelectedValue == null)
                {
                    lblResult.Text = "Ошибка: выберите тип продукции и материала";
                    lblResult.ForeColor = Color.Red;
                    return;
                }

                int productTypeId = Convert.ToInt32 (cmbProductType.SelectedValue);
                int materialTypeId = Convert.ToInt32 (cmbMaterialType.SelectedValue);
                int productQuantity = (int)nudProductQuantity.Value;
                double param1 = (double)nudParam1.Value;
                double param2 = (double)nudParam2.Value;
                double coefficient = (double)nudCoefficient.Value;
                double defectPercentage = (double)nudDefectPercentage.Value;

                int requiredMaterial = CalculateRequiredMaterials (
                    productTypeId, materialTypeId, productQuantity, param1, param2, coefficient, defectPercentage);

                if (requiredMaterial == -1)
                {
                    lblResult.Text = "Ошибка: неверные входные данные";
                    lblResult.ForeColor = Color.Red;
                }
                else
                {
                    string productName = cmbProductType.Text;
                    string materialName = cmbMaterialType.Text;
                    lblResult.Text = $"Для производства {productQuantity} ед. '{productName}'\n" +
                                   $"требуется {requiredMaterial} ед. материала '{materialName}'";
                    lblResult.ForeColor = Color.FromArgb (103, 186, 128);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка расчета: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowHelp_Click (object sender, EventArgs e)
        {
            string helpText = @"КАК ИСПОЛЬЗОВАТЬ КАЛЬКУЛЯТОР:

1. Выберите тип продукции и материала из списка
2. Укажите количество продукции для производства
3. Задайте параметры продукции (например, длина и ширина)
4. Укажите коэффициент расхода материала на единицу продукции
5. Задайте процент брака материала (обычно 5-10%)

ПРИМЕР РАСЧЕТА:
- Продукция: Паркетная доска
- Материал: Лак мебельный
- Количество: 100 единиц
- Параметр 1: 2.0 (длина в метрах)
- Параметр 2: 0.1 (ширина в метрах)
- Коэффициент: 1.5 (расход лака на м²)
- Брак: 5%

РЕЗУЛЬТАТ: 32 единицы материала";

            MessageBox.Show (helpText, "Справка по калькулятору",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}