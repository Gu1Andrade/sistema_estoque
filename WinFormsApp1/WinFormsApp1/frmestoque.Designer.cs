namespace WinFormsApp1
{
    partial class frmestoque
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
            tableLayoutPanel1 = new TableLayoutPanel();
            lbcategoriaproduto = new Label();
            lbstatus = new Label();
            lbpreco = new Label();
            lbquantidade = new Label();
            lbproduto = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 9;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.31707335F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.31707335F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.1463413F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.1463413F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.1463413F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.1463413F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.1463413F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.31707335F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.31707335F));
            tableLayoutPanel1.Controls.Add(lbcategoriaproduto, 3, 1);
            tableLayoutPanel1.Controls.Add(lbstatus, 4, 1);
            tableLayoutPanel1.Controls.Add(lbpreco, 5, 1);
            tableLayoutPanel1.Controls.Add(lbquantidade, 6, 1);
            tableLayoutPanel1.Controls.Add(lbproduto, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 11;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lbcategoriaproduto
            // 
            lbcategoriaproduto.AutoSize = true;
            lbcategoriaproduto.Dock = DockStyle.Top;
            lbcategoriaproduto.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbcategoriaproduto.Location = new Point(232, 35);
            lbcategoriaproduto.Name = "lbcategoriaproduto";
            lbcategoriaproduto.Size = new Size(107, 22);
            lbcategoriaproduto.TabIndex = 1;
            lbcategoriaproduto.Text = "categoria";
            // 
            // lbstatus
            // 
            lbstatus.AutoSize = true;
            lbstatus.Dock = DockStyle.Top;
            lbstatus.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbstatus.Location = new Point(345, 35);
            lbstatus.Name = "lbstatus";
            lbstatus.Size = new Size(107, 22);
            lbstatus.TabIndex = 2;
            lbstatus.Text = "status";
            // 
            // lbpreco
            // 
            lbpreco.AutoSize = true;
            lbpreco.Dock = DockStyle.Top;
            lbpreco.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbpreco.Location = new Point(458, 35);
            lbpreco.Name = "lbpreco";
            lbpreco.Size = new Size(107, 22);
            lbpreco.TabIndex = 3;
            lbpreco.Text = "preço";
            // 
            // lbquantidade
            // 
            lbquantidade.AutoSize = true;
            lbquantidade.Dock = DockStyle.Top;
            lbquantidade.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbquantidade.Location = new Point(571, 35);
            lbquantidade.Name = "lbquantidade";
            lbquantidade.Size = new Size(107, 22);
            lbquantidade.TabIndex = 4;
            lbquantidade.Text = "quantidade";
            // 
            // lbproduto
            // 
            lbproduto.AutoSize = true;
            lbproduto.Dock = DockStyle.Top;
            lbproduto.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbproduto.Location = new Point(119, 35);
            lbproduto.Name = "lbproduto";
            lbproduto.Size = new Size(107, 22);
            lbproduto.TabIndex = 5;
            lbproduto.Text = "produto";
            // 
            // frmestoque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "frmestoque";
            Text = "frmestoque";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private CheckBox cbnomeproduto;
        private Label lbcategoriaproduto;
        private Label lbstatus;
        private Label lbpreco;
        private Label lbquantidade;
        private Label lbproduto;
    }
}