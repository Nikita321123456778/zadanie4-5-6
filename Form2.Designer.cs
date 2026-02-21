namespace _3_4
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            bindingSource1 = new BindingSource(components);
            dataGridView1 = new DataGridView();
            productIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productTypeIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            produictPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            procuctMinCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sellHiistoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            saveButton = new Button();
            categorySource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categorySource).BeginInit();
            SuspendLayout();
            // 
            // bindingSource1
            // 
            bindingSource1.DataSource = typeof(Models.Product);
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { productIdDataGridViewTextBoxColumn, productNameDataGridViewTextBoxColumn, productTypeIdDataGridViewTextBoxColumn, produictPriceDataGridViewTextBoxColumn, procuctMinCountDataGridViewTextBoxColumn, productTypeDataGridViewTextBoxColumn, sellHiistoriesDataGridViewTextBoxColumn });
            dataGridView1.DataSource = bindingSource1;
            dataGridView1.Location = new Point(32, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(429, 280);
            dataGridView1.TabIndex = 0;
            // 
            // productIdDataGridViewTextBoxColumn
            // 
            productIdDataGridViewTextBoxColumn.DataPropertyName = "ProductId";
            productIdDataGridViewTextBoxColumn.HeaderText = "ProductId";
            productIdDataGridViewTextBoxColumn.Name = "productIdDataGridViewTextBoxColumn";
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            // 
            // productTypeIdDataGridViewTextBoxColumn
            // 
            productTypeIdDataGridViewTextBoxColumn.DataPropertyName = "ProductTypeId";
            productTypeIdDataGridViewTextBoxColumn.HeaderText = "ProductTypeId";
            productTypeIdDataGridViewTextBoxColumn.Name = "productTypeIdDataGridViewTextBoxColumn";
            // 
            // produictPriceDataGridViewTextBoxColumn
            // 
            produictPriceDataGridViewTextBoxColumn.DataPropertyName = "ProduictPrice";
            produictPriceDataGridViewTextBoxColumn.HeaderText = "ProduictPrice";
            produictPriceDataGridViewTextBoxColumn.Name = "produictPriceDataGridViewTextBoxColumn";
            // 
            // procuctMinCountDataGridViewTextBoxColumn
            // 
            procuctMinCountDataGridViewTextBoxColumn.DataPropertyName = "ProcuctMinCount";
            procuctMinCountDataGridViewTextBoxColumn.HeaderText = "ProcuctMinCount";
            procuctMinCountDataGridViewTextBoxColumn.Name = "procuctMinCountDataGridViewTextBoxColumn";
            // 
            // productTypeDataGridViewTextBoxColumn
            // 
            productTypeDataGridViewTextBoxColumn.DataPropertyName = "ProductType";
            productTypeDataGridViewTextBoxColumn.HeaderText = "ProductType";
            productTypeDataGridViewTextBoxColumn.Name = "productTypeDataGridViewTextBoxColumn";
            // 
            // sellHiistoriesDataGridViewTextBoxColumn
            // 
            sellHiistoriesDataGridViewTextBoxColumn.DataPropertyName = "SellHiistories";
            sellHiistoriesDataGridViewTextBoxColumn.HeaderText = "SellHiistories";
            sellHiistoriesDataGridViewTextBoxColumn.Name = "sellHiistoriesDataGridViewTextBoxColumn";
            // 
            // saveButton
            // 
            saveButton.Location = new Point(467, 240);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(75, 23);
            saveButton.TabIndex = 1;
            saveButton.Text = "button1";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // categorySource
            // 
            categorySource.DataSource = typeof(Models.ProductType);
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(saveButton);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)categorySource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource bindingSource1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn productIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productTypeIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn produictPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn procuctMinCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productTypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sellHiistoriesDataGridViewTextBoxColumn;
        private Button saveButton;
        private BindingSource categorySource;
    }
}