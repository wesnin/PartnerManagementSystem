using System.Windows.Forms;

namespace PartnerManagementSystem
{
    partial class MaterialsCalculatorForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblProductType;
        private ComboBox cmbProductType;
        private Label lblMaterialType;
        private ComboBox cmbMaterialType;
        private Label lblProductQuantity;
        private NumericUpDown nudProductQuantity;
        private Label lblParam1;
        private NumericUpDown nudParam1;
        private Label lblParam2;
        private NumericUpDown nudParam2;
        private Button btnCalculate;
        private Label lblResult;
        private Label lblCoefficient;
        private NumericUpDown nudCoefficient;
        private Label lblDefectPercentage;
        private NumericUpDown nudDefectPercentage;
        private Button btnShowHelp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialsCalculatorForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblProductType = new System.Windows.Forms.Label();
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.lblMaterialType = new System.Windows.Forms.Label();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.lblProductQuantity = new System.Windows.Forms.Label();
            this.nudProductQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblParam1 = new System.Windows.Forms.Label();
            this.nudParam1 = new System.Windows.Forms.NumericUpDown();
            this.lblParam2 = new System.Windows.Forms.Label();
            this.nudParam2 = new System.Windows.Forms.NumericUpDown();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblCoefficient = new System.Windows.Forms.Label();
            this.nudCoefficient = new System.Windows.Forms.NumericUpDown();
            this.lblDefectPercentage = new System.Windows.Forms.Label();
            this.nudDefectPercentage = new System.Windows.Forms.NumericUpDown();
            this.btnShowHelp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudProductQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoefficient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefectPercentage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(231, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор материалов для производства";
            // 
            // lblProductType
            // 
            this.lblProductType.AutoSize = true;
            this.lblProductType.Location = new System.Drawing.Point(40, 60);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.Size = new System.Drawing.Size(85, 13);
            this.lblProductType.TabIndex = 1;
            this.lblProductType.Text = "Тип продукции:";
            // 
            // cmbProductType
            // 
            this.cmbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductType.FormattingEnabled = true;
            this.cmbProductType.Location = new System.Drawing.Point(180, 57);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(300, 21);
            this.cmbProductType.TabIndex = 1;
            // 
            // lblMaterialType
            // 
            this.lblMaterialType.AutoSize = true;
            this.lblMaterialType.Location = new System.Drawing.Point(40, 100);
            this.lblMaterialType.Name = "lblMaterialType";
            this.lblMaterialType.Size = new System.Drawing.Size(87, 13);
            this.lblMaterialType.TabIndex = 3;
            this.lblMaterialType.Text = "Тип материала:";
            // 
            // cmbMaterialType
            // 
            this.cmbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterialType.FormattingEnabled = true;
            this.cmbMaterialType.Location = new System.Drawing.Point(180, 97);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(300, 21);
            this.cmbMaterialType.TabIndex = 2;
            // 
            // lblProductQuantity
            // 
            this.lblProductQuantity.AutoSize = true;
            this.lblProductQuantity.Location = new System.Drawing.Point(40, 140);
            this.lblProductQuantity.Name = "lblProductQuantity";
            this.lblProductQuantity.Size = new System.Drawing.Size(125, 13);
            this.lblProductQuantity.TabIndex = 5;
            this.lblProductQuantity.Text = "Количество продукции:";
            // 
            // nudProductQuantity
            // 
            this.nudProductQuantity.Location = new System.Drawing.Point(180, 138);
            this.nudProductQuantity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudProductQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudProductQuantity.Name = "nudProductQuantity";
            this.nudProductQuantity.Size = new System.Drawing.Size(120, 20);
            this.nudProductQuantity.TabIndex = 3;
            this.nudProductQuantity.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblParam1
            // 
            this.lblParam1.AutoSize = true;
            this.lblParam1.Location = new System.Drawing.Point(40, 180);
            this.lblParam1.Name = "lblParam1";
            this.lblParam1.Size = new System.Drawing.Size(126, 13);
            this.lblParam1.TabIndex = 7;
            this.lblParam1.Text = "Параметр продукции 1:";
            // 
            // nudParam1
            // 
            this.nudParam1.DecimalPlaces = 2;
            this.nudParam1.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParam1.Location = new System.Drawing.Point(180, 178);
            this.nudParam1.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudParam1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParam1.Name = "nudParam1";
            this.nudParam1.Size = new System.Drawing.Size(120, 20);
            this.nudParam1.TabIndex = 4;
            this.nudParam1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblParam2
            // 
            this.lblParam2.AutoSize = true;
            this.lblParam2.Location = new System.Drawing.Point(40, 220);
            this.lblParam2.Name = "lblParam2";
            this.lblParam2.Size = new System.Drawing.Size(126, 13);
            this.lblParam2.TabIndex = 9;
            this.lblParam2.Text = "Параметр продукции 2:";
            // 
            // nudParam2
            // 
            this.nudParam2.DecimalPlaces = 2;
            this.nudParam2.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParam2.Location = new System.Drawing.Point(180, 218);
            this.nudParam2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudParam2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudParam2.Name = "nudParam2";
            this.nudParam2.Size = new System.Drawing.Size(120, 20);
            this.nudParam2.TabIndex = 5;
            this.nudParam2.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(180, 340);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(200, 35);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(40, 390);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(500, 60);
            this.lblResult.TabIndex = 16;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCoefficient
            // 
            this.lblCoefficient.AutoSize = true;
            this.lblCoefficient.Location = new System.Drawing.Point(40, 260);
            this.lblCoefficient.Name = "lblCoefficient";
            this.lblCoefficient.Size = new System.Drawing.Size(80, 13);
            this.lblCoefficient.TabIndex = 11;
            this.lblCoefficient.Text = "Коэффициент:";
            // 
            // nudCoefficient
            // 
            this.nudCoefficient.DecimalPlaces = 2;
            this.nudCoefficient.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudCoefficient.Location = new System.Drawing.Point(180, 258);
            this.nudCoefficient.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudCoefficient.Name = "nudCoefficient";
            this.nudCoefficient.Size = new System.Drawing.Size(120, 20);
            this.nudCoefficient.TabIndex = 6;
            this.nudCoefficient.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDefectPercentage
            // 
            this.lblDefectPercentage.AutoSize = true;
            this.lblDefectPercentage.Location = new System.Drawing.Point(40, 300);
            this.lblDefectPercentage.Name = "lblDefectPercentage";
            this.lblDefectPercentage.Size = new System.Drawing.Size(86, 13);
            this.lblDefectPercentage.TabIndex = 13;
            this.lblDefectPercentage.Text = "Процент брака:";
            // 
            // nudDefectPercentage
            // 
            this.nudDefectPercentage.DecimalPlaces = 1;
            this.nudDefectPercentage.Location = new System.Drawing.Point(180, 298);
            this.nudDefectPercentage.Name = "nudDefectPercentage";
            this.nudDefectPercentage.Size = new System.Drawing.Size(120, 20);
            this.nudDefectPercentage.TabIndex = 7;
            this.nudDefectPercentage.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnShowHelp
            // 
            this.btnShowHelp.Location = new System.Drawing.Point(400, 340);
            this.btnShowHelp.Name = "btnShowHelp";
            this.btnShowHelp.Size = new System.Drawing.Size(80, 35);
            this.btnShowHelp.TabIndex = 9;
            this.btnShowHelp.Text = "Справка";
            this.btnShowHelp.UseVisualStyleBackColor = true;
            this.btnShowHelp.Click += new System.EventHandler(this.btnShowHelp_Click);
            // 
            // MaterialsCalculatorForm
            // 
            this.ClientSize = new System.Drawing.Size(584, 471);
            this.Controls.Add(this.btnShowHelp);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.nudDefectPercentage);
            this.Controls.Add(this.lblDefectPercentage);
            this.Controls.Add(this.nudCoefficient);
            this.Controls.Add(this.lblCoefficient);
            this.Controls.Add(this.nudParam2);
            this.Controls.Add(this.lblParam2);
            this.Controls.Add(this.nudParam1);
            this.Controls.Add(this.lblParam1);
            this.Controls.Add(this.nudProductQuantity);
            this.Controls.Add(this.lblProductQuantity);
            this.Controls.Add(this.cmbMaterialType);
            this.Controls.Add(this.lblMaterialType);
            this.Controls.Add(this.cmbProductType);
            this.Controls.Add(this.lblProductType);
            this.Controls.Add(this.lblTitle);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(600, 510);
            this.MinimumSize = new System.Drawing.Size(600, 510);
            this.Name = "MaterialsCalculatorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Калькулятор материалов";
            ((System.ComponentModel.ISupportInitialize)(this.nudProductQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudParam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoefficient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefectPercentage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}