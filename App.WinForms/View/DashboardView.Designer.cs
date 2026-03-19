namespace App.WinForms.View
{
    partial class DashboardView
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "NoteBook",
            "7"}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "MS_10",
            "Haris",
            "20000",
            "Pending"}, -1);
            this.tbldashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tblkpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRevenue = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.tblorders = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlsales = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlstock = new System.Windows.Forms.Panel();
            this.listViewstock = new System.Windows.Forms.ListView();
            this.Product = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Stock = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label4 = new System.Windows.Forms.Label();
            this.pnlorder = new System.Windows.Forms.Panel();
            this.listView1 = new System.Windows.Forms.ListView();
            this.orderid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.customer = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.total = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblorder = new System.Windows.Forms.Label();
            this.tbldashboard.SuspendLayout();
            this.tblkpi.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.tblorders.SuspendLayout();
            this.pnlsales.SuspendLayout();
            this.pnlstock.SuspendLayout();
            this.pnlorder.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbldashboard
            // 
            this.tbldashboard.ColumnCount = 1;
            this.tbldashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbldashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbldashboard.Controls.Add(this.tblkpi, 0, 0);
            this.tbldashboard.Controls.Add(this.pnlstock, 0, 1);
            this.tbldashboard.Controls.Add(this.pnlorder, 0, 2);
            this.tbldashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbldashboard.Location = new System.Drawing.Point(0, 0);
            this.tbldashboard.Name = "tbldashboard";
            this.tbldashboard.Padding = new System.Windows.Forms.Padding(16);
            this.tbldashboard.RowCount = 3;
            this.tbldashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tbldashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbldashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tbldashboard.Size = new System.Drawing.Size(997, 477);
            this.tbldashboard.TabIndex = 0;
            // 
            // tblkpi
            // 
            this.tblkpi.ColumnCount = 3;
            this.tblkpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tblkpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tblkpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tblkpi.Controls.Add(this.pnlRevenue, 2, 0);
            this.tblkpi.Controls.Add(this.tblorders, 1, 0);
            this.tblkpi.Controls.Add(this.pnlsales, 0, 0);
            this.tblkpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblkpi.Location = new System.Drawing.Point(19, 19);
            this.tblkpi.Name = "tblkpi";
            this.tblkpi.RowCount = 1;
            this.tblkpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblkpi.Size = new System.Drawing.Size(959, 114);
            this.tblkpi.TabIndex = 0;
            // 
            // pnlRevenue
            // 
            this.pnlRevenue.BackColor = System.Drawing.Color.White;
            this.pnlRevenue.ColumnCount = 1;
            this.pnlRevenue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlRevenue.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlRevenue.Controls.Add(this.label3, 0, 0);
            this.pnlRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRevenue.Location = new System.Drawing.Point(635, 3);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.RowCount = 1;
            this.pnlRevenue.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlRevenue.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlRevenue.Size = new System.Drawing.Size(321, 108);
            this.pnlRevenue.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "label3";
            // 
            // tblorders
            // 
            this.tblorders.BackColor = System.Drawing.Color.White;
            this.tblorders.ColumnCount = 1;
            this.tblorders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblorders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblorders.Controls.Add(this.label2, 0, 0);
            this.tblorders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblorders.Location = new System.Drawing.Point(319, 3);
            this.tblorders.Name = "tblorders";
            this.tblorders.RowCount = 1;
            this.tblorders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblorders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblorders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tblorders.Size = new System.Drawing.Size(310, 108);
            this.tblorders.TabIndex = 1;
            this.tblorders.Paint += new System.Windows.Forms.PaintEventHandler(this.tblorders_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "label2";
            // 
            // pnlsales
            // 
            this.pnlsales.BackColor = System.Drawing.Color.White;
            this.pnlsales.ColumnCount = 1;
            this.pnlsales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlsales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlsales.Controls.Add(this.label1, 0, 0);
            this.pnlsales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlsales.Location = new System.Drawing.Point(3, 3);
            this.pnlsales.Name = "pnlsales";
            this.pnlsales.RowCount = 1;
            this.pnlsales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlsales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlsales.Size = new System.Drawing.Size(310, 108);
            this.pnlsales.TabIndex = 2;
            this.pnlsales.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlsales_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // pnlstock
            // 
            this.pnlstock.Controls.Add(this.listViewstock);
            this.pnlstock.Controls.Add(this.label4);
            this.pnlstock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlstock.Location = new System.Drawing.Point(19, 139);
            this.pnlstock.Name = "pnlstock";
            this.pnlstock.Size = new System.Drawing.Size(959, 156);
            this.pnlstock.TabIndex = 1;
            // 
            // listViewstock
            // 
            this.listViewstock.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Product,
            this.Stock});
            this.listViewstock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewstock.FullRowSelect = true;
            this.listViewstock.GridLines = true;
            this.listViewstock.HideSelection = false;
            this.listViewstock.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.listViewstock.Location = new System.Drawing.Point(0, 16);
            this.listViewstock.Name = "listViewstock";
            this.listViewstock.Size = new System.Drawing.Size(959, 140);
            this.listViewstock.TabIndex = 1;
            this.listViewstock.UseCompatibleStateImageBehavior = false;
            this.listViewstock.View = System.Windows.Forms.View.Details;
            // 
            // Product
            // 
            this.Product.Text = "Product";
            this.Product.Width = 200;
            // 
            // Stock
            // 
            this.Stock.Text = "Stock";
            this.Stock.Width = 150;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Low Stock";
            // 
            // pnlorder
            // 
            this.pnlorder.Controls.Add(this.listView1);
            this.pnlorder.Controls.Add(this.lblorder);
            this.pnlorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlorder.Location = new System.Drawing.Point(19, 301);
            this.pnlorder.Name = "pnlorder";
            this.pnlorder.Size = new System.Drawing.Size(959, 157);
            this.pnlorder.TabIndex = 2;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.orderid,
            this.customer,
            this.total,
            this.status});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem2});
            this.listView1.Location = new System.Drawing.Point(0, 16);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(959, 141);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // orderid
            // 
            this.orderid.Text = "Order Id";
            this.orderid.Width = 100;
            // 
            // customer
            // 
            this.customer.Text = "Customer";
            this.customer.Width = 150;
            // 
            // total
            // 
            this.total.Text = "Total";
            this.total.Width = 100;
            // 
            // status
            // 
            this.status.Text = "Status";
            this.status.Width = 100;
            // 
            // lblorder
            // 
            this.lblorder.AutoSize = true;
            this.lblorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblorder.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblorder.Location = new System.Drawing.Point(0, 0);
            this.lblorder.Name = "lblorder";
            this.lblorder.Size = new System.Drawing.Size(107, 16);
            this.lblorder.TabIndex = 0;
            this.lblorder.Text = "Recent Orders";
            // 
            // DashboardView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbldashboard);
            this.Name = "DashboardView";
            this.Size = new System.Drawing.Size(997, 477);
            this.tbldashboard.ResumeLayout(false);
            this.tblkpi.ResumeLayout(false);
            this.pnlRevenue.ResumeLayout(false);
            this.pnlRevenue.PerformLayout();
            this.tblorders.ResumeLayout(false);
            this.tblorders.PerformLayout();
            this.pnlsales.ResumeLayout(false);
            this.pnlsales.PerformLayout();
            this.pnlstock.ResumeLayout(false);
            this.pnlstock.PerformLayout();
            this.pnlorder.ResumeLayout(false);
            this.pnlorder.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tbldashboard;
        private System.Windows.Forms.TableLayoutPanel tblkpi;
        private System.Windows.Forms.TableLayoutPanel pnlRevenue;
        private System.Windows.Forms.TableLayoutPanel tblorders;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel pnlsales;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlstock;
        private System.Windows.Forms.ListView listViewstock;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ColumnHeader Product;
        private System.Windows.Forms.ColumnHeader Stock;
        private System.Windows.Forms.Panel pnlorder;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader orderid;
        private System.Windows.Forms.Label lblorder;
        private System.Windows.Forms.ColumnHeader customer;
        private System.Windows.Forms.ColumnHeader total;
        private System.Windows.Forms.ColumnHeader status;
    }
}
