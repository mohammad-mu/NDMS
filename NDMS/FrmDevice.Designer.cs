namespace NDMS
{
    partial class FrmDevice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDevice));
            groupBox1 = new GroupBox();
            btnSave = new Button();
            txtIpMac = new TextBox();
            label5 = new Label();
            cmbStatus = new ComboBox();
            label4 = new Label();
            cmbType = new ComboBox();
            label3 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtIpMac);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cmbStatus);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbType);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(441, 118);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Edit Device";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(242, 80);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(182, 23);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Device";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtIpMac
            // 
            txtIpMac.Location = new Point(115, 80);
            txtIpMac.Name = "txtIpMac";
            txtIpMac.Size = new Size(96, 23);
            txtIpMac.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 83);
            label5.Name = "label5";
            label5.Size = new Size(103, 15);
            label5.TabIndex = 8;
            label5.Text = "IP / MAC Address:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Online", "Offline" });
            cmbStatus.Location = new Point(328, 54);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(96, 23);
            cmbStatus.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(242, 57);
            label4.Name = "label4";
            label4.Size = new Size(80, 15);
            label4.TabIndex = 6;
            label4.Text = "Device Status:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Router", "Switch", "PC" });
            cmbType.Location = new Point(328, 22);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(96, 23);
            cmbType.TabIndex = 5;
            cmbType.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(242, 25);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 4;
            label3.Text = "Device Type:";
            label3.Click += label3_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(115, 51);
            txtName.Name = "txtName";
            txtName.Size = new Size(96, 23);
            txtName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 54);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 2;
            label2.Text = "Device Name:";
            label2.Click += label2_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(115, 22);
            txtID.Name = "txtID";
            txtID.Size = new Size(96, 23);
            txtID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 25);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "Device ID:";
            label1.Click += label1_Click;
            // 
            // FrmDevice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(465, 142);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmDevice";
            Text = "NDMS - Device Information";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtID;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private ComboBox cmbType;
        private Label label3;
        private ComboBox cmbStatus;
        private Label label4;
        private TextBox txtIpMac;
        private Label label5;
        private Button btnSave;
    }
}