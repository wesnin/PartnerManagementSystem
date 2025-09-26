using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class LoginForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=ДЭЗахарченко;Integrated Security=True";

        public string UserRole { get; private set; }
        public string UserName { get; private set; }
        public int UserId { get; private set; }

        public LoginForm ()
        {
            InitializeComponent ();
            ApplyStyles ();
        }

        private void ApplyStyles ()
        {
            this.BackColor = Color.White;
            this.Font = new Font ("Segoe UI", 9);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle.ForeColor = Color.FromArgb (103, 186, 128);
            lblTitle.Font = new Font ("Segoe UI", 16, FontStyle.Bold);

            StyleButton (btnLogin);
            StyleButton (btnExit);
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

        private void btnLogin_Click (object sender, EventArgs e)
        {
            if (ValidateForm ())
            {
                AuthenticateUser ();
            }
        }

        private bool ValidateForm ()
        {
            if (string.IsNullOrWhiteSpace (txtUsername.Text))
            {
                MessageBox.Show ("Введите имя пользователя", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus ();
                return false;
            }

            if (string.IsNullOrWhiteSpace (txtPassword.Text))
            {
                MessageBox.Show ("Введите пароль", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus ();
                return false;
            }

            // Проверка длины пароля — должно быть ровно 10 символов
            if (txtPassword.Text.Length != 10)
            {
                MessageBox.Show ("Пароль должен содержать ровно 10 символов.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus ();
                return false;
            }

            return true;
        }

        private void AuthenticateUser ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();

                    // Запрос к вашей таблице Пользователи
                    string query = @"
                        SELECT UserID, Username, Role
                        FROM Пользователи 
                        WHERE Username = @Username 
                        AND Password = @Password ";

                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@Username", txtUsername.Text.Trim ());

                    // Важно: nchar(10) — пароль должен быть ровно 10 символов!
                    string passwordInput = txtPassword.Text.Trim ();
                    if (passwordInput.Length < 10)
                    {
                        passwordInput = passwordInput.PadRight (10, ' '); // Дополняем пробелами до 10
                    }
                    else if (passwordInput.Length > 10)
                    {
                        passwordInput = passwordInput.Substring (0, 10); // Обрезаем до 10
                    }

                    command.Parameters.AddWithValue ("@Password", passwordInput);

                    using (SqlDataReader reader = command.ExecuteReader ())
                    {
                        if (reader.Read ())
                        {
                            UserId = reader.GetInt32 (0);          // UserID
                            UserName = reader.GetString (1);       // Username
                            UserRole = reader.GetString (2);       // Role

                            this.DialogResult = DialogResult.OK;
                            this.Close ();
                        }
                        else
                        {
                            MessageBox.Show ("Неверное имя пользователя или пароль", "Ошибка входа",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Clear ();
                            txtPassword.Focus ();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click (object sender, EventArgs e)
        {
            Application.Exit ();
        }

        private void txtPassword_KeyPress (object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click (sender, e);
            }
        }

        private void txtUsername_KeyPress (object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus ();
            }
        }
    }
}