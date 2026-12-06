namespace Punk_Stocks.Forms
{
    partial class StockForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.symbolLabel = new System.Windows.Forms.Label();
            this.symbolTextBox = new System.Windows.Forms.TextBox();
            this.companyLabel = new System.Windows.Forms.Label();
            this.companyTextBox = new System.Windows.Forms.TextBox();
            this.sectorLabel = new System.Windows.Forms.Label();
            this.sectorComboBox = new System.Windows.Forms.ComboBox();
            this.priceLabel = new System.Windows.Forms.Label();
            this.priceNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.volatilityLabel = new System.Windows.Forms.Label();
            this.volatilityNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.dividendLabel = new System.Windows.Forms.Label();
            this.dividendNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.volatilityNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dividendNumericUpDown)).BeginInit();
            this.SuspendLayout();
            //
            // symbolLabel
            //
            this.symbolLabel.AutoSize = true;
            this.symbolLabel.Location = new System.Drawing.Point(12, 18);
            this.symbolLabel.Name = "symbolLabel";
            this.symbolLabel.Size = new System.Drawing.Size(41, 13);
            this.symbolLabel.TabIndex = 0;
            this.symbolLabel.Text = "Symbol";
            //
            // symbolTextBox
            //
            this.symbolTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.symbolTextBox.Location = new System.Drawing.Point(150, 15);
            this.symbolTextBox.MaxLength = 10;
            this.symbolTextBox.Name = "symbolTextBox";
            this.symbolTextBox.Size = new System.Drawing.Size(100, 20);
            this.symbolTextBox.TabIndex = 1;
            //
            // companyLabel
            //
            this.companyLabel.AutoSize = true;
            this.companyLabel.Location = new System.Drawing.Point(12, 48);
            this.companyLabel.Name = "companyLabel";
            this.companyLabel.Size = new System.Drawing.Size(51, 13);
            this.companyLabel.TabIndex = 2;
            this.companyLabel.Text = "Company";
            //
            // companyTextBox
            //
            this.companyTextBox.Location = new System.Drawing.Point(150, 45);
            this.companyTextBox.MaxLength = 100;
            this.companyTextBox.Name = "companyTextBox";
            this.companyTextBox.Size = new System.Drawing.Size(258, 20);
            this.companyTextBox.TabIndex = 3;
            //
            // sectorLabel
            //
            this.sectorLabel.AutoSize = true;
            this.sectorLabel.Location = new System.Drawing.Point(12, 78);
            this.sectorLabel.Name = "sectorLabel";
            this.sectorLabel.Size = new System.Drawing.Size(38, 13);
            this.sectorLabel.TabIndex = 4;
            this.sectorLabel.Text = "Sector";
            //
            // sectorComboBox
            //
            this.sectorComboBox.FormattingEnabled = true;
            this.sectorComboBox.Location = new System.Drawing.Point(150, 75);
            this.sectorComboBox.MaxLength = 50;
            this.sectorComboBox.Name = "sectorComboBox";
            this.sectorComboBox.Size = new System.Drawing.Size(180, 21);
            this.sectorComboBox.TabIndex = 5;
            //
            // priceLabel
            //
            this.priceLabel.AutoSize = true;
            this.priceLabel.Location = new System.Drawing.Point(12, 108);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(31, 13);
            this.priceLabel.TabIndex = 6;
            this.priceLabel.Text = "Price";
            //
            // priceNumericUpDown
            //
            this.priceNumericUpDown.DecimalPlaces = 2;
            this.priceNumericUpDown.Location = new System.Drawing.Point(150, 106);
            this.priceNumericUpDown.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.priceNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.priceNumericUpDown.Name = "priceNumericUpDown";
            this.priceNumericUpDown.Size = new System.Drawing.Size(120, 20);
            this.priceNumericUpDown.TabIndex = 7;
            this.priceNumericUpDown.ThousandsSeparator = true;
            this.priceNumericUpDown.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            //
            // volatilityLabel
            //
            this.volatilityLabel.AutoSize = true;
            this.volatilityLabel.Location = new System.Drawing.Point(12, 138);
            this.volatilityLabel.Name = "volatilityLabel";
            this.volatilityLabel.Size = new System.Drawing.Size(87, 13);
            this.volatilityLabel.TabIndex = 8;
            this.volatilityLabel.Text = "Volatility (% / day)";
            //
            // volatilityNumericUpDown
            //
            this.volatilityNumericUpDown.DecimalPlaces = 2;
            this.volatilityNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.volatilityNumericUpDown.Location = new System.Drawing.Point(150, 136);
            this.volatilityNumericUpDown.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.volatilityNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.volatilityNumericUpDown.Name = "volatilityNumericUpDown";
            this.volatilityNumericUpDown.Size = new System.Drawing.Size(120, 20);
            this.volatilityNumericUpDown.TabIndex = 9;
            this.volatilityNumericUpDown.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            //
            // dividendLabel
            //
            this.dividendLabel.AutoSize = true;
            this.dividendLabel.Location = new System.Drawing.Point(12, 168);
            this.dividendLabel.Name = "dividendLabel";
            this.dividendLabel.Size = new System.Drawing.Size(98, 13);
            this.dividendLabel.TabIndex = 10;
            this.dividendLabel.Text = "Dividend yield (% / year)";
            //
            // dividendNumericUpDown
            //
            this.dividendNumericUpDown.DecimalPlaces = 2;
            this.dividendNumericUpDown.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.dividendNumericUpDown.Location = new System.Drawing.Point(150, 166);
            this.dividendNumericUpDown.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.dividendNumericUpDown.Name = "dividendNumericUpDown";
            this.dividendNumericUpDown.Size = new System.Drawing.Size(120, 20);
            this.dividendNumericUpDown.TabIndex = 11;
            //
            // descriptionLabel
            //
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(12, 198);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.descriptionLabel.TabIndex = 12;
            this.descriptionLabel.Text = "Description";
            //
            // descriptionTextBox
            //
            this.descriptionTextBox.Location = new System.Drawing.Point(150, 196);
            this.descriptionTextBox.MaxLength = 300;
            this.descriptionTextBox.Multiline = true;
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.descriptionTextBox.Size = new System.Drawing.Size(258, 80);
            this.descriptionTextBox.TabIndex = 13;
            //
            // okButton
            //
            this.okButton.Location = new System.Drawing.Point(222, 292);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(90, 30);
            this.okButton.TabIndex = 14;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            //
            // cancelButton
            //
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(318, 292);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(90, 30);
            this.cancelButton.TabIndex = 15;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            //
            // StockForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(420, 334);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.dividendNumericUpDown);
            this.Controls.Add(this.dividendLabel);
            this.Controls.Add(this.volatilityNumericUpDown);
            this.Controls.Add(this.volatilityLabel);
            this.Controls.Add(this.priceNumericUpDown);
            this.Controls.Add(this.priceLabel);
            this.Controls.Add(this.sectorComboBox);
            this.Controls.Add(this.sectorLabel);
            this.Controls.Add(this.companyTextBox);
            this.Controls.Add(this.companyLabel);
            this.Controls.Add(this.symbolTextBox);
            this.Controls.Add(this.symbolLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StockForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add stock";
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.volatilityNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dividendNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label symbolLabel;
        private System.Windows.Forms.TextBox symbolTextBox;
        private System.Windows.Forms.Label companyLabel;
        private System.Windows.Forms.TextBox companyTextBox;
        private System.Windows.Forms.Label sectorLabel;
        private System.Windows.Forms.ComboBox sectorComboBox;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.NumericUpDown priceNumericUpDown;
        private System.Windows.Forms.Label volatilityLabel;
        private System.Windows.Forms.NumericUpDown volatilityNumericUpDown;
        private System.Windows.Forms.Label dividendLabel;
        private System.Windows.Forms.NumericUpDown dividendNumericUpDown;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
