namespace App.WinForms.View
{
    partial class Productview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productview));
            this.pnltable = new System.Windows.Forms.TableLayoutPanel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbEdit = new System.Windows.Forms.ToolStripButton();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbview = new System.Windows.Forms.ToolStripButton();
            this.tsbdel = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbrefresh = new System.Windows.Forms.ToolStripButton();
            this.tblfilter = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.pnlgrid = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.Colid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colcategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colprice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colstock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.pnltable.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.tblfilter.SuspendLayout();
            this.pnlgrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // pnltable
            // 
            this.pnltable.ColumnCount = 1;
            this.pnltable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnltable.Controls.Add(this.toolStrip1, 0, 0);
            this.pnltable.Controls.Add(this.tblfilter, 0, 1);
            this.pnltable.Controls.Add(this.pnlgrid, 0, 2);
            this.pnltable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnltable.Location = new System.Drawing.Point(0, 0);
            this.pnltable.Name = "pnltable";
            this.pnltable.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnltable.RowCount = 3;
            this.pnltable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.pnltable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.pnltable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnltable.Size = new System.Drawing.Size(1119, 525);
            this.pnltable.TabIndex = 0;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbEdit,
            this.tsbAdd,
            this.tsbview,
            this.tsbdel,
            this.toolStripSeparator1,
            this.tsbrefresh});
            this.toolStrip1.Location = new System.Drawing.Point(12, 10);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1095, 27);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbEdit
            // 
            this.tsbEdit.Image = ((System.Drawing.Image)(resources.GetObject("tsbEdit.Image")));
            this.tsbEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEdit.Name = "tsbEdit";
            this.tsbEdit.Size = new System.Drawing.Size(59, 24);
            this.tsbEdit.Text = "Edit";
            // 
            // tsbAdd
            // 
            this.tsbAdd.Image = ((System.Drawing.Image)(resources.GetObject("tsbAdd.Image")));
            this.tsbAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbAdd.Name = "tsbAdd";
            this.tsbAdd.Size = new System.Drawing.Size(61, 24);
            this.tsbAdd.Text = "Add";
            // 
            // tsbview
            // 
            this.tsbview.Image = ((System.Drawing.Image)(resources.GetObject("tsbview.Image")));
            this.tsbview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbview.Name = "tsbview";
            this.tsbview.Size = new System.Drawing.Size(65, 24);
            this.tsbview.Text = "View";
            // 
            // tsbdel
            // 
            this.tsbdel.Image = ((System.Drawing.Image)(resources.GetObject("tsbdel.Image")));
            this.tsbdel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbdel.Name = "tsbdel";
            this.tsbdel.Size = new System.Drawing.Size(77, 24);
            this.tsbdel.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbrefresh
            // 
            this.tsbrefresh.Image = ((System.Drawing.Image)(resources.GetObject("tsbrefresh.Image")));
            this.tsbrefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbrefresh.Name = "tsbrefresh";
            this.tsbrefresh.Size = new System.Drawing.Size(82, 24);
            this.tsbrefresh.Text = "Refresh";
            // 
            // tblfilter
            // 
            this.tblfilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblfilter.BackColor = System.Drawing.Color.White;
            this.tblfilter.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tblfilter.ColumnCount = 3;
            this.tblfilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tblfilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblfilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblfilter.Controls.Add(this.label1, 0, 0);
            this.tblfilter.Controls.Add(this.label2, 1, 0);
            this.tblfilter.Controls.Add(this.label3, 2, 0);
            this.tblfilter.Controls.Add(this.textBox1, 0, 1);
            this.tblfilter.Controls.Add(this.comboBox1, 1, 1);
            this.tblfilter.Controls.Add(this.comboBox2, 2, 1);
            this.tblfilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblfilter.Location = new System.Drawing.Point(15, 69);
            this.tblfilter.Name = "tblfilter";
            this.tblfilter.RowCount = 2;
            this.tblfilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblfilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblfilter.Size = new System.Drawing.Size(1089, 78);
            this.tblfilter.TabIndex = 1;
            this.tblfilter.Paint += new System.Windows.Forms.PaintEventHandler(this.tblfilter_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(4, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(439, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(765, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(320, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Stock status";
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Location = new System.Drawing.Point(4, 42);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(428, 22);
            this.textBox1.TabIndex = 3;
            // 
            // comboBox1
            // 
            this.comboBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(439, 42);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(319, 24);
            this.comboBox1.TabIndex = 4;
            // 
            // comboBox2
            // 
            this.comboBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(765, 42);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(320, 24);
            this.comboBox2.TabIndex = 5;
            // 
            // pnlgrid
            // 
            this.pnlgrid.BackColor = System.Drawing.Color.White;
            this.pnlgrid.Controls.Add(this.dgvProducts);
            this.pnlgrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlgrid.Location = new System.Drawing.Point(15, 153);
            this.pnlgrid.Name = "pnlgrid";
            this.pnlgrid.Padding = new System.Windows.Forms.Padding(12);
            this.pnlgrid.Size = new System.Drawing.Size(1089, 359);
            this.pnlgrid.TabIndex = 2;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Colid,
            this.Colname,
            this.Colcategory,
            this.Colprice,
            this.Colstock,
            this.Colstatus});
            this.dgvProducts.Location = new System.Drawing.Point(-3, 0);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.Size = new System.Drawing.Size(1092, 359);
            this.dgvProducts.TabIndex = 0;
            // 
            // Colid
            // 
            this.Colid.HeaderText = "ID";
            this.Colid.MinimumWidth = 6;
            this.Colid.Name = "Colid";
            this.Colid.ReadOnly = true;
            // 
            // Colname
            // 
            this.Colname.HeaderText = "Name";
            this.Colname.MinimumWidth = 6;
            this.Colname.Name = "Colname";
            this.Colname.ReadOnly = true;
            // 
            // Colcategory
            // 
            this.Colcategory.HeaderText = "Category";
            this.Colcategory.MinimumWidth = 6;
            this.Colcategory.Name = "Colcategory";
            this.Colcategory.ReadOnly = true;
            // 
            // Colprice
            // 
            this.Colprice.HeaderText = "Price";
            this.Colprice.MinimumWidth = 6;
            this.Colprice.Name = "Colprice";
            this.Colprice.ReadOnly = true;
            // 
            // Colstock
            // 
            this.Colstock.HeaderText = "Stock";
            this.Colstock.MinimumWidth = 6;
            this.Colstock.Name = "Colstock";
            this.Colstock.ReadOnly = true;
            // 
            // Colstatus
            // 
            this.Colstatus.HeaderText = "Status";
            this.Colstatus.MinimumWidth = 6;
            this.Colstatus.Name = "Colstatus";
            this.Colstatus.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Productview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnltable);
            this.Name = "Productview";
            this.Size = new System.Drawing.Size(1119, 525);
            this.pnltable.ResumeLayout(false);
            this.pnltable.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tblfilter.ResumeLayout(false);
            this.tblfilter.PerformLayout();
            this.pnlgrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel pnltable;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbview;
        private System.Windows.Forms.ToolStripButton tsbdel;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbrefresh;
        private System.Windows.Forms.TableLayoutPanel tblfilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlgrid;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colcategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colprice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colstock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colstatus;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}
