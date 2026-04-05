namespace App.Windows.Forms
{
    partial class MainForm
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
            pnlheader = new Panel();
            flpright = new FlowLayoutPanel();
            label1 = new Label();
            flpleft = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlSidebar = new Panel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            btndashbord = new Button();
            btnorders = new Button();
            btnproducts = new Button();
            btnlogs = new Button();
            btnsetting = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            pnlContainer = new Panel();
            btnCustomer = new Button();
            pnlheader.SuspendLayout();
            flpright.SuspendLayout();
            flpleft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            pnlSidebar.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlheader
            // 
            pnlheader.Controls.Add(flpright);
            pnlheader.Controls.Add(flpleft);
            pnlheader.Dock = DockStyle.Top;
            pnlheader.Location = new Point(0, 0);
            pnlheader.Margin = new Padding(3, 4, 3, 4);
            pnlheader.Name = "pnlheader";
            pnlheader.Size = new Size(1341, 125);
            pnlheader.TabIndex = 0;
            // 
            // flpright
            // 
            flpright.Controls.Add(label1);
            flpright.Dock = DockStyle.Right;
            flpright.Location = new Point(1141, 0);
            flpright.Margin = new Padding(3, 4, 3, 4);
            flpright.Name = "flpright";
            flpright.Size = new Size(200, 125);
            flpright.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 20);
            label1.Margin = new Padding(20, 20, 3, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 16);
            label1.TabIndex = 1;
            label1.Text = "Admin";
            // 
            // flpleft
            // 
            flpleft.Controls.Add(pictureBox2);
            flpleft.Controls.Add(flowLayoutPanel1);
            flpleft.Location = new Point(3, 4);
            flpleft.Margin = new Padding(3, 4, 3, 4);
            flpleft.Name = "flpleft";
            flpleft.Size = new Size(253, 125);
            flpleft.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(3, 4);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 62);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(3, 74);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(200, 0);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(flowLayoutPanel2);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 125);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(253, 704);
            pnlSidebar.TabIndex = 2;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(btndashbord);
            flowLayoutPanel2.Controls.Add(btnCustomer);
            flowLayoutPanel2.Controls.Add(btnorders);
            flowLayoutPanel2.Controls.Add(btnproducts);
            flowLayoutPanel2.Controls.Add(btnlogs);
            flowLayoutPanel2.Controls.Add(btnsetting);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Location = new Point(0, 0);
            flowLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(253, 704);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // btndashbord
            // 
            btndashbord.FlatAppearance.BorderSize = 0;
            btndashbord.FlatStyle = FlatStyle.Flat;
            btndashbord.ImageAlign = ContentAlignment.MiddleLeft;
            btndashbord.Location = new Point(3, 4);
            btndashbord.Margin = new Padding(3, 4, 3, 4);
            btndashbord.Name = "btndashbord";
            btndashbord.Size = new Size(194, 50);
            btndashbord.TabIndex = 0;
            btndashbord.Text = "Dashboard";
            btndashbord.UseVisualStyleBackColor = true;
            btndashbord.Click += btndashbord_Click;
            // 
            // btnorders
            // 
            btnorders.FlatAppearance.BorderSize = 0;
            btnorders.FlatStyle = FlatStyle.Flat;
            btnorders.ImageAlign = ContentAlignment.MiddleLeft;
            btnorders.Location = new Point(3, 116);
            btnorders.Margin = new Padding(3, 4, 3, 4);
            btnorders.Name = "btnorders";
            btnorders.Size = new Size(194, 46);
            btnorders.TabIndex = 1;
            btnorders.Text = "Orders";
            btnorders.UseVisualStyleBackColor = true;
            // 
            // btnproducts
            // 
            btnproducts.FlatAppearance.BorderSize = 0;
            btnproducts.FlatStyle = FlatStyle.Flat;
            btnproducts.ImageAlign = ContentAlignment.MiddleLeft;
            btnproducts.Location = new Point(3, 170);
            btnproducts.Margin = new Padding(3, 4, 3, 4);
            btnproducts.Name = "btnproducts";
            btnproducts.Size = new Size(197, 45);
            btnproducts.TabIndex = 2;
            btnproducts.Text = "Products";
            btnproducts.UseVisualStyleBackColor = true;
            btnproducts.Click += btnproducts_Click;
            // 
            // btnlogs
            // 
            btnlogs.FlatAppearance.BorderSize = 0;
            btnlogs.FlatStyle = FlatStyle.Flat;
            btnlogs.ImageAlign = ContentAlignment.MiddleLeft;
            btnlogs.Location = new Point(3, 223);
            btnlogs.Margin = new Padding(3, 4, 3, 4);
            btnlogs.Name = "btnlogs";
            btnlogs.Size = new Size(197, 65);
            btnlogs.TabIndex = 3;
            btnlogs.Text = "Logs";
            btnlogs.UseVisualStyleBackColor = true;
            // 
            // btnsetting
            // 
            btnsetting.FlatAppearance.BorderSize = 0;
            btnsetting.FlatStyle = FlatStyle.Flat;
            btnsetting.ImageAlign = ContentAlignment.MiddleLeft;
            btnsetting.Location = new Point(3, 296);
            btnsetting.Margin = new Padding(3, 4, 3, 4);
            btnsetting.Name = "btnsetting";
            btnsetting.Size = new Size(197, 54);
            btnsetting.TabIndex = 4;
            btnsetting.Text = "Setting";
            btnsetting.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 829);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1341, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(50, 20);
            toolStripStatusLabel1.Text = "Ready";
            // 
            // pnlContainer
            // 
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(253, 125);
            pnlContainer.Margin = new Padding(3, 4, 3, 4);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(1088, 704);
            pnlContainer.TabIndex = 4;
            pnlContainer.Click += btndashbord_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomer.Location = new Point(3, 62);
            btnCustomer.Margin = new Padding(3, 4, 3, 4);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(194, 46);
            btnCustomer.TabIndex = 5;
            btnCustomer.Text = "Customer";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1341, 855);
            Controls.Add(pnlContainer);
            Controls.Add(pnlSidebar);
            Controls.Add(statusStrip1);
            Controls.Add(pnlheader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Load += MainForm_Load;
            pnlheader.ResumeLayout(false);
            flpright.ResumeLayout(false);
            flpright.PerformLayout();
            flpleft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            pnlSidebar.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.FlowLayoutPanel flpright;
        private System.Windows.Forms.FlowLayoutPanel flpleft;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Button btndashbord;
        private System.Windows.Forms.Button btnorders;
        private System.Windows.Forms.Button btnproducts;
        private System.Windows.Forms.Button btnlogs;
        private System.Windows.Forms.Button btnsetting;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private Button btnCustomer;
    }
}
