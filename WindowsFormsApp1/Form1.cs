using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class MainForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=ДЭЗахарченко;Integrated Security=True";
        private string userRole;
        private int userId;
        private string userName;

        public MainForm (string role, int userId, string userName)
        {
            this.userRole = role;
            this.userId = userId;
            this.userName = userName;
            InitializeComponent ();
        }

        private void MainForm_Load (object sender, EventArgs e)
        {
            ApplyRoleRestrictions ();
            LoadPartners ();
            ApplyStyles ();
            LoadLogo ();
        }

        private void LoadLogo ()
        {
            try
            {
                string logoPath = System.IO.Path.Combine (Application.StartupPath, "logo.png");
                if (System.IO.File.Exists (logoPath))
                {
                    logoPictureBox.Image = Image.FromFile (logoPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine ($"Ошибка загрузки логотипа: {ex.Message}");
            }
        }

        private void ApplyRoleRestrictions ()
        {
            this.Text = $"Система управления партнерами - {userName} ({userRole})";
            lblUserInfo.Text = $"{userName} ({userRole})";

            switch (userRole)
            {
                case "Партнер":
                    btnAddPartner.Visible = false;
                    btnEditPartner.Visible = false;
                    btnDeletePartner.Visible = false;
                    btnCalculateMaterials.Visible = false;
                    lblTitle.Text = "Мои партнеры";
                    break;

                case "Кладовщик":
                    btnAddPartner.Visible = false;
                    btnEditPartner.Visible = false;
                    btnDeletePartner.Visible = false;
                    btnCalculateMaterials.Visible = true;
                    break;

                case "Администратор":
                    // все кнопки видны
                    break;

                default:
                    // Запретить всё, если роль неизвестна
                    btnAddPartner.Visible = false;
                    btnEditPartner.Visible = false;
                    btnDeletePartner.Visible = false;
                    btnCalculateMaterials.Visible = false;
                    btnShowSalesHistory.Visible = false;
                    break;
            }
        }

        private void ApplyStyles ()
        {
            this.BackColor = Color.White;
            this.Font = new Font ("Segoe UI", 9);

            if (headerPanel != null) headerPanel.BackColor = Color.White;
            if (contentPanel != null) contentPanel.BackColor = Color.White;
            if (footerPanel != null) footerPanel.BackColor = Color.White;

            lblTitle.ForeColor = Color.FromArgb (103, 186, 128);
            lblTitle.Font = new Font ("Segoe UI", 14, FontStyle.Bold);

            lblUserInfo.ForeColor = Color.FromArgb (103, 186, 128);
            lblUserInfo.Font = new Font ("Segoe UI", 9, FontStyle.Italic);

            dataGridViewPartners.BackgroundColor = Color.White;
            dataGridViewPartners.GridColor = Color.LightGray;
            dataGridViewPartners.DefaultCellStyle.BackColor = Color.White;
            dataGridViewPartners.DefaultCellStyle.Font = new Font ("Segoe UI", 9);
            dataGridViewPartners.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb (244, 232, 211);

            // Стилизация кнопок (если они существуют)
            StyleButtonIfExists (btnShowSalesHistory);
            StyleButtonIfExists (btnCalculateMaterials);
            StyleButtonIfExists (btnAddPartner);
            StyleButtonIfExists (btnEditPartner);
            StyleButtonIfExists (btnDeletePartner);
            StyleButtonIfExists (btnLogout);
        }

        private void StyleButtonIfExists (Button button)
        {
            if (button != null)
            {
                button.BackColor = Color.FromArgb (103, 186, 128);
                button.ForeColor = Color.White;
                button.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb (85, 160, 105);
            }
        }

        private void LoadPartners ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = @"
                        SELECT 
                            PartnerID,
                            Name AS 'Название компании',
                            Address AS 'Адрес',
                            Phone AS 'Телефон',
                            Email AS 'Email',
                            DiscountRate AS 'Скидка (%)'
                        FROM Партнеры 
                        ORDER BY Name";

                    SqlDataAdapter adapter = new SqlDataAdapter (query, connection);
                    DataTable table = new DataTable ();
                    adapter.Fill (table);

                    dataGridViewPartners.DataSource = table;
                    FormatDataGridView ();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView ()
        {
            dataGridViewPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPartners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPartners.ReadOnly = true;
            dataGridViewPartners.RowHeadersVisible = false;

            dataGridViewPartners.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb (103, 186, 128);
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
            dataGridViewPartners.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Скрываем ID
            if (dataGridViewPartners.Columns["PartnerID"] != null)
                dataGridViewPartners.Columns["PartnerID"].Visible = false;
        }

        private void btnShowSalesHistory_Click (object sender, EventArgs e)
        {
            if (!IsValidRowSelected ())
            {
                MessageBox.Show ("Выберите партнера для просмотра истории продаж", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int partnerId = GetSelectedPartnerId ();
            string partnerName = dataGridViewPartners.SelectedRows[0].Cells["Название компании"].Value?.ToString () ?? "Неизвестно";

            SalesHistoryForm historyForm = new SalesHistoryForm (partnerId, partnerName);
            historyForm.ShowDialog ();
        }

        private void btnCalculateMaterials_Click (object sender, EventArgs e)
        {
            if (userRole == "Партнер")
            {
                MessageBox.Show ("У вас нет прав доступа к калькулятору материалов", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MaterialsCalculatorForm calculatorForm = new MaterialsCalculatorForm ();
            calculatorForm.ShowDialog ();
        }

        private void btnAddPartner_Click (object sender, EventArgs e)
        {
            if (userRole != "Администратор" && userRole != "Менеджер")
            {
                MessageBox.Show ("У вас нет прав для добавления партнеров", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PartnerEditForm editForm = new PartnerEditForm ();
            if (editForm.ShowDialog () == DialogResult.OK)
            {
                LoadPartners ();
            }
        }

        private void btnEditPartner_Click (object sender, EventArgs e)
        {
            if (!IsValidRowSelected ())
            {
                MessageBox.Show ("Выберите партнера для редактирования", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userRole != "Администратор" && userRole != "Менеджер")
            {
                MessageBox.Show ("У вас нет прав для редактирования партнеров", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = GetSelectedPartnerId ();
            PartnerEditForm editForm = new PartnerEditForm (partnerId);
            if (editForm.ShowDialog () == DialogResult.OK)
            {
                LoadPartners ();
            }
        }

        private void btnDeletePartner_Click (object sender, EventArgs e)
        {
            if (!IsValidRowSelected ())
            {
                MessageBox.Show ("Выберите партнера для удаления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userRole != "Администратор")
            {
                MessageBox.Show ("Только администратор может удалять партнеров", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int partnerId = GetSelectedPartnerId ();
            string partnerName = dataGridViewPartners.SelectedRows[0].Cells["Название компании"].Value?.ToString () ?? "Неизвестно";

            DialogResult result = MessageBox.Show (
                $"Вы уверены, что хотите удалить партнера '{partnerName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DeletePartner (partnerId);
            }
        }

        private void btnLogout_Click (object sender, EventArgs e)
        {
            if (MessageBox.Show ("Вы уверены, что хотите выйти из системы?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart ();
            }
        }

        private bool IsValidRowSelected ()
        {
            return dataGridViewPartners.SelectedRows.Count > 0 &&
                   !dataGridViewPartners.SelectedRows[0].IsNewRow &&
                   dataGridViewPartners.SelectedRows[0].Cells["PartnerID"].Value != null;
        }

        private int GetSelectedPartnerId ()
        {
            return Convert.ToInt32 (dataGridViewPartners.SelectedRows[0].Cells["PartnerID"].Value);
        }

        private void DeletePartner (int partnerId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = "DELETE FROM Партнеры WHERE PartnerID = @PartnerId";
                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@PartnerId", partnerId);
                    command.ExecuteNonQuery ();

                    LoadPartners ();
                    MessageBox.Show ("Партнер успешно удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show ("Невозможно удалить партнера: существуют связанные заказы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка удаления партнера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewPartners_CellDoubleClick (object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridViewPartners.Rows[e.RowIndex].IsNewRow)
            {
                btnEditPartner_Click (sender, e);
            }
        }

        private void MainForm_FormClosing (object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show ("Вы уверены, что хотите выйти из системы?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}