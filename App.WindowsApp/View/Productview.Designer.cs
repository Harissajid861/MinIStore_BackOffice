namespace App.WindowsApp.Views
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productview));
            pnltable = new TableLayoutPanel();
            toolStrip1 = new ToolStrip();
            tsbEdit = new ToolStripButton();
            tsbAdd = new ToolStripButton();
            tsbview = new ToolStripButton();
            tsbdel = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tsbrefresh = new ToolStripButton();
            tblfilter = new TableLayoutPanel();
            txtSearch = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbSearch = new TextBox();
            cmbCategory = new ComboBox();
            cmbStockStatus = new ComboBox();
            pnlgrid = new Panel();
            dgvProducts = new DataGridView();
            Colid = new DataGridViewTextBoxColumn();
            Colname = new DataGridViewTextBoxColumn();
            Colcategory = new DataGridViewTextBoxColumn();
            Colprice = new DataGridViewTextBoxColumn();
            Colstock = new DataGridViewTextBoxColumn();
            Colstatus = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            colorDialog1 = new ColorDialog();
            pnltable.SuspendLayout();
            toolStrip1.SuspendLayout();
            tblfilter.SuspendLayout();
            pnlgrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // pnltable
            // 
            pnltable.ColumnCount = 1;
            pnltable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnltable.Controls.Add(toolStrip1, 0, 0);
            pnltable.Controls.Add(tblfilter, 0, 1);
            pnltable.Controls.Add(pnlgrid, 0, 2);
            pnltable.Dock = DockStyle.Fill;
            pnltable.Location = new Point(0, 0);
            pnltable.Margin = new Padding(3, 4, 3, 4);
            pnltable.Name = "pnltable";
            pnltable.Padding = new Padding(12);
            pnltable.RowCount = 3;
            pnltable.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            pnltable.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            pnltable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnltable.Size = new Size(1119, 656);
            pnltable.TabIndex = 0;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbEdit, tsbAdd, tsbview, tsbdel, toolStripSeparator1, tsbrefresh });
            toolStrip1.Location = new Point(12, 12);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1095, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            toolStrip1.ItemClicked += toolStrip1_ItemClicked;
            // 
            // tsbEdit
            // 
            tsbEdit.Image = (Image)resources.GetObject("tsbEdit.Image");
            tsbEdit.ImageTransparentColor = Color.Magenta;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Size = new Size(59, 24);
            tsbEdit.Text = "Edit";
            tsbEdit.Click += tsbEdit_Click;
            // 
            // tsbAdd
            // 
            tsbAdd.Image = (Image)resources.GetObject("tsbAdd.Image");
            tsbAdd.ImageTransparentColor = Color.Magenta;
            tsbAdd.Name = "tsbAdd";
            tsbAdd.Size = new Size(61, 24);
            tsbAdd.Text = "Add";
            tsbAdd.Click += tsbAdd_Click;
            // 
            // tsbview
            // 
            tsbview.Image = (Image)resources.GetObject("tsbview.Image");
            tsbview.ImageTransparentColor = Color.Magenta;
            tsbview.Name = "tsbview";
            tsbview.Size = new Size(65, 24);
            this.tsbview.Click += new System.EventHandler(this.tsbView_Click);
            tsbview.Text = "View";
            tsbview.Click += tsbView_Click;
            // 
            // tsbdel
            // 
            tsbdel.Image = (Image)resources.GetObject("tsbdel.Image");
            tsbdel.ImageTransparentColor = Color.Magenta;
            tsbdel.Name = "tsbdel";
            tsbdel.Size = new Size(77, 24);
            this.tsbdel.Click += new System.EventHandler(this.tsbdel_Click);
            tsbdel.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            // 
            // tsbrefresh
            // 
            tsbrefresh.Image = (Image)resources.GetObject("tsbrefresh.Image");
            tsbrefresh.ImageTransparentColor = Color.Magenta;
            tsbrefresh.Name = "tsbrefresh";
            tsbrefresh.Size = new Size(82, 24);
            this.tsbrefresh.Click += new System.EventHandler(this.tsbrefresh_Click);
            tsbrefresh.Text = "Refresh";
            // 
            // tblfilter
            // 
            tblfilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblfilter.BackColor = Color.White;
            tblfilter.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tblfilter.ColumnCount = 3;
            tblfilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblfilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblfilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblfilter.Controls.Add(txtSearch, 0, 0);
            tblfilter.Controls.Add(label2, 1, 0);
            tblfilter.Controls.Add(label3, 2, 0);
            tblfilter.Controls.Add(cmbSearch, 0, 1);
            tblfilter.Controls.Add(cmbCategory, 1, 1);
            tblfilter.Controls.Add(cmbStockStatus, 2, 1);
            tblfilter.Dock = DockStyle.Fill;
            tblfilter.Location = new Point(15, 86);
            tblfilter.Margin = new Padding(3, 4, 3, 4);
            tblfilter.Name = "tblfilter";
            tblfilter.RowCount = 2;
            tblfilter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblfilter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblfilter.Size = new Size(1089, 97);
            tblfilter.TabIndex = 1;
            tblfilter.Paint += tblfilter_Paint;
            // 
            // txtSearch
            // 
            txtSearch.AutoSize = true;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(4, 1);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(428, 47);
            txtSearch.TabIndex = 0;
            txtSearch.Text = "Search";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(439, 1);
            label2.Name = "label2";
            label2.Size = new Size(319, 47);
            label2.TabIndex = 1;
            label2.Text = "Category";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(765, 1);
            label3.Name = "label3";
            label3.Size = new Size(320, 47);
            label3.TabIndex = 2;
            label3.Text = "Stock status";
            // 
            // cmbSearch
            // 
            cmbSearch.Dock = DockStyle.Fill;
            cmbSearch.Location = new Point(4, 53);
            cmbSearch.Margin = new Padding(3, 4, 3, 4);
            cmbSearch.Name = "cmbSearch";
            cmbSearch.Size = new Size(428, 27);
            cmbSearch.TabIndex = 3;
            cmbSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(439, 53);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(319, 28);
            cmbCategory.TabIndex = 4;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // cmbStockStatus
            // 
            cmbStockStatus.Dock = DockStyle.Fill;
            cmbStockStatus.FormattingEnabled = true;
            cmbStockStatus.Location = new Point(765, 53);
            cmbStockStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStockStatus.Name = "cmbStockStatus";
            cmbStockStatus.Size = new Size(320, 28);
            cmbStockStatus.TabIndex = 5;
            cmbStockStatus.SelectedIndexChanged += cmbStockStatus_SelectedIndexChanged;
            // 
            // pnlgrid
            // 
            pnlgrid.BackColor = Color.White;
            pnlgrid.Controls.Add(dgvProducts);
            pnlgrid.Dock = DockStyle.Fill;
            pnlgrid.Location = new Point(15, 191);
            pnlgrid.Margin = new Padding(3, 4, 3, 4);
            pnlgrid.Name = "pnlgrid";
            pnlgrid.Padding = new Padding(12, 15, 12, 15);
            pnlgrid.Size = new Size(1089, 449);
            pnlgrid.TabIndex = 2;
            // 
            // dgvProducts
            // 
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { Colid, Colname, Colcategory, Colprice, Colstock, Colstatus });
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(12, 15);
            dgvProducts.Margin = new Padding(3, 4, 3, 4);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.RowTemplate.Height = 24;
            dgvProducts.Size = new Size(1065, 419);
            dgvProducts.TabIndex = 0;
            // 
            // Colid
            // 
            Colid.HeaderText = "ID";
            Colid.MinimumWidth = 6;
            Colid.Name = "Colid";
            Colid.ReadOnly = true;
            // 
            // Colname
            // 
            Colname.HeaderText = "Name";
            Colname.MinimumWidth = 6;
            Colname.Name = "Colname";
            Colname.ReadOnly = true;
            // 
            // Colcategory
            // 
            Colcategory.HeaderText = "Category";
            Colcategory.MinimumWidth = 6;
            Colcategory.Name = "Colcategory";
            Colcategory.ReadOnly = true;
            // 
            // Colprice
            // 
            Colprice.HeaderText = "Price";
            Colprice.MinimumWidth = 6;
            Colprice.Name = "Colprice";
            Colprice.ReadOnly = true;
            // 
            // Colstock
            // 
            Colstock.HeaderText = "Stock";
            Colstock.MinimumWidth = 6;
            Colstock.Name = "Colstock";
            Colstock.ReadOnly = true;
            // 
            // Colstatus
            // 
            Colstatus.HeaderText = "Status";
            Colstatus.MinimumWidth = 6;
            Colstatus.Name = "Colstatus";
            Colstatus.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Productview
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnltable);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Productview";
            Size = new Size(1119, 656);
            Load += ProductsView_Load;
            pnltable.ResumeLayout(false);
            pnltable.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            tblfilter.ResumeLayout(false);
            tblfilter.PerformLayout();
            pnlgrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);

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
        private System.Windows.Forms.Label txtSearch;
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
        private System.Windows.Forms.TextBox cmbSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.ComboBox cmbStockStatus;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}
