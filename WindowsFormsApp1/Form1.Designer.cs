using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.Properties;

namespace PartnerManagementSystem
{
    partial class MainForm
    {
        private IContainer components = null;
        private DataGridView dataGridViewPartners;
        private Button btnShowSalesHistory;
        private Button btnCalculateMaterials;
        private Button btnAddPartner;
        private Button btnEditPartner;
        private Button btnDeletePartner;
        private Button btnLogout;
        private Label lblTitle;
        private Label lblUserInfo;
        private PictureBox logoPictureBox;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel footerPanel;

        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        private void InitializeComponent ()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridViewPartners = new System.Windows.Forms.DataGridView();
            this.btnShowSalesHistory = new System.Windows.Forms.Button();
            this.btnCalculateMaterials = new System.Windows.Forms.Button();
            this.btnAddPartner = new System.Windows.Forms.Button();
            this.btnEditPartner = new System.Windows.Forms.Button();
            this.btnDeletePartner = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.footerPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.lblTitle.Location = new System.Drawing.Point(60, 12);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(279, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Управление партнерами";
            // 
            // dataGridViewPartners
            // 
            this.dataGridViewPartners.AllowUserToAddRows = false;
            this.dataGridViewPartners.AllowUserToDeleteRows = false;
            this.dataGridViewPartners.AllowUserToResizeColumns = false;
            this.dataGridViewPartners.AllowUserToResizeRows = false;
            this.dataGridViewPartners.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPartners.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewPartners.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridViewPartners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPartners.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPartners.GridColor = System.Drawing.Color.LightGray;
            this.dataGridViewPartners.Location = new System.Drawing.Point(8, 8);
            this.dataGridViewPartners.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewPartners.Name = "dataGridViewPartners";
            this.dataGridViewPartners.RowHeadersWidth = 51;
            this.dataGridViewPartners.RowTemplate.Height = 24;
            this.dataGridViewPartners.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPartners.Size = new System.Drawing.Size(572, 284);
            this.dataGridViewPartners.TabIndex = 1;
            this.dataGridViewPartners.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPartners_CellDoubleClick);
            // 
            // btnShowSalesHistory
            // 
            this.btnShowSalesHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnShowSalesHistory.FlatAppearance.BorderSize = 0;
            this.btnShowSalesHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSalesHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowSalesHistory.ForeColor = System.Drawing.Color.White;
            this.btnShowSalesHistory.Location = new System.Drawing.Point(225, 8);
            this.btnShowSalesHistory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnShowSalesHistory.Name = "btnShowSalesHistory";
            this.btnShowSalesHistory.Size = new System.Drawing.Size(105, 28);
            this.btnShowSalesHistory.TabIndex = 2;
            this.btnShowSalesHistory.Text = "История продаж";
            this.btnShowSalesHistory.UseVisualStyleBackColor = false;
            this.btnShowSalesHistory.Click += new System.EventHandler(this.btnShowSalesHistory_Click);
            // 
            // btnCalculateMaterials
            // 
            this.btnCalculateMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnCalculateMaterials.FlatAppearance.BorderSize = 0;
            this.btnCalculateMaterials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateMaterials.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculateMaterials.ForeColor = System.Drawing.Color.White;
            this.btnCalculateMaterials.Location = new System.Drawing.Point(338, 8);
            this.btnCalculateMaterials.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCalculateMaterials.Name = "btnCalculateMaterials";
            this.btnCalculateMaterials.Size = new System.Drawing.Size(105, 28);
            this.btnCalculateMaterials.TabIndex = 3;
            this.btnCalculateMaterials.Text = "Калькулятор";
            this.btnCalculateMaterials.UseVisualStyleBackColor = false;
            this.btnCalculateMaterials.Click += new System.EventHandler(this.btnCalculateMaterials_Click);
            // 
            // btnAddPartner
            // 
            this.btnAddPartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnAddPartner.FlatAppearance.BorderSize = 0;
            this.btnAddPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPartner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddPartner.ForeColor = System.Drawing.Color.White;
            this.btnAddPartner.Location = new System.Drawing.Point(8, 8);
            this.btnAddPartner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddPartner.Name = "btnAddPartner";
            this.btnAddPartner.Size = new System.Drawing.Size(68, 28);
            this.btnAddPartner.TabIndex = 4;
            this.btnAddPartner.Text = "Добавить";
            this.btnAddPartner.UseVisualStyleBackColor = false;
            this.btnAddPartner.Click += new System.EventHandler(this.btnAddPartner_Click);
            // 
            // btnEditPartner
            // 
            this.btnEditPartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnEditPartner.FlatAppearance.BorderSize = 0;
            this.btnEditPartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditPartner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditPartner.ForeColor = System.Drawing.Color.White;
            this.btnEditPartner.Location = new System.Drawing.Point(82, 8);
            this.btnEditPartner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditPartner.Name = "btnEditPartner";
            this.btnEditPartner.Size = new System.Drawing.Size(68, 28);
            this.btnEditPartner.TabIndex = 5;
            this.btnEditPartner.Text = "Изменить";
            this.btnEditPartner.UseVisualStyleBackColor = false;
            this.btnEditPartner.Click += new System.EventHandler(this.btnEditPartner_Click);
            // 
            // btnDeletePartner
            // 
            this.btnDeletePartner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnDeletePartner.FlatAppearance.BorderSize = 0;
            this.btnDeletePartner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePartner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeletePartner.ForeColor = System.Drawing.Color.White;
            this.btnDeletePartner.Location = new System.Drawing.Point(158, 8);
            this.btnDeletePartner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeletePartner.Name = "btnDeletePartner";
            this.btnDeletePartner.Size = new System.Drawing.Size(60, 28);
            this.btnDeletePartner.TabIndex = 6;
            this.btnDeletePartner.Text = "Удалить";
            this.btnDeletePartner.UseVisualStyleBackColor = false;
            this.btnDeletePartner.Click += new System.EventHandler(this.btnDeletePartner_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(488, 8);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(68, 28);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.lblUserInfo.Location = new System.Drawing.Point(338, 16);
            this.lblUserInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(101, 15);
            this.lblUserInfo.TabIndex = 8;
            this.lblUserInfo.Text = "Пользователь: ...";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = global::WindowsFormsApp1.Properties.Resources.logo;
            this.logoPictureBox.Location = new System.Drawing.Point(11, 8);
            this.logoPictureBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(38, 24);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 9;
            this.logoPictureBox.TabStop = false;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblUserInfo);
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(588, 41);
            this.headerPanel.TabIndex = 10;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.White;
            this.contentPanel.Controls.Add(this.dataGridViewPartners);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 41);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.contentPanel.Size = new System.Drawing.Size(588, 300);
            this.contentPanel.TabIndex = 11;
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.footerPanel.Controls.Add(this.btnLogout);
            this.footerPanel.Controls.Add(this.btnAddPartner);
            this.footerPanel.Controls.Add(this.btnDeletePartner);
            this.footerPanel.Controls.Add(this.btnEditPartner);
            this.footerPanel.Controls.Add(this.btnCalculateMaterials);
            this.footerPanel.Controls.Add(this.btnShowSalesHistory);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 341);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(588, 50);
            this.footerPanel.TabIndex = 12;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 391);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.headerPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(604, 430);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система управления партнерами";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPartners)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}