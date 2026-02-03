namespace ProductAnalyzer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.btnLoad = new System.Windows.Forms.Button();
            this.dgvGroupAverages = new System.Windows.Forms.DataGridView();
            this.dgvWarehouses = new System.Windows.Forms.DataGridView();
            this.lblMaxWarehouse = new System.Windows.Forms.Label();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnCreateSample = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.ColumnGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAvgPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnWarehouse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnWarehouseCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupAverages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(180, 40);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Загрузить данные из файла";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // dgvGroupAverages
            // 
            this.dgvGroupAverages.AllowUserToAddRows = false;
            this.dgvGroupAverages.AllowUserToDeleteRows = false;
            this.dgvGroupAverages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGroupAverages.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnGroup,
            this.ColumnAvgPrice,
            this.ColumnCount});
            this.dgvGroupAverages.Location = new System.Drawing.Point(6, 19);
            this.dgvGroupAverages.Name = "dgvGroupAverages";
            this.dgvGroupAverages.ReadOnly = true;
            this.dgvGroupAverages.RowHeadersVisible = false;
            this.dgvGroupAverages.Size = new System.Drawing.Size(370, 120);
            this.dgvGroupAverages.TabIndex = 1;
            // 
            // dgvWarehouses
            // 
            this.dgvWarehouses.AllowUserToAddRows = false;
            this.dgvWarehouses.AllowUserToDeleteRows = false;
            this.dgvWarehouses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWarehouses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnWarehouse,
            this.ColumnWarehouseCount});
            this.dgvWarehouses.Location = new System.Drawing.Point(6, 19);
            this.dgvWarehouses.Name = "dgvWarehouses";
            this.dgvWarehouses.ReadOnly = true;
            this.dgvWarehouses.RowHeadersVisible = false;
            this.dgvWarehouses.Size = new System.Drawing.Size(370, 120);
            this.dgvWarehouses.TabIndex = 2;
            // 
            // lblMaxWarehouse
            // 
            this.lblMaxWarehouse.AutoSize = true;
            this.lblMaxWarehouse.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaxWarehouse.Location = new System.Drawing.Point(12, 390);
            this.lblMaxWarehouse.Name = "lblMaxWarehouse";
            this.lblMaxWarehouse.Size = new System.Drawing.Size(0, 17);
            this.lblMaxWarehouse.TabIndex = 3;
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(198, 12);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(180, 40);
            this.btnAnalyze.TabIndex = 4;
            this.btnAnalyze.Text = "Анализировать";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvGroupAverages);
            this.groupBox1.Location = new System.Drawing.Point(12, 100);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(382, 145);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Средняя стоимость по группам";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvWarehouses);
            this.groupBox2.Location = new System.Drawing.Point(12, 251);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(382, 145);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Количество товаров по складам";
            // 
            // btnCreateSample
            // 
            this.btnCreateSample.Location = new System.Drawing.Point(12, 58);
            this.btnCreateSample.Name = "btnCreateSample";
            this.btnCreateSample.Size = new System.Drawing.Size(180, 30);
            this.btnCreateSample.TabIndex = 7;
            this.btnCreateSample.Text = "Создать образец файла";
            this.btnCreateSample.UseVisualStyleBackColor = true;
            this.btnCreateSample.Click += new System.EventHandler(this.btnCreateSample_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(198, 68);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 8;
            // 
            // ColumnGroup
            // 
            this.ColumnGroup.HeaderText = "Товарная группа";
            this.ColumnGroup.Name = "ColumnGroup";
            this.ColumnGroup.ReadOnly = true;
            this.ColumnGroup.Width = 180;
            // 
            // ColumnAvgPrice
            // 
            this.ColumnAvgPrice.HeaderText = "Средняя цена";
            this.ColumnAvgPrice.Name = "ColumnAvgPrice";
            this.ColumnAvgPrice.ReadOnly = true;
            this.ColumnAvgPrice.Width = 90;
            // 
            // ColumnCount
            // 
            this.ColumnCount.HeaderText = "Количество";
            this.ColumnCount.Name = "ColumnCount";
            this.ColumnCount.ReadOnly = true;
            this.ColumnCount.Width = 80;
            // 
            // ColumnWarehouse
            // 
            this.ColumnWarehouse.HeaderText = "Склад";
            this.ColumnWarehouse.Name = "ColumnWarehouse";
            this.ColumnWarehouse.ReadOnly = true;
            this.ColumnWarehouse.Width = 220;
            // 
            // ColumnWarehouseCount
            // 
            this.ColumnWarehouseCount.HeaderText = "Количество товаров";
            this.ColumnWarehouseCount.Name = "ColumnWarehouseCount";
            this.ColumnWarehouseCount.ReadOnly = true;
            this.ColumnWarehouseCount.Width = 120;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 425);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnCreateSample);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.lblMaxWarehouse);
            this.Controls.Add(this.btnLoad);
            this.Name = "Form1";
            this.Text = "Анализ товаров";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupAverages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.DataGridView dgvGroupAverages;
        private System.Windows.Forms.DataGridView dgvWarehouses;
        private System.Windows.Forms.Label lblMaxWarehouse;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCreateSample;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnAvgPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnWarehouse;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnWarehouseCount;
    }
}