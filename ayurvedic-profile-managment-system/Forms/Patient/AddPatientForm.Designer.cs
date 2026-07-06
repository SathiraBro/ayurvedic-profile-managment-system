namespace ayurvedic_profile_managment_system
{
    partial class AddPatientForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddPatientForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Age = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.PatientName = new Guna.UI2.WinForms.Guna2TextBox();
            this.PatientNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.Address = new Guna.UI2.WinForms.Guna2TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Gender = new Guna.UI2.WinForms.Guna2ComboBox();
            this.AddPatientBtn = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.Age)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 131);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Full Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(489, 129);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Age";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(489, 226);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Gender";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(38, 221);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Phone Number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(38, 313);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 23);
            this.label5.TabIndex = 8;
            this.label5.Text = "Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(66)))), ((int)(((byte)(36)))));
            this.label6.Location = new System.Drawing.Point(31, 26);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(281, 45);
            this.label6.TabIndex = 10;
            this.label6.Text = "Add New Patient";
            // 
            // Age
            // 
            this.Age.AccessibleDescription = "";
            this.Age.BackColor = System.Drawing.Color.Transparent;
            this.Age.BorderRadius = 8;
            this.Age.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Age.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Age.Location = new System.Drawing.Point(493, 158);
            this.Age.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Age.Name = "Age";
            this.Age.Size = new System.Drawing.Size(180, 40);
            this.Age.TabIndex = 12;
            this.Age.UpDownButtonFillColor = System.Drawing.Color.Transparent;
            // 
            // PatientName
            // 
            this.PatientName.Animated = true;
            this.PatientName.BackColor = System.Drawing.Color.Transparent;
            this.PatientName.BorderRadius = 8;
            this.PatientName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PatientName.DefaultText = "";
            this.PatientName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PatientName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PatientName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PatientName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PatientName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.PatientName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.PatientName.ForeColor = System.Drawing.Color.Black;
            this.PatientName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.PatientName.Location = new System.Drawing.Point(41, 158);
            this.PatientName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PatientName.Name = "PatientName";
            this.PatientName.PlaceholderText = "Enter Patient Name";
            this.PatientName.SelectedText = "";
            this.PatientName.Size = new System.Drawing.Size(375, 40);
            this.PatientName.TabIndex = 13;
            // 
            // PatientNumber
            // 
            this.PatientNumber.Animated = true;
            this.PatientNumber.BackColor = System.Drawing.Color.Transparent;
            this.PatientNumber.BorderRadius = 8;
            this.PatientNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PatientNumber.DefaultText = "";
            this.PatientNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PatientNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PatientNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PatientNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PatientNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.PatientNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.PatientNumber.ForeColor = System.Drawing.Color.Black;
            this.PatientNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.PatientNumber.Location = new System.Drawing.Point(41, 248);
            this.PatientNumber.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PatientNumber.Name = "PatientNumber";
            this.PatientNumber.PlaceholderText = "Enter Phone Number";
            this.PatientNumber.SelectedText = "";
            this.PatientNumber.Size = new System.Drawing.Size(375, 40);
            this.PatientNumber.TabIndex = 13;
            // 
            // Address
            // 
            this.Address.Animated = true;
            this.Address.BackColor = System.Drawing.Color.Transparent;
            this.Address.BorderRadius = 8;
            this.Address.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Address.DefaultText = "";
            this.Address.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Address.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Address.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Address.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Address.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Address.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Address.ForeColor = System.Drawing.Color.Black;
            this.Address.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Address.Location = new System.Drawing.Point(41, 340);
            this.Address.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Address.Name = "Address";
            this.Address.PlaceholderText = "Enter Address";
            this.Address.SelectedText = "";
            this.Address.Size = new System.Drawing.Size(375, 80);
            this.Address.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(36, 71);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(195, 17);
            this.label7.TabIndex = 10;
            this.label7.Text = "Enter the Patient Details Below";
            // 
            // Gender
            // 
            this.Gender.BackColor = System.Drawing.Color.Transparent;
            this.Gender.BorderRadius = 8;
            this.Gender.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Gender.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Gender.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Gender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Gender.ForeColor = System.Drawing.Color.Black;
            this.Gender.ItemHeight = 30;
            this.Gender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.Gender.Location = new System.Drawing.Point(493, 252);
            this.Gender.Name = "Gender";
            this.Gender.Size = new System.Drawing.Size(180, 36);
            this.Gender.TabIndex = 14;
            this.Gender.Tag = "";
            this.Gender.SelectedIndexChanged += new System.EventHandler(this.Gender_SelectedIndexChanged);
            // 
            // AddPatientBtn
            // 
            this.AddPatientBtn.Animated = true;
            this.AddPatientBtn.BackColor = System.Drawing.Color.Transparent;
            this.AddPatientBtn.BorderRadius = 8;
            this.AddPatientBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddPatientBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddPatientBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddPatientBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddPatientBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddPatientBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.AddPatientBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddPatientBtn.ForeColor = System.Drawing.Color.White;
            this.AddPatientBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(47)))));
            this.AddPatientBtn.Image = global::ayurvedic_profile_managment_system.Properties.Resources.icons8_save_100;
            this.AddPatientBtn.ImageOffset = new System.Drawing.Point(-3, 0);
            this.AddPatientBtn.Location = new System.Drawing.Point(720, 415);
            this.AddPatientBtn.Margin = new System.Windows.Forms.Padding(4);
            this.AddPatientBtn.Name = "AddPatientBtn";
            this.AddPatientBtn.Size = new System.Drawing.Size(197, 53);
            this.AddPatientBtn.TabIndex = 15;
            this.AddPatientBtn.Text = "Save Patient";
            this.AddPatientBtn.Click += new System.EventHandler(this.AddPatientBtn_Click);
            // 
            // AddPatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ayurvedic_profile_managment_system.Properties.Resources.ChatGPT_Image_Jul_5__2026__11_59_47_PM;
            this.ClientSize = new System.Drawing.Size(943, 493);
            this.Controls.Add(this.AddPatientBtn);
            this.Controls.Add(this.Gender);
            this.Controls.Add(this.Address);
            this.Controls.Add(this.PatientNumber);
            this.Controls.Add(this.PatientName);
            this.Controls.Add(this.Age);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "AddPatientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddPatientForm";
            ((System.ComponentModel.ISupportInitialize)(this.Age)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2NumericUpDown Age;
        private Guna.UI2.WinForms.Guna2TextBox PatientName;
        private Guna.UI2.WinForms.Guna2TextBox PatientNumber;
        private Guna.UI2.WinForms.Guna2TextBox Address;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox Gender;
        private Guna.UI2.WinForms.Guna2Button AddPatientBtn;
    }
}