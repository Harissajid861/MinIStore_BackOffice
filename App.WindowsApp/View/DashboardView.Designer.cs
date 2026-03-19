namespace App.WindowsApp.Views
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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "NoteBook", "7" }, -1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "MS_10", "Haris", "20000", "Pending" }, -1);
            tbldashboard = new TableLayoutPanel();
            tblkpi = new TableLayoutPanel();
            pnlRevenue = new TableLayoutPanel();
            label3 = new Label();
            tblorders = new TableLayoutPanel();
            label2 = new Label();
            pnlsales = new TableLayoutPanel();
            label1 = new Label();
            pnlstock = new Panel();
            listViewstock = new ListView();
            Product = new ColumnHeader();
            Stock = new ColumnHeader();
            label4 = new Label();
            pnlorder = new Panel();
            listView1 = new ListView();
            orderid = new ColumnHeader();
            customer = new ColumnHeader();
            total = new ColumnHeader();
            status = new ColumnHeader();
            lblorder = new Label();
            tbldashboard.SuspendLayout();
            tblkpi.SuspendLayout();
            pnlRevenue.SuspendLayout();
            tblorders.SuspendLayout();
            pnlsales.SuspendLayout();
            pnlstock.SuspendLayout();
            pnlorder.SuspendLayout();
            SuspendLayout();
            // 
            // tbldashboard
            // 
            tbldashboard.ColumnCount = 1;
            tbldashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbldashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tbldashboard.Controls.Add(tblkpi, 0, 0);
            tbldashboard.Controls.Add(pnlstock, 0, 1);
            tbldashboard.Controls.Add(pnlorder, 0, 2);
            tbldashboard.Dock = DockStyle.Fill;
            tbldashboard.Location = new Point(0, 0);
            tbldashboard.Margin = new Padding(3, 4, 3, 4);
            tbldashboard.Name = "tbldashboard";
            tbldashboard.Padding = new Padding(16, 20, 16, 20);
            tbldashboard.RowCount = 3;
            tbldashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tbldashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbldashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbldashboard.Size = new Size(997, 596);
            tbldashboard.TabIndex = 0;
            // 
            // tblkpi
            // 
            tblkpi.ColumnCount = 3;
            tblkpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblkpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblkpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tblkpi.Controls.Add(pnlRevenue, 2, 0);
            tblkpi.Controls.Add(tblorders, 1, 0);
            tblkpi.Controls.Add(pnlsales, 0, 0);
            tblkpi.Dock = DockStyle.Fill;
            tblkpi.Location = new Point(19, 24);
            tblkpi.Margin = new Padding(3, 4, 3, 4);
            tblkpi.Name = "tblkpi";
            tblkpi.RowCount = 1;
            tblkpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblkpi.Size = new Size(959, 142);
            tblkpi.TabIndex = 0;
            // 
            // pnlRevenue
            // 
            pnlRevenue.BackColor = Color.White;
            pnlRevenue.ColumnCount = 1;
            pnlRevenue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlRevenue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlRevenue.Controls.Add(label3, 0, 0);
            pnlRevenue.Dock = DockStyle.Fill;
            pnlRevenue.Location = new Point(635, 4);
            pnlRevenue.Margin = new Padding(3, 4, 3, 4);
            pnlRevenue.Name = "pnlRevenue";
            pnlRevenue.RowCount = 1;
            pnlRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRevenue.Size = new Size(321, 134);
            pnlRevenue.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 0;
            label3.Text = "label3";
            // 
            // tblorders
            // 
            tblorders.BackColor = Color.White;
            tblorders.ColumnCount = 1;
            tblorders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblorders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblorders.Controls.Add(label2, 0, 0);
            tblorders.Dock = DockStyle.Fill;
            tblorders.Location = new Point(319, 4);
            tblorders.Margin = new Padding(3, 4, 3, 4);
            tblorders.Name = "tblorders";
            tblorders.RowCount = 1;
            tblorders.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblorders.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblorders.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            tblorders.Size = new Size(310, 134);
            tblorders.TabIndex = 1;
            tblorders.Paint += tblorders_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 0;
            label2.Text = "label2";
            // 
            // pnlsales
            // 
            pnlsales.BackColor = Color.White;
            pnlsales.ColumnCount = 1;
            pnlsales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlsales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlsales.Controls.Add(label1, 0, 0);
            pnlsales.Dock = DockStyle.Fill;
            pnlsales.Location = new Point(3, 4);
            pnlsales.Margin = new Padding(3, 4, 3, 4);
            pnlsales.Name = "pnlsales";
            pnlsales.RowCount = 1;
            pnlsales.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlsales.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlsales.Size = new Size(310, 134);
            pnlsales.TabIndex = 2;
            pnlsales.Paint += pnlsales_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // pnlstock
            // 
            pnlstock.Controls.Add(listViewstock);
            pnlstock.Controls.Add(label4);
            pnlstock.Dock = DockStyle.Fill;
            pnlstock.Location = new Point(19, 174);
            pnlstock.Margin = new Padding(3, 4, 3, 4);
            pnlstock.Name = "pnlstock";
            pnlstock.Size = new Size(959, 195);
            pnlstock.TabIndex = 1;
            // 
            // listViewstock
            // 
            listViewstock.Columns.AddRange(new ColumnHeader[] { Product, Stock });
            listViewstock.Dock = DockStyle.Fill;
            listViewstock.FullRowSelect = true;
            listViewstock.GridLines = true;
            listViewstock.Items.AddRange(new ListViewItem[] { listViewItem1 });
            listViewstock.Location = new Point(0, 16);
            listViewstock.Margin = new Padding(3, 4, 3, 4);
            listViewstock.Name = "listViewstock";
            listViewstock.Size = new Size(959, 179);
            listViewstock.TabIndex = 1;
            listViewstock.UseCompatibleStateImageBehavior = false;
            listViewstock.View = System.Windows.Forms.View.Details;
            // 
            // Product
            // 
            Product.Text = "Product";
            Product.Width = 200;
            // 
            // Stock
            // 
            Stock.Text = "Stock";
            Stock.Width = 150;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(77, 16);
            label4.TabIndex = 0;
            label4.Text = "Low Stock";
            // 
            // pnlorder
            // 
            pnlorder.Controls.Add(listView1);
            pnlorder.Controls.Add(lblorder);
            pnlorder.Dock = DockStyle.Fill;
            pnlorder.Location = new Point(19, 377);
            pnlorder.Margin = new Padding(3, 4, 3, 4);
            pnlorder.Name = "pnlorder";
            pnlorder.Size = new Size(959, 195);
            pnlorder.TabIndex = 2;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { orderid, customer, total, status });
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Items.AddRange(new ListViewItem[] { listViewItem2 });
            listView1.Location = new Point(0, 16);
            listView1.Margin = new Padding(3, 4, 3, 4);
            listView1.Name = "listView1";
            listView1.Size = new Size(959, 179);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = System.Windows.Forms.View.Details;
            // 
            // orderid
            // 
            orderid.Text = "Order Id";
            orderid.Width = 100;
            // 
            // customer
            // 
            customer.Text = "Customer";
            customer.Width = 150;
            // 
            // total
            // 
            total.Text = "Total";
            total.Width = 100;
            // 
            // status
            // 
            status.Text = "Status";
            status.Width = 100;
            // 
            // lblorder
            // 
            lblorder.AutoSize = true;
            lblorder.Dock = DockStyle.Top;
            lblorder.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblorder.Location = new Point(0, 0);
            lblorder.Name = "lblorder";
            lblorder.Size = new Size(107, 16);
            lblorder.TabIndex = 0;
            lblorder.Text = "Recent Orders";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbldashboard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboardView";
            Size = new Size(997, 596);
            tbldashboard.ResumeLayout(false);
            tblkpi.ResumeLayout(false);
            pnlRevenue.ResumeLayout(false);
            pnlRevenue.PerformLayout();
            tblorders.ResumeLayout(false);
            tblorders.PerformLayout();
            pnlsales.ResumeLayout(false);
            pnlsales.PerformLayout();
            pnlstock.ResumeLayout(false);
            pnlstock.PerformLayout();
            pnlorder.ResumeLayout(false);
            pnlorder.PerformLayout();
            ResumeLayout(false);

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
