namespace App.WindowsApp.View
{
    partial class CustomerView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerView));
            tableLayoutPanel1 = new TableLayoutPanel();
            toolStrip1 = new ToolStrip();
            tspAdd = new ToolStripButton();
            tspEdit = new ToolStripButton();
            tspView = new ToolStripButton();
            tspDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tspRefresh = new ToolStripButton();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblCount = new Label();
            dgvCustomer = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            ColName = new DataGridViewTextBoxColumn();
            ColPhone = new DataGridViewTextBoxColumn();
            ColEmail = new DataGridViewTextBoxColumn();
            Coladdress = new DataGridViewTextBoxColumn();
            tableLayoutPanel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(toolStrip1, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel1.Controls.Add(dgvCustomer, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.43299F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.247422F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 77.31959F));
            tableLayoutPanel1.Size = new Size(1201, 571);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.Fill;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tspAdd, tspEdit, tspView, tspDelete, toolStripSeparator1, tspRefresh });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1201, 82);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // tspAdd
            // 
            tspAdd.Image = (Image)resources.GetObject("tspAdd.Image");
            tspAdd.ImageTransparentColor = Color.Magenta;
            tspAdd.Name = "tspAdd";
            tspAdd.Size = new Size(61, 79);
            tspAdd.Text = "Add";
            tspAdd.Click += tsbAdd_Click;
            // 
            // tspEdit
            // 
            tspEdit.Image = (Image)resources.GetObject("tspEdit.Image");
            tspEdit.ImageTransparentColor = Color.Magenta;
            tspEdit.Name = "tspEdit";
            tspEdit.Size = new Size(59, 79);
            tspEdit.Text = "Edit";
            tspEdit.Click += tsbEdit_Click;
            // 
            // tspView
            // 
            tspView.Image = (Image)resources.GetObject("tspView.Image");
            tspView.ImageTransparentColor = Color.Magenta;
            tspView.Name = "tspView";
            tspView.Size = new Size(65, 79);
            tspView.Text = "View";
            tspView.Click += tsbView_Click;
            // 
            // tspDelete
            // 
            tspDelete.Image = (Image)resources.GetObject("tspDelete.Image");
            tspDelete.ImageTransparentColor = Color.Magenta;
            tspDelete.Name = "tspDelete";
            tspDelete.Size = new Size(77, 79);
            tspDelete.Text = "Delete";
            tspDelete.Click += tsbDelete_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 82);
            // 
            // tspRefresh
            // 
            tspRefresh.Image = (Image)resources.GetObject("tspRefresh.Image");
            tspRefresh.ImageTransparentColor = Color.Magenta;
            tspRefresh.Name = "tspRefresh";
            tspRefresh.Size = new Size(82, 79);
            tspRefresh.Text = "Refresh";
            tspRefresh.Click += tsbRefresh_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(lblSearch);
            flowLayoutPanel1.Controls.Add(txtSearch);
            flowLayoutPanel1.Controls.Add(lblCount);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 85);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1195, 41);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Dock = DockStyle.Fill;
            lblSearch.Location = new Point(3, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(53, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(62, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(872, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Dock = DockStyle.Fill;
            lblCount.Location = new Point(940, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(63, 20);
            lblCount.TabIndex = 2;
            lblCount.Text = "Count: 0";
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomer.BackgroundColor = Color.White;
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Columns.AddRange(new DataGridViewColumn[] { colID, ColName, ColPhone, ColEmail, Coladdress });
            dgvCustomer.Dock = DockStyle.Fill;
            dgvCustomer.Location = new Point(3, 132);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            dgvCustomer.RowHeadersVisible = false;
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomer.Size = new Size(1195, 436);
            dgvCustomer.TabIndex = 2;
            // 
            // colID
            // 
            colID.DataPropertyName = "Id";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // ColName
            // 
            ColName.DataPropertyName = "FullName";
            ColName.HeaderText = "FullName";
            ColName.MinimumWidth = 6;
            ColName.Name = "ColName";
            ColName.ReadOnly = true;
            // 
            // ColPhone
            // 
            ColPhone.DataPropertyName = "Phone";
            ColPhone.HeaderText = "Phone";
            ColPhone.MinimumWidth = 6;
            ColPhone.Name = "ColPhone";
            ColPhone.ReadOnly = true;
            // 
            // ColEmail
            // 
            ColEmail.DataPropertyName = "Email";
            ColEmail.HeaderText = "Email";
            ColEmail.MinimumWidth = 6;
            ColEmail.Name = "ColEmail";
            ColEmail.ReadOnly = true;
            // 
            // Coladdress
            // 
            Coladdress.DataPropertyName = "Address";
            Coladdress.HeaderText = "Address";
            Coladdress.MinimumWidth = 6;
            Coladdress.Name = "Coladdress";
            Coladdress.ReadOnly = true;
            // 
            // CustomerView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "CustomerView";
            Size = new Size(1201, 571);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ToolStrip toolStrip1;
        private ToolStripButton tspAdd;
        private ToolStripButton tspEdit;
        private ToolStripButton tspView;
        private ToolStripButton tspDelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tspRefresh;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblCount;
        private DataGridView dgvCustomer;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn ColPhone;
        private DataGridViewTextBoxColumn ColEmail;
        private DataGridViewTextBoxColumn Coladdress;
    }
}