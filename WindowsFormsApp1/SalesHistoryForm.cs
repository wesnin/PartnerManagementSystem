using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class SalesHistoryForm : Form
    {
        private string connectionString = "Data Source=ADCLG1;Initial Catalog=ДЭЗахарченко;Integrated Security=True";
        private int partnerId;
        private string partnerName;

        public SalesHistoryForm (int partnerId, string partnerName)
        {
            InitializeComponent ();
            this.partnerId = partnerId;
            this.partnerName = partnerName;
            InitializeForm ();
            LoadSalesHistory ();
        }

        private void InitializeForm ()
        {
            this.Text = $"История продаж - {partnerName}";
            this.BackColor = Color.White;
            this.Font = new Font ("Segoe UI", 9);

            lblTitle.Text = $"История реализации продукции для: {partnerName}";
            lblTitle.Font = new Font ("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb (103, 186, 128);

            btnExport.BackColor = Color.FromArgb (103, 186, 128);
            btnExport.ForeColor = Color.White;
            btnExport.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
        }

        private void LoadSalesHistory ()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection (connectionString))
                {
                    connection.Open ();
                    // Запрос к вашим таблицам: Заказы + ДеталиЗаказа + Продукты + Сотрудники
                    string query = @"
                        SELECT 
                            p.Name AS Наименование,
                            od.Quantity AS Количество,
                            o.OrderDate AS ДатаПродажи,
                            od.LineTotal AS Сумма,
                            s.FirstName + ' ' + s.LastName AS Менеджер
                        FROM Заказы o
                        INNER JOIN ДеталиЗаказа od ON o.OrderID = od.OrderID
                        INNER JOIN Продукты p ON od.ProductID = p.ProductID
                        INNER JOIN Сотрудники s ON o.EmployeeID = s.EmployeeID
                        WHERE o.PartnerID = @PartnerId
                        ORDER BY o.OrderDate DESC";

                    SqlCommand command = new SqlCommand (query, connection);
                    command.Parameters.AddWithValue ("@PartnerId", partnerId);

                    SqlDataAdapter adapter = new SqlDataAdapter (command);
                    DataTable table = new DataTable ();
                    adapter.Fill (table);

                    dataGridViewSales.DataSource = table;
                    FormatSalesDataGridView ();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка загрузки истории продаж: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatSalesDataGridView ()
        {
            dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSales.ReadOnly = true;
            dataGridViewSales.RowHeadersVisible = false;

            dataGridViewSales.BackgroundColor = Color.White;
            dataGridViewSales.DefaultCellStyle.BackColor = Color.White;
            dataGridViewSales.DefaultCellStyle.Font = new Font ("Segoe UI", 9);
            dataGridViewSales.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb (244, 232, 211);

            dataGridViewSales.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb (103, 186, 128);
            dataGridViewSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewSales.ColumnHeadersDefaultCellStyle.Font = new Font ("Segoe UI", 9, FontStyle.Bold);
            dataGridViewSales.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (dataGridViewSales.Columns["ДатаПродажи"] != null)
            {
                dataGridViewSales.Columns["ДатаПродажи"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dataGridViewSales.Columns["ДатаПродажи"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridViewSales.Columns["Сумма"] != null)
            {
                dataGridViewSales.Columns["Сумма"].DefaultCellStyle.Format = "N2";
                dataGridViewSales.Columns["Сумма"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dataGridViewSales.Columns["Количество"] != null)
            {
                dataGridViewSales.Columns["Количество"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void btnExport_Click (object sender, EventArgs e)
        {
            ExportToExcel ();
        }

        private void ExportToExcel ()
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog ();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
                saveFileDialog.FileName = $"История_продаж_{partnerName}_{DateTime.Now:yyyyMMdd}.csv";

                if (saveFileDialog.ShowDialog () == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    DataTable dataTable = (DataTable)dataGridViewSales.DataSource;

                    if (dataTable == null || dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show ("Нет данных для экспорта", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (StreamWriter writer = new StreamWriter (filePath, false, Encoding.UTF8))
                    {
                        // Заголовки
                        string[] headers = new string[dataTable.Columns.Count];
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            headers[i] = EscapeCsvValue (dataTable.Columns[i].ColumnName);
                        }
                        writer.WriteLine (string.Join (";", headers));

                        // Данные
                        foreach (DataRow row in dataTable.Rows)
                        {
                            string[] fields = new string[dataTable.Columns.Count];
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {
                                fields[i] = EscapeCsvValue (row[i]?.ToString () ?? "");
                            }
                            writer.WriteLine (string.Join (";", fields));
                        }
                    }

                    MessageBox.Show ($"Данные успешно экспортированы в файл:\n{filePath}",
                        "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string EscapeCsvValue (string value)
        {
            if (string.IsNullOrEmpty (value))
                return "";

            if (value.Contains (";") || value.Contains ("\"") || value.Contains ("\n") || value.Contains ("\r"))
            {
                value = value.Replace ("\"", "\"\"");
                value = $"\"{value}\"";
            }
            return value;
        }
    }
}