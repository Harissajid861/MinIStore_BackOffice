namespace App.WindowsApp.Views
{
    partial class CustomerForm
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
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            txtName = new Label();
            txtEmail = new Label();
            txtPhone = new Label();
            txtAddress = new Label();
            txtId = new Label();
            textBox1 = new TextBox();
            panel1 = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            tableLayoutPanel1.Controls.Add(textBox5, 1, 4);
            tableLayoutPanel1.Controls.Add(textBox4, 1, 3);
            tableLayoutPanel1.Controls.Add(textBox3, 1, 2);
            tableLayoutPanel1.Controls.Add(textBox2, 1, 1);
            tableLayoutPanel1.Controls.Add(txtName, 0, 0);
            tableLayoutPanel1.Controls.Add(txtEmail, 0, 1);
            tableLayoutPanel1.Controls.Add(txtPhone, 0, 2);
            tableLayoutPanel1.Controls.Add(txtAddress, 0, 3);
            tableLayoutPanel1.Controls.Add(txtId, 0, 4);
            tableLayoutPanel1.Controls.Add(textBox1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.Size = new Size(1377, 252);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // textBox5
            // 
            textBox5.Dock = DockStyle.Fill;
            textBox5.Location = new Point(209, 171);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(1165, 30);
            textBox5.TabIndex = 9;
            // 
            // textBox4
            // 
            textBox4.Dock = DockStyle.Fill;
            textBox4.Location = new Point(209, 127);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.ScrollBars = ScrollBars.Vertical;
            textBox4.Size = new Size(1165, 38);
            textBox4.TabIndex = 8;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Dock = DockStyle.Fill;
            textBox3.Location = new Point(209, 83);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(1165, 30);
            textBox3.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(209, 43);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(1165, 30);
            textBox2.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.AutoSize = true;
            txtName.Dock = DockStyle.Fill;
            txtName.Font = new Font("Segoe UI", 10.2F);
            txtName.Location = new Point(3, 0);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 40);
            txtName.TabIndex = 0;
            txtName.Text = "Name";
            // 
            // txtEmail
            // 
            txtEmail.AutoSize = true;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Font = new Font("Segoe UI", 10.2F);
            txtEmail.Location = new Point(3, 40);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 40);
            txtEmail.TabIndex = 1;
            txtEmail.Text = "Email";
            // 
            // txtPhone
            // 
            txtPhone.AutoSize = true;
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Font = new Font("Segoe UI", 10.2F);
            txtPhone.Location = new Point(3, 80);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(200, 44);
            txtPhone.TabIndex = 2;
            txtPhone.Text = "Phone";
            // 
            // txtAddress
            // 
            txtAddress.AutoSize = true;
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Font = new Font("Segoe UI", 10.2F);
            txtAddress.Location = new Point(3, 124);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 44);
            txtAddress.TabIndex = 3;
            txtAddress.Text = "Address";
            // 
            // txtId
            // 
            txtId.AutoSize = true;
            txtId.Dock = DockStyle.Fill;
            txtId.Font = new Font("Segoe UI", 10.2F);
            txtId.Location = new Point(3, 168);
            txtId.Name = "txtId";
            txtId.Size = new Size(200, 84);
            txtId.TabIndex = 4;
            txtId.Text = "Id";
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(209, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(1165, 30);
            textBox1.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnCancel);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 451);
            panel1.Name = "panel1";
            panel1.Size = new Size(1377, 141);
            panel1.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(1138, 67);
            btnSave.Margin = new Padding(9);
            btnSave.Name = "btnSave";
            btnSave.Padding = new Padding(3);
            btnSave.Size = new Size(106, 33);
            btnSave.TabIndex = 1;
            btnSave.Text = "save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(876, 67);
            btnCancel.Margin = new Padding(9);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(3);
            btnCancel.Size = new Size(106, 33);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1377, 592);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 10.2F);
            Name = "CustomerForm";
            Text = "CustomerForm";
            Load += CustomerForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label txtName;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label txtEmail;
        private Label txtPhone;
        private Label txtAddress;
        private Label txtId;
        private TextBox textBox1;
        private Panel panel1;
        private Button btnSave;
        private Button btnCancel;
    }
}