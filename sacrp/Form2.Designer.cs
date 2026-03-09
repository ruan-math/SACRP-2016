namespace SACRP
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
            this.components = new System.ComponentModel.Container();
            this.cadastroBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.veiculosDataSet = new SACRP.veiculosDataSet();
            this.cadastroTableAdapter = new SACRP.veiculosDataSetTableAdapters.cadastroTableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.button1 = new System.Windows.Forms.Button();
            this.cARGODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sETORDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pROPRIÉTARIODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cORDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mODELODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pLACADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.identificaçãoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cadastroBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.veiculosDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cadastroBindingSource
            // 
            this.cadastroBindingSource.DataMember = "cadastro";
            this.cadastroBindingSource.DataSource = this.veiculosDataSet;
            // 
            // veiculosDataSet
            // 
            this.veiculosDataSet.DataSetName = "veiculosDataSet";
            this.veiculosDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cadastroTableAdapter
            // 
            this.cadastroTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.identificaçãoDataGridViewTextBoxColumn,
            this.pLACADataGridViewTextBoxColumn,
            this.mODELODataGridViewTextBoxColumn,
            this.cORDataGridViewTextBoxColumn,
            this.pROPRIÉTARIODataGridViewTextBoxColumn,
            this.sETORDataGridViewTextBoxColumn,
            this.cARGODataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.cadastroBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 24);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1076, 509);
            this.dataGridView1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1076, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(993, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Atualizar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // cARGODataGridViewTextBoxColumn
            // 
            this.cARGODataGridViewTextBoxColumn.DataPropertyName = "CARGO";
            this.cARGODataGridViewTextBoxColumn.HeaderText = "CARGO";
            this.cARGODataGridViewTextBoxColumn.Name = "cARGODataGridViewTextBoxColumn";
            this.cARGODataGridViewTextBoxColumn.Width = 120;
            // 
            // sETORDataGridViewTextBoxColumn
            // 
            this.sETORDataGridViewTextBoxColumn.DataPropertyName = "SETOR";
            this.sETORDataGridViewTextBoxColumn.HeaderText = "SETOR";
            this.sETORDataGridViewTextBoxColumn.Name = "sETORDataGridViewTextBoxColumn";
            this.sETORDataGridViewTextBoxColumn.Width = 200;
            // 
            // pROPRIÉTARIODataGridViewTextBoxColumn
            // 
            this.pROPRIÉTARIODataGridViewTextBoxColumn.DataPropertyName = "PROPRIÉTARIO";
            this.pROPRIÉTARIODataGridViewTextBoxColumn.HeaderText = "PROPRIÉTARIO";
            this.pROPRIÉTARIODataGridViewTextBoxColumn.Name = "pROPRIÉTARIODataGridViewTextBoxColumn";
            this.pROPRIÉTARIODataGridViewTextBoxColumn.Width = 270;
            // 
            // cORDataGridViewTextBoxColumn
            // 
            this.cORDataGridViewTextBoxColumn.DataPropertyName = "COR";
            this.cORDataGridViewTextBoxColumn.HeaderText = "COR";
            this.cORDataGridViewTextBoxColumn.Name = "cORDataGridViewTextBoxColumn";
            this.cORDataGridViewTextBoxColumn.Width = 110;
            // 
            // mODELODataGridViewTextBoxColumn
            // 
            this.mODELODataGridViewTextBoxColumn.DataPropertyName = "MODELO";
            this.mODELODataGridViewTextBoxColumn.HeaderText = "MODELO";
            this.mODELODataGridViewTextBoxColumn.Name = "mODELODataGridViewTextBoxColumn";
            this.mODELODataGridViewTextBoxColumn.Width = 150;
            // 
            // pLACADataGridViewTextBoxColumn
            // 
            this.pLACADataGridViewTextBoxColumn.DataPropertyName = "PLACA";
            this.pLACADataGridViewTextBoxColumn.HeaderText = "PLACA";
            this.pLACADataGridViewTextBoxColumn.Name = "pLACADataGridViewTextBoxColumn";
            // 
            // identificaçãoDataGridViewTextBoxColumn
            // 
            this.identificaçãoDataGridViewTextBoxColumn.DataPropertyName = "Identificação";
            this.identificaçãoDataGridViewTextBoxColumn.HeaderText = "Identificação";
            this.identificaçãoDataGridViewTextBoxColumn.Name = "identificaçãoDataGridViewTextBoxColumn";
            this.identificaçãoDataGridViewTextBoxColumn.Width = 80;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1076, 533);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form2";
            this.Text = "Veículos Cadastrados";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cadastroBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.veiculosDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private veiculosDataSet veiculosDataSet;
        private System.Windows.Forms.BindingSource cadastroBindingSource;
        private veiculosDataSetTableAdapters.cadastroTableAdapter cadastroTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn identificaçãoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pLACADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mODELODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cORDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pROPRIÉTARIODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sETORDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cARGODataGridViewTextBoxColumn;
    }
}