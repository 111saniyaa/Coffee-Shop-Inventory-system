namespace Coffee_Shop_Inventory_with_lables
{
    partial class FrmInventory
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            button1 = new Button();
            button3 = new Button();
            lblSelectedFile = new Label();
            selectFileDialog = new OpenFileDialog();
            dataGridView1 = new DataGridView();
            IncQty = new Button();
            DecQty = new Button();
            CoffeeItemGroupBox = new GroupBox();
            SupplierTextBox = new TextBox();
            CategoryTextBox = new TextBox();
            CostTextBox = new TextBox();
            QtyTextBox = new TextBox();
            DescTextBox = new TextBox();
            lblSupplier = new Label();
            lblCategory = new Label();
            lblCost = new Label();
            lblQty = new Label();
            lblDesc = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lblErrorMsg = new Label();
            btnDeleteItem = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            CoffeeItemGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(366, 22);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(327, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Coffee Shop Inventory";
            // 
            // button1
            // 
            button1.Location = new Point(841, 536);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(306, 48);
            button1.TabIndex = 27;
            button1.Text = "Add Item";
            button1.UseVisualStyleBackColor = true;
            button1.Click += BtnAdd_ClickEventHandler;
            // 
            // button3
            // 
            button3.Location = new Point(658, 538);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(96, 48);
            button3.TabIndex = 29;
            button3.Text = "Exit";
            button3.UseVisualStyleBackColor = true;
            button3.Click += exit_Click;
            // 
            // lblSelectedFile
            // 
            lblSelectedFile.ForeColor = Color.Firebrick;
            lblSelectedFile.Location = new Point(345, 615);
            lblSelectedFile.Margin = new Padding(2, 0, 2, 0);
            lblSelectedFile.Name = "lblSelectedFile";
            lblSelectedFile.Size = new Size(562, 52);
            lblSelectedFile.TabIndex = 36;
            lblSelectedFile.Text = "Path";
            lblSelectedFile.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // selectFileDialog
            // 
            selectFileDialog.FileName = "openFileDialog1";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(82, 242);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(695, 275);
            dataGridView1.TabIndex = 38;
            dataGridView1.CellClick += GridView_ClickEventHandler;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // IncQty
            // 
            IncQty.Location = new Point(66, 536);
            IncQty.Margin = new Padding(2);
            IncQty.Name = "IncQty";
            IncQty.Size = new Size(91, 49);
            IncQty.TabIndex = 39;
            IncQty.Text = "Inc Qty";
            IncQty.UseVisualStyleBackColor = true;
            IncQty.Click += BtnIncQty_ClickEventHandler;
            // 
            // DecQty
            // 
            DecQty.Location = new Point(208, 536);
            DecQty.Margin = new Padding(2);
            DecQty.Name = "DecQty";
            DecQty.Size = new Size(83, 49);
            DecQty.TabIndex = 40;
            DecQty.Text = "Dec Qty";
            DecQty.UseVisualStyleBackColor = true;
            DecQty.Click += BtnDecQty_ClickEventHandler;
            // 
            // CoffeeItemGroupBox
            // 
            CoffeeItemGroupBox.Controls.Add(SupplierTextBox);
            CoffeeItemGroupBox.Controls.Add(CategoryTextBox);
            CoffeeItemGroupBox.Controls.Add(CostTextBox);
            CoffeeItemGroupBox.Controls.Add(QtyTextBox);
            CoffeeItemGroupBox.Controls.Add(DescTextBox);
            CoffeeItemGroupBox.Controls.Add(lblSupplier);
            CoffeeItemGroupBox.Controls.Add(lblCategory);
            CoffeeItemGroupBox.Controls.Add(lblCost);
            CoffeeItemGroupBox.Controls.Add(lblQty);
            CoffeeItemGroupBox.Controls.Add(lblDesc);
            CoffeeItemGroupBox.Location = new Point(841, 192);
            CoffeeItemGroupBox.Margin = new Padding(2);
            CoffeeItemGroupBox.Name = "CoffeeItemGroupBox";
            CoffeeItemGroupBox.Padding = new Padding(2);
            CoffeeItemGroupBox.Size = new Size(306, 303);
            CoffeeItemGroupBox.TabIndex = 41;
            CoffeeItemGroupBox.TabStop = false;
            CoffeeItemGroupBox.Text = "Add new item to the inventory";
            // 
            // SupplierTextBox
            // 
            SupplierTextBox.Location = new Point(131, 242);
            SupplierTextBox.Margin = new Padding(2);
            SupplierTextBox.Name = "SupplierTextBox";
            SupplierTextBox.Size = new Size(147, 27);
            SupplierTextBox.TabIndex = 9;
            // 
            // CategoryTextBox
            // 
            CategoryTextBox.Location = new Point(131, 194);
            CategoryTextBox.Margin = new Padding(2);
            CategoryTextBox.Name = "CategoryTextBox";
            CategoryTextBox.Size = new Size(147, 27);
            CategoryTextBox.TabIndex = 8;
            // 
            // CostTextBox
            // 
            CostTextBox.Location = new Point(131, 145);
            CostTextBox.Margin = new Padding(2);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(147, 27);
            CostTextBox.TabIndex = 7;
            // 
            // QtyTextBox
            // 
            QtyTextBox.Location = new Point(131, 96);
            QtyTextBox.Margin = new Padding(2);
            QtyTextBox.Name = "QtyTextBox";
            QtyTextBox.Size = new Size(147, 27);
            QtyTextBox.TabIndex = 6;
            // 
            // DescTextBox
            // 
            DescTextBox.Location = new Point(131, 50);
            DescTextBox.Margin = new Padding(2);
            DescTextBox.Name = "DescTextBox";
            DescTextBox.Size = new Size(147, 27);
            DescTextBox.TabIndex = 5;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(25, 247);
            lblSupplier.Margin = new Padding(2, 0, 2, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(71, 20);
            lblSupplier.TabIndex = 4;
            lblSupplier.Text = "Supplier: ";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(25, 199);
            lblCategory.Margin = new Padding(2, 0, 2, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(72, 20);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category:";
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.Location = new Point(25, 150);
            lblCost.Margin = new Padding(2, 0, 2, 0);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(41, 20);
            lblCost.TabIndex = 2;
            lblCost.Text = "Cost:";
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(25, 101);
            lblQty.Margin = new Padding(2, 0, 2, 0);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(68, 20);
            lblQty.TabIndex = 1;
            lblQty.Text = "Quantity:";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(25, 55);
            lblDesc.Margin = new Padding(2, 0, 2, 0);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(92, 20);
            lblDesc.TabIndex = 0;
            lblDesc.Text = "Description: ";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lblErrorMsg
            // 
            lblErrorMsg.AutoSize = true;
            lblErrorMsg.ForeColor = Color.Red;
            lblErrorMsg.Location = new Point(841, 497);
            lblErrorMsg.Margin = new Padding(2, 0, 2, 0);
            lblErrorMsg.Name = "lblErrorMsg";
            lblErrorMsg.Size = new Size(103, 20);
            lblErrorMsg.TabIndex = 10;
            lblErrorMsg.Text = "Error Message";
            // 
            // btnDeleteItem
            // 
            btnDeleteItem.Location = new Point(354, 536);
            btnDeleteItem.Margin = new Padding(2);
            btnDeleteItem.Name = "btnDeleteItem";
            btnDeleteItem.Size = new Size(94, 50);
            btnDeleteItem.TabIndex = 42;
            btnDeleteItem.Text = "Delete Item";
            btnDeleteItem.UseVisualStyleBackColor = true;
            btnDeleteItem.Click += BtnDeleteItem_ClickEventHandler;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(32, 98);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(238, 41);
            lblSearch.TabIndex = 43;
            lblSearch.Text = "Search Product:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(32, 142);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 44;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(208, 142);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(97, 38);
            btnSearch.TabIndex = 46;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(311, 142);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 38);
            btnClear.TabIndex = 47;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClearSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightSteelBlue;
            label1.Font = new Font("Viner Hand ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(175, 22);
            label1.Name = "label1";
            label1.Size = new Size(186, 48);
            label1.TabIndex = 48;
            label1.Text = "Sabi Theory";
            // 
            // FrmInventory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1222, 691);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDeleteItem);
            Controls.Add(lblErrorMsg);
            Controls.Add(CoffeeItemGroupBox);
            Controls.Add(DecQty);
            Controls.Add(IncQty);
            Controls.Add(dataGridView1);
            Controls.Add(lblSelectedFile);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(lblTitle);
            Margin = new Padding(2);
            Name = "FrmInventory";
            SizeGripStyle = SizeGripStyle.Show;
            Text = "Coffee Shop Inventory";
            Load += PopulateGrid_LoadEventHandler;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            CoffeeItemGroupBox.ResumeLayout(false);
            CoffeeItemGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button button1;
        private Button button3;
        private Label lblSelectedFile;
        private OpenFileDialog selectFileDialog;
        private DataGridView dataGridView1;
        private Button IncQty;
        private Button DecQty;
        private GroupBox CoffeeItemGroupBox;
        private Label lblDesc;
        private Label lblQty;
        private Label lblCost;
        private Label lblCategory;
        private TextBox SupplierTextBox;
        private TextBox CategoryTextBox;
        private TextBox CostTextBox;
        private TextBox QtyTextBox;
        private TextBox DescTextBox;
        private Label lblSupplier;
        private ContextMenuStrip contextMenuStrip1;
        private Label lblErrorMsg;
        private Button btnDeleteItem;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private Label label1;
    }
}
