namespace App.WindowsApp.Forms
{
    partial class ProductForm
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
        private void InitializeComponent()  // ✅ FIXED: Removed invalid 'void v' parameter
        {
            pnlContainer = new Panel();
            pnltoolstrip = new Panel();
            btncancel = new Button();
            btnsave = new Button();
            pnlform = new Panel();
            tblform = new TableLayoutPanel();
            tblprice = new Label();
            tblstock = new Label();
            tblStatus = new Label();
            tblid = new Label();
            tblcategory = new Label();
            cmbcategory = new ComboBox();
            txtname = new TextBox();
            nudprice = new NumericUpDown();
            nudstock = new NumericUpDown();
            cmbstatus = new ComboBox();
            txtid = new TextBox();
            tblname = new Label();
            pnlContainer.SuspendLayout();
            pnltoolstrip.SuspendLayout();
            pnlform.SuspendLayout();
            tblform.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudprice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudstock).BeginInit();
            SuspendLayout();
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.White;
            pnlContainer.Controls.Add(pnltoolstrip);
            pnlContainer.Controls.Add(pnlform);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 0);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(1099, 559);
            pnlContainer.TabIndex = 0;
            pnlContainer.Paint += pnlContainer_Paint;
            // 
            // pnltoolstrip
            // 
            pnltoolstrip.Controls.Add(btncancel);
            pnltoolstrip.Controls.Add(btnsave);
            pnltoolstrip.Dock = DockStyle.Bottom;
            pnltoolstrip.Location = new Point(0, 447);
            pnltoolstrip.Name = "pnltoolstrip";
            pnltoolstrip.Size = new Size(1099, 112);
            pnltoolstrip.TabIndex = 0;
            // 
            // btncancel
            // 
            btncancel.AutoSize = true;
            btncancel.BackColor = Color.White;
            btncancel.ImageAlign = ContentAlignment.MiddleLeft;
            btncancel.Location = new Point(646, 40);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(94, 36);
            btncancel.TabIndex = 1;
            btncancel.Text = "Cancel";
            btncancel.TextAlign = ContentAlignment.MiddleRight;
            btncancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btncancel.UseVisualStyleBackColor = false;
            btncancel.Click += btncancel_Click;
            // 
            // btnsave
            // 
            btnsave.AutoSize = true;
            btnsave.BackColor = Color.White;
            btnsave.ImageAlign = ContentAlignment.MiddleLeft;
            btnsave.Location = new Point(855, 40);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(94, 36);
            btnsave.TabIndex = 1;
            btnsave.Text = "Save";
            btnsave.TextAlign = ContentAlignment.MiddleRight;
            btnsave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnSave_Click;
            // 
            // pnlform
            // 
            pnlform.Controls.Add(tblform);
            pnlform.Dock = DockStyle.Top;
            pnlform.Location = new Point(0, 0);
            pnlform.Name = "pnlform";
            pnlform.Size = new Size(1099, 235);
            pnlform.TabIndex = 0;
            // 
            // tblform
            // 
            tblform.ColumnCount = 2;
            tblform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.78947F));
            tblform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.2105255F));
            tblform.Controls.Add(tblprice, 0, 2);
            tblform.Controls.Add(tblstock, 0, 3);
            tblform.Controls.Add(tblStatus, 0, 4);
            tblform.Controls.Add(tblid, 0, 5);
            tblform.Controls.Add(tblcategory, 0, 1);
            tblform.Controls.Add(cmbcategory, 1, 1);
            tblform.Controls.Add(txtname, 1, 0);
            tblform.Controls.Add(nudprice, 1, 2);
            tblform.Controls.Add(nudstock, 1, 3);
            tblform.Controls.Add(cmbstatus, 1, 4);
            tblform.Controls.Add(txtid, 1, 5);
            tblform.Controls.Add(tblname, 0, 0);
            tblform.Dock = DockStyle.Fill;
            tblform.Location = new Point(0, 0);
            tblform.Name = "tblform";
            tblform.RowCount = 6;
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblform.Size = new Size(1099, 235);
            tblform.TabIndex = 1;
            // 
            // tblprice
            // 
            tblprice.AutoSize = true;
            tblprice.Location = new Point(3, 78);
            tblprice.Name = "tblprice";
            tblprice.Padding = new Padding(10);
            tblprice.Size = new Size(61, 39);
            tblprice.TabIndex = 8;
            tblprice.Text = "Price";
            tblprice.Click += tblprice_Click;
            // 
            // tblstock
            // 
            tblstock.AutoSize = true;
            tblstock.Location = new Point(3, 117);
            tblstock.Name = "tblstock";
            tblstock.Padding = new Padding(10);
            tblstock.Size = new Size(65, 39);
            tblstock.TabIndex = 9;
            tblstock.Text = "Stock";
            // 
            // tblStatus
            // 
            tblStatus.AutoSize = true;
            tblStatus.Location = new Point(3, 156);
            tblStatus.Name = "tblStatus";
            tblStatus.Padding = new Padding(10);
            tblStatus.Size = new Size(69, 39);
            tblStatus.TabIndex = 10;
            tblStatus.Text = "Status";
            // 
            // tblid
            // 
            tblid.AutoSize = true;
            tblid.Location = new Point(3, 195);
            tblid.Name = "tblid";
            tblid.Padding = new Padding(10);
            tblid.Size = new Size(44, 40);
            tblid.TabIndex = 11;
            tblid.Text = "ID";
            // 
            // tblcategory
            // 
            tblcategory.AutoSize = true;
            tblcategory.Location = new Point(3, 39);
            tblcategory.Name = "tblcategory";
            tblcategory.Padding = new Padding(10);
            tblcategory.Size = new Size(89, 39);
            tblcategory.TabIndex = 7;
            tblcategory.Text = "Category";
            // 
            // cmbcategory
            // 
            cmbcategory.Dock = DockStyle.Fill;
            cmbcategory.FormattingEnabled = true;
            cmbcategory.Location = new Point(176, 42);
            cmbcategory.Name = "cmbcategory";
            cmbcategory.Size = new Size(920, 28);
            cmbcategory.TabIndex = 1;
            cmbcategory.SelectedIndexChanged += cmbcategory_SelectedIndexChanged;
            // 
            // txtname
            // 
            txtname.Dock = DockStyle.Fill;
            txtname.Location = new Point(176, 3);
            txtname.Name = "txtname";
            txtname.Size = new Size(920, 27);
            txtname.TabIndex = 0;
            // 
            // nudprice
            // 
            nudprice.Dock = DockStyle.Fill;
            nudprice.Location = new Point(176, 81);
            nudprice.Name = "nudprice";
            nudprice.Size = new Size(920, 27);
            nudprice.TabIndex = 2;
            // 
            // nudstock
            // 
            nudstock.Dock = DockStyle.Fill;
            nudstock.Location = new Point(176, 120);
            nudstock.Name = "nudstock";
            nudstock.Size = new Size(920, 27);
            nudstock.TabIndex = 3;
            // 
            // cmbstatus
            // 
            cmbstatus.Dock = DockStyle.Fill;
            cmbstatus.FormattingEnabled = true;
            cmbstatus.Location = new Point(176, 159);
            cmbstatus.Name = "cmbstatus";
            cmbstatus.Size = new Size(920, 28);
            cmbstatus.TabIndex = 4;
            // 
            // txtid
            // 
            txtid.BackColor = Color.WhiteSmoke;
            txtid.Dock = DockStyle.Fill;
            txtid.Location = new Point(176, 198);
            txtid.Name = "txtid";
            txtid.Size = new Size(920, 27);
            txtid.TabIndex = 5;
            // 
            // tblname
            // 
            tblname.AutoSize = true;
            tblname.Location = new Point(3, 0);
            tblname.Name = "tblname";
            tblname.Padding = new Padding(10);
            tblname.Size = new Size(69, 39);
            tblname.TabIndex = 6;
            tblname.Text = "Name";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1099, 559);
            Controls.Add(pnlContainer);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProductForm";
            FormClosing += ProductForm_FormClosing;
            Load += ProductForm_Load;
            pnlContainer.ResumeLayout(false);
            pnltoolstrip.ResumeLayout(false);
            pnltoolstrip.PerformLayout();
            pnlform.ResumeLayout(false);
            tblform.ResumeLayout(false);
            tblform.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudprice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudstock).EndInit();
            ResumeLayout(false);
        }

        private void tblprice_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel pnlContainer;
        private Panel pnlform;
        private TableLayoutPanel tblform;
        private Label tblname;
        private Label tblcategory;
        private Label tblprice;
        private Label tblstock;
        private Label tblStatus;
        private Label tblid;
        private ComboBox cmbcategory;
        private TextBox txtname;
        private NumericUpDown nudprice;
        private Panel pnltoolstrip;
        private NumericUpDown nudstock;
        private ComboBox cmbstatus;
        private TextBox txtid;
        private Button btncancel;
        private Button btnsave;
    }
}