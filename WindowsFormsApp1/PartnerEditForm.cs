using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class PartnerEditForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=ДЭЗахарченко;Integrated Security=True";
        private int partnerId;
        private bool isEditMode;

        public PartnerEditForm ()
        {
            InitializeComponent ();
            isEditMode = false;
            InitializeForm ();
        }

        public PartnerEditForm (int partnerId) : this ()
        {
            this.partnerId = partnerId;
            isEditMode = true;
            this.Text = "Редактирование партнера";
            LoadPartnerData ();
        }

        private void InitializeForm ()
        {
            this.BackColor = Color.White;
            this.Font = new Font ("Segoe UI", 9);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            lblTitle.ForeColor = Color.FromArgb (103, 186, 128);
            lblTitle.Font = new Font ("Segoe UI", 12, FontStyle.Bold);

            StyleButton (btnSave);
            StyleButton (btnCancel);

            nudDiscountRate.Minimum = 0;
            nudDiscountRate.Maximum = 100;
            nudDiscountRate.DecimalPlaces = 2;
            nudDiscountRate.Increment = 1;
        }

        private void StyleButton (Button button)
        {
            button.BackColor = Color.FromArgb (103, 186, 128);
            button.ForeColor = Color.White;
            button.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb (85, 160, 105);
        }

        private void LoadPartnerData ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = @"
                        SELECT Name, Address, Phone, Email, DiscountRate
                        FROM Партнеры 
                        WHERE PartnerID = @PartnerId";

                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@PartnerId", partnerId);

                    using (SqlDataReader reader = command.ExecuteReader ())
                    {
                        if (reader.Read ())
                        {
                            txtCompanyName.Text = reader["Name"].ToString ();
                            txtAddress.Text = reader["Address"]?.ToString () ?? "";
                            txtPhone.Text = reader["Phone"]?.ToString () ?? "";
                            txtEmail.Text = reader["Email"]?.ToString () ?? "";
                            nudDiscountRate.Value = reader["DiscountRate"] != DBNull.Value
                                ? Convert.ToDecimal (reader["DiscountRate"])
                                : 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close ();
            }
        }

        private bool ValidateForm ()
        {
            if (string.IsNullOrWhiteSpace (txtCompanyName.Text))
            {
                MessageBox.Show ("Введите наименование компании", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus ();
                return false;
            }

            if (string.IsNullOrWhiteSpace (txtPhone.Text))
            {
                MessageBox.Show ("Введите телефон компании", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus ();
                return false;
            }

            if (!string.IsNullOrWhiteSpace (txtEmail.Text) && !IsValidEmail (txtEmail.Text))
            {
                MessageBox.Show ("Введите корректный email", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus ();
                return false;
            }

            return true;
        }

        private bool IsValidEmail (string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress (email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnSave_Click (object sender, EventArgs e)
        {
            if (!ValidateForm ()) return;

            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    string query = isEditMode
                        ? @"UPDATE Партнеры SET Name = @Name, Address = @Address, Phone = @Phone, 
                             Email = @Email, DiscountRate = @DiscountRate WHERE PartnerID = @PartnerId"
                        : @"INSERT INTO Партнеры (Name, Address, Phone, Email, DiscountRate) 
                             VALUES (@Name, @Address, @Phone, @Email, @DiscountRate)";

                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@Name", txtCompanyName.Text.Trim ());
                    command.Parameters.AddWithValue ("@Address", string.IsNullOrWhiteSpace (txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim ());
                    command.Parameters.AddWithValue ("@Phone", txtPhone.Text.Trim ());
                    command.Parameters.AddWithValue ("@Email", string.IsNullOrWhiteSpace (txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text.Trim ());
                    command.Parameters.AddWithValue ("@DiscountRate", nudDiscountRate.Value);

                    if (isEditMode)
                        command.Parameters.AddWithValue ("@PartnerId", partnerId);

                    command.ExecuteNonQuery ();
                    this.DialogResult = DialogResult.OK;
                    this.Close ();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click (object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close ();
        }

        private void txtPhone_KeyPress (object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl (e.KeyChar) && !char.IsDigit (e.KeyChar) &&
                e.KeyChar != '+' && e.KeyChar != '-' && e.KeyChar != '(' && e.KeyChar != ')' && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}