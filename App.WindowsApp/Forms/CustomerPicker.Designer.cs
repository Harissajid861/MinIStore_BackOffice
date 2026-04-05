namespace App.WindowsApp.Forms
{
    partial class CustomerPicker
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
            tblCustomerPicker = new TableLayoutPanel();
            flpSearchBar = new FlowLayoutPanel();
            lblSearchText = new Label();
            txtSearchQuery = new TextBox();
            flpButtons = new FlowLayoutPanel();
            btnSelect = new Button();
            btnCancel = new Button();
            lsCustomer = new ListBox();
            tblCustomerPicker.SuspendLayout();
            flpSearchBar.SuspendLayout();
            flpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // tblCustomerPicker
            // 
            tblCustomerPicker.ColumnCount = 1;
            tblCustomerPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblCustomerPicker.Controls.Add(flpSearchBar, 0, 0);
            tblCustomerPicker.Controls.Add(flpButtons, 0, 2);
            tblCustomerPicker.Controls.Add(lsCustomer, 0, 1);
            tblCustomerPicker.Dock = DockStyle.Fill;
            tblCustomerPicker.Font = new Font("Segoe UI", 10.2F);
            tblCustomerPicker.Location = new Point(0, 0);
            tblCustomerPicker.Name = "tblCustomerPicker";
            tblCustomerPicker.RowCount = 3;
            tblCustomerPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tblCustomerPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tblCustomerPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tblCustomerPicker.Size = new Size(825, 474);
            tblCustomerPicker.TabIndex = 0;
            tblCustomerPicker.Paint += tblCustomerPicker_Paint;
            // 
            // flpSearchBar
            // 
            flpSearchBar.BackColor = Color.White;
            flpSearchBar.Controls.Add(lblSearchText);
            flpSearchBar.Controls.Add(txtSearchQuery);
            flpSearchBar.Dock = DockStyle.Fill;
            flpSearchBar.Location = new Point(3, 3);
            flpSearchBar.Name = "flpSearchBar";
            flpSearchBar.Size = new Size(819, 41);
            flpSearchBar.TabIndex = 0;
            flpSearchBar.Paint += flpSearchBar_Paint;
            // 
            // lblSearchText
            // 
            lblSearchText.AutoSize = true;
            lblSearchText.Font = new Font("Segoe UI", 10.2F);
            lblSearchText.Location = new Point(3, 0);
            lblSearchText.Name = "lblSearchText";
            lblSearchText.Size = new Size(112, 23);
            lblSearchText.TabIndex = 0;
            lblSearchText.Text = "Search Query";
            // 
            // txtSearchQuery
            // 
            txtSearchQuery.Location = new Point(121, 3);
            txtSearchQuery.Name = "txtSearchQuery";
            txtSearchQuery.Size = new Size(414, 30);
            txtSearchQuery.TabIndex = 1;
            txtSearchQuery.TextChanged += txtSearchQuery_TextChanged;
            // 
            // flpButtons
            // 
            flpButtons.BackColor = Color.White;
            flpButtons.Controls.Add(btnSelect);
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Location = new Point(3, 429);
            flpButtons.Name = "flpButtons";
            flpButtons.Size = new Size(819, 42);
            flpButtons.TabIndex = 1;
            flpButtons.Paint += flpButtons_Paint;
            // 
            // btnSelect
            // 
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.Font = new Font("Segoe UI", 10.2F);
            btnSelect.Location = new Point(722, 3);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(94, 29);
            btnSelect.TabIndex = 0;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 10.2F);
            btnCancel.Location = new Point(622, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // lsCustomer
            // 
            lsCustomer.Dock = DockStyle.Fill;
            lsCustomer.FormattingEnabled = true;
            lsCustomer.Location = new Point(3, 50);
            lsCustomer.Name = "lsCustomer";
            lsCustomer.Size = new Size(819, 373);
            lsCustomer.TabIndex = 2;
            lsCustomer.SelectedIndexChanged += lsCustomer_SelectedIndexChanged;
            // 
            // CustomerPicker
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 474);
            Controls.Add(tblCustomerPicker);
            Name = "CustomerPicker";
            Text = "CustomerPicker";
            tblCustomerPicker.ResumeLayout(false);
            flpSearchBar.ResumeLayout(false);
            flpSearchBar.PerformLayout();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblCustomerPicker;
        private FlowLayoutPanel flpSearchBar;
        private FlowLayoutPanel flpButtons;
        private Label lblSearchText;
        private TextBox txtSearchQuery;
        private Button btnSelect;
        private Button btnCancel;
        private ListBox lsCustomer;
    }
}