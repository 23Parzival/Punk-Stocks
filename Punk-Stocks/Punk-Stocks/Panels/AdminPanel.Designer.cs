namespace Punk_Stocks.Panels
{
    partial class AdminPanel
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.titleLabel = new System.Windows.Forms.Label();
            this.bodyPanel = new System.Windows.Forms.Panel();
            this.marketGroupBox = new System.Windows.Forms.GroupBox();
            this.stocksGrid = new System.Windows.Forms.DataGridView();
            this.stockSymbolColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockCompanyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockSectorColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockPriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockVolatilityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockDividendColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockActionsPanel = new System.Windows.Forms.Panel();
            this.addStockButton = new System.Windows.Forms.Button();
            this.editStockButton = new System.Windows.Forms.Button();
            this.marketControlsPanel = new System.Windows.Forms.Panel();
            this.speedComboBox = new System.Windows.Forms.ComboBox();
            this.speedLabel = new System.Windows.Forms.Label();
            this.marketEventButton = new System.Windows.Forms.Button();
            this.usersGroupBox = new System.Windows.Forms.GroupBox();
            this.usersGrid = new System.Windows.Forms.DataGridView();
            this.idColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usernameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cashColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adminColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.createdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userActionsPanel = new System.Windows.Forms.Panel();
            this.resetCashButton = new System.Windows.Forms.Button();
            this.deleteUserButton = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.bodyPanel.SuspendLayout();
            this.marketGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stocksGrid)).BeginInit();
            this.stockActionsPanel.SuspendLayout();
            this.marketControlsPanel.SuspendLayout();
            this.usersGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).BeginInit();
            this.userActionsPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.titleLabel.Size = new System.Drawing.Size(900, 60);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Admin";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // bodyPanel
            //
            this.bodyPanel.Controls.Add(this.marketGroupBox);
            this.bodyPanel.Controls.Add(this.usersGroupBox);
            this.bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyPanel.Location = new System.Drawing.Point(0, 60);
            this.bodyPanel.Name = "bodyPanel";
            this.bodyPanel.Padding = new System.Windows.Forms.Padding(15, 0, 15, 15);
            this.bodyPanel.Size = new System.Drawing.Size(900, 594);
            this.bodyPanel.TabIndex = 1;
            //
            // marketGroupBox
            //
            this.marketGroupBox.Controls.Add(this.stocksGrid);
            this.marketGroupBox.Controls.Add(this.stockActionsPanel);
            this.marketGroupBox.Controls.Add(this.marketControlsPanel);
            this.marketGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.marketGroupBox.Location = new System.Drawing.Point(15, 260);
            this.marketGroupBox.Name = "marketGroupBox";
            this.marketGroupBox.Padding = new System.Windows.Forms.Padding(10);
            this.marketGroupBox.Size = new System.Drawing.Size(870, 319);
            this.marketGroupBox.TabIndex = 1;
            this.marketGroupBox.TabStop = false;
            this.marketGroupBox.Text = "Market";
            //
            // stocksGrid
            //
            this.stocksGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stocksGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.stockSymbolColumn,
            this.stockCompanyColumn,
            this.stockSectorColumn,
            this.stockPriceColumn,
            this.stockVolatilityColumn,
            this.stockDividendColumn});
            this.stocksGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stocksGrid.Location = new System.Drawing.Point(10, 63);
            this.stocksGrid.Name = "stocksGrid";
            this.stocksGrid.Size = new System.Drawing.Size(850, 201);
            this.stocksGrid.TabIndex = 1;
            this.stocksGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.stocksGrid_CellDoubleClick);
            this.stocksGrid.SelectionChanged += new System.EventHandler(this.stocksGrid_SelectionChanged);
            //
            // stockSymbolColumn
            //
            this.stockSymbolColumn.DataPropertyName = "Symbol";
            this.stockSymbolColumn.FillWeight = 60F;
            this.stockSymbolColumn.HeaderText = "Symbol";
            this.stockSymbolColumn.Name = "stockSymbolColumn";
            //
            // stockCompanyColumn
            //
            this.stockCompanyColumn.DataPropertyName = "CompanyName";
            this.stockCompanyColumn.FillWeight = 160F;
            this.stockCompanyColumn.HeaderText = "Company";
            this.stockCompanyColumn.Name = "stockCompanyColumn";
            //
            // stockSectorColumn
            //
            this.stockSectorColumn.DataPropertyName = "Sector";
            this.stockSectorColumn.HeaderText = "Sector";
            this.stockSectorColumn.Name = "stockSectorColumn";
            //
            // stockPriceColumn
            //
            this.stockPriceColumn.DataPropertyName = "CurrentPrice";
            dataGridViewCellStyle3.Format = "C2";
            this.stockPriceColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.stockPriceColumn.FillWeight = 80F;
            this.stockPriceColumn.HeaderText = "Price";
            this.stockPriceColumn.Name = "stockPriceColumn";
            //
            // stockVolatilityColumn
            //
            this.stockVolatilityColumn.DataPropertyName = "Volatility";
            dataGridViewCellStyle4.Format = "P2";
            this.stockVolatilityColumn.DefaultCellStyle = dataGridViewCellStyle4;
            this.stockVolatilityColumn.FillWeight = 80F;
            this.stockVolatilityColumn.HeaderText = "Volatility";
            this.stockVolatilityColumn.Name = "stockVolatilityColumn";
            //
            // stockDividendColumn
            //
            this.stockDividendColumn.DataPropertyName = "DividendYield";
            dataGridViewCellStyle5.Format = "P2";
            this.stockDividendColumn.DefaultCellStyle = dataGridViewCellStyle5;
            this.stockDividendColumn.FillWeight = 80F;
            this.stockDividendColumn.HeaderText = "Dividend yield";
            this.stockDividendColumn.Name = "stockDividendColumn";
            //
            // stockActionsPanel
            //
            this.stockActionsPanel.Controls.Add(this.addStockButton);
            this.stockActionsPanel.Controls.Add(this.editStockButton);
            this.stockActionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.stockActionsPanel.Location = new System.Drawing.Point(10, 264);
            this.stockActionsPanel.Name = "stockActionsPanel";
            this.stockActionsPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.stockActionsPanel.Size = new System.Drawing.Size(850, 45);
            this.stockActionsPanel.TabIndex = 2;
            //
            // addStockButton
            //
            this.addStockButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.addStockButton.Location = new System.Drawing.Point(550, 10);
            this.addStockButton.Name = "addStockButton";
            this.addStockButton.Size = new System.Drawing.Size(150, 35);
            this.addStockButton.TabIndex = 0;
            this.addStockButton.Text = "Add stock";
            this.addStockButton.UseVisualStyleBackColor = true;
            this.addStockButton.Click += new System.EventHandler(this.addStockButton_Click);
            //
            // editStockButton
            //
            this.editStockButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.editStockButton.Location = new System.Drawing.Point(700, 10);
            this.editStockButton.Name = "editStockButton";
            this.editStockButton.Size = new System.Drawing.Size(150, 35);
            this.editStockButton.TabIndex = 1;
            this.editStockButton.Text = "Edit stock";
            this.editStockButton.UseVisualStyleBackColor = true;
            this.editStockButton.Click += new System.EventHandler(this.editStockButton_Click);
            //
            // marketControlsPanel
            //
            this.marketControlsPanel.Controls.Add(this.speedComboBox);
            this.marketControlsPanel.Controls.Add(this.speedLabel);
            this.marketControlsPanel.Controls.Add(this.marketEventButton);
            this.marketControlsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.marketControlsPanel.Location = new System.Drawing.Point(10, 23);
            this.marketControlsPanel.Name = "marketControlsPanel";
            this.marketControlsPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.marketControlsPanel.Size = new System.Drawing.Size(850, 40);
            this.marketControlsPanel.TabIndex = 0;
            //
            // speedComboBox
            //
            this.speedComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.speedComboBox.FormattingEnabled = true;
            this.speedComboBox.Location = new System.Drawing.Point(140, 7);
            this.speedComboBox.Name = "speedComboBox";
            this.speedComboBox.Size = new System.Drawing.Size(180, 21);
            this.speedComboBox.TabIndex = 1;
            this.speedComboBox.SelectedIndexChanged += new System.EventHandler(this.speedComboBox_SelectedIndexChanged);
            //
            // speedLabel
            //
            this.speedLabel.AutoSize = true;
            this.speedLabel.Location = new System.Drawing.Point(0, 10);
            this.speedLabel.Name = "speedLabel";
            this.speedLabel.Size = new System.Drawing.Size(92, 13);
            this.speedLabel.TabIndex = 0;
            this.speedLabel.Text = "Simulation speed:";
            //
            // marketEventButton
            //
            this.marketEventButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.marketEventButton.Location = new System.Drawing.Point(670, 0);
            this.marketEventButton.Name = "marketEventButton";
            this.marketEventButton.Size = new System.Drawing.Size(180, 35);
            this.marketEventButton.TabIndex = 2;
            this.marketEventButton.Text = "Trigger market event";
            this.marketEventButton.UseVisualStyleBackColor = true;
            this.marketEventButton.Click += new System.EventHandler(this.marketEventButton_Click);
            //
            // usersGroupBox
            //
            this.usersGroupBox.Controls.Add(this.usersGrid);
            this.usersGroupBox.Controls.Add(this.userActionsPanel);
            this.usersGroupBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.usersGroupBox.Location = new System.Drawing.Point(15, 0);
            this.usersGroupBox.Name = "usersGroupBox";
            this.usersGroupBox.Padding = new System.Windows.Forms.Padding(10);
            this.usersGroupBox.Size = new System.Drawing.Size(870, 260);
            this.usersGroupBox.TabIndex = 0;
            this.usersGroupBox.TabStop = false;
            this.usersGroupBox.Text = "Users";
            //
            // usersGrid
            //
            this.usersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.usersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idColumn,
            this.usernameColumn,
            this.cashColumn,
            this.adminColumn,
            this.createdColumn});
            this.usersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usersGrid.Location = new System.Drawing.Point(10, 23);
            this.usersGrid.Name = "usersGrid";
            this.usersGrid.Size = new System.Drawing.Size(850, 182);
            this.usersGrid.TabIndex = 0;
            this.usersGrid.SelectionChanged += new System.EventHandler(this.usersGrid_SelectionChanged);
            //
            // idColumn
            //
            this.idColumn.DataPropertyName = "UserID";
            this.idColumn.FillWeight = 50F;
            this.idColumn.HeaderText = "ID";
            this.idColumn.Name = "idColumn";
            //
            // usernameColumn
            //
            this.usernameColumn.DataPropertyName = "Username";
            this.usernameColumn.FillWeight = 150F;
            this.usernameColumn.HeaderText = "Username";
            this.usernameColumn.Name = "usernameColumn";
            //
            // cashColumn
            //
            this.cashColumn.DataPropertyName = "CashBalance";
            dataGridViewCellStyle1.Format = "C2";
            this.cashColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.cashColumn.HeaderText = "Cash";
            this.cashColumn.Name = "cashColumn";
            //
            // adminColumn
            //
            this.adminColumn.DataPropertyName = "IsAdmin";
            this.adminColumn.FillWeight = 50F;
            this.adminColumn.HeaderText = "Admin";
            this.adminColumn.Name = "adminColumn";
            //
            // createdColumn
            //
            this.createdColumn.DataPropertyName = "CreatedAt";
            dataGridViewCellStyle2.Format = "g";
            this.createdColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.createdColumn.HeaderText = "Created";
            this.createdColumn.Name = "createdColumn";
            //
            // userActionsPanel
            //
            this.userActionsPanel.Controls.Add(this.resetCashButton);
            this.userActionsPanel.Controls.Add(this.deleteUserButton);
            this.userActionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.userActionsPanel.Location = new System.Drawing.Point(10, 205);
            this.userActionsPanel.Name = "userActionsPanel";
            this.userActionsPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.userActionsPanel.Size = new System.Drawing.Size(850, 45);
            this.userActionsPanel.TabIndex = 1;
            //
            // resetCashButton
            //
            this.resetCashButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.resetCashButton.Location = new System.Drawing.Point(550, 10);
            this.resetCashButton.Name = "resetCashButton";
            this.resetCashButton.Size = new System.Drawing.Size(150, 35);
            this.resetCashButton.TabIndex = 0;
            this.resetCashButton.Text = "Reset cash";
            this.resetCashButton.UseVisualStyleBackColor = true;
            this.resetCashButton.Click += new System.EventHandler(this.resetCashButton_Click);
            //
            // deleteUserButton
            //
            this.deleteUserButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.deleteUserButton.Location = new System.Drawing.Point(700, 10);
            this.deleteUserButton.Name = "deleteUserButton";
            this.deleteUserButton.Size = new System.Drawing.Size(150, 35);
            this.deleteUserButton.TabIndex = 1;
            this.deleteUserButton.Text = "Delete user";
            this.deleteUserButton.UseVisualStyleBackColor = true;
            this.deleteUserButton.Click += new System.EventHandler(this.deleteUserButton_Click);
            //
            // AdminPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bodyPanel);
            this.Controls.Add(this.titleLabel);
            this.Name = "AdminPanel";
            this.Size = new System.Drawing.Size(900, 654);
            this.bodyPanel.ResumeLayout(false);
            this.marketGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.stocksGrid)).EndInit();
            this.stockActionsPanel.ResumeLayout(false);
            this.marketControlsPanel.ResumeLayout(false);
            this.marketControlsPanel.PerformLayout();
            this.usersGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).EndInit();
            this.userActionsPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel bodyPanel;
        private System.Windows.Forms.GroupBox usersGroupBox;
        private System.Windows.Forms.DataGridView usersGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn idColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cashColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn adminColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn createdColumn;
        private System.Windows.Forms.Panel userActionsPanel;
        private System.Windows.Forms.Button resetCashButton;
        private System.Windows.Forms.Button deleteUserButton;
        private System.Windows.Forms.GroupBox marketGroupBox;
        private System.Windows.Forms.Panel marketControlsPanel;
        private System.Windows.Forms.Label speedLabel;
        private System.Windows.Forms.ComboBox speedComboBox;
        private System.Windows.Forms.Button marketEventButton;
        private System.Windows.Forms.DataGridView stocksGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockSymbolColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockCompanyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockSectorColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockPriceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockVolatilityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockDividendColumn;
        private System.Windows.Forms.Panel stockActionsPanel;
        private System.Windows.Forms.Button addStockButton;
        private System.Windows.Forms.Button editStockButton;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
