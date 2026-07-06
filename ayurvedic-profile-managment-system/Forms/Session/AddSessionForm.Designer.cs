namespace ayurvedic_profile_managment_system.Forms.Session
{
    partial class AddSessionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddSessionForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.PatientName = new Guna.UI2.WinForms.Guna2TextBox();
            this.Therapy = new Guna.UI2.WinForms.Guna2ComboBox();
            this.SessionDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.SessionTime = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.PatientSelect = new Guna.UI2.WinForms.Guna2Button();
            this.AddPatientBtn = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 168);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 23);
            this.label1.TabIndex = 12;
            this.label1.Text = "Patient Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 263);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 23);
            this.label3.TabIndex = 16;
            this.label3.Text = "Therapy Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(38, 363);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 23);
            this.label2.TabIndex = 24;
            this.label2.Text = "Session Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(279, 363);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 23);
            this.label4.TabIndex = 26;
            this.label4.Text = "Session Time";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(39, 79);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(186, 17);
            this.label7.TabIndex = 36;
            this.label7.Text = "Enter Therapy Session Details";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(66)))), ((int)(((byte)(36)))));
            this.label8.Location = new System.Drawing.Point(32, 31);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(343, 45);
            this.label8.TabIndex = 37;
            this.label8.Text = "Add Therapy Session";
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
            this.PatientName.Location = new System.Drawing.Point(36, 195);
            this.PatientName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PatientName.Name = "PatientName";
            this.PatientName.PlaceholderText = "Enter Patient Name";
            this.PatientName.SelectedText = "";
            this.PatientName.Size = new System.Drawing.Size(329, 40);
            this.PatientName.TabIndex = 38;
            this.PatientName.TextChanged += new System.EventHandler(this.PatientName_TextChanged);
            // 
            // Therapy
            // 
            this.Therapy.BackColor = System.Drawing.Color.Transparent;
            this.Therapy.BorderRadius = 8;
            this.Therapy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Therapy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Therapy.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Therapy.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.Therapy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Therapy.ForeColor = System.Drawing.Color.Black;
            this.Therapy.ItemHeight = 30;
            this.Therapy.Items.AddRange(new object[] {
            "Abhyanga",
            "Shirodhara",
            "Pinda Sweda",
            "Nasyam",
            "Vasti",
            "Kati Vasti",
            "Greeva Vasti",
            "Janu Vast",
            "Pizhichil",
            "Steam Therapy"});
            this.Therapy.Location = new System.Drawing.Point(36, 293);
            this.Therapy.Name = "Therapy";
            this.Therapy.Size = new System.Drawing.Size(329, 36);
            this.Therapy.TabIndex = 39;
            this.Therapy.Tag = "";
            this.Therapy.SelectedIndexChanged += new System.EventHandler(this.Therapy_SelectedIndexChanged);
            // 
            // SessionDate
            // 
            this.SessionDate.Animated = true;
            this.SessionDate.BackColor = System.Drawing.Color.Transparent;
            this.SessionDate.BorderRadius = 8;
            this.SessionDate.Checked = true;
            this.SessionDate.FillColor = System.Drawing.Color.White;
            this.SessionDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.SessionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.SessionDate.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.SessionDate.Location = new System.Drawing.Point(39, 389);
            this.SessionDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.SessionDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.SessionDate.Name = "SessionDate";
            this.SessionDate.Size = new System.Drawing.Size(200, 40);
            this.SessionDate.TabIndex = 40;
            this.SessionDate.Value = new System.DateTime(2026, 7, 3, 2, 30, 29, 965);
            // 
            // SessionTime
            // 
            this.SessionTime.Animated = true;
            this.SessionTime.BackColor = System.Drawing.Color.Transparent;
            this.SessionTime.BorderRadius = 8;
            this.SessionTime.Checked = true;
            this.SessionTime.FillColor = System.Drawing.Color.White;
            this.SessionTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.SessionTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.SessionTime.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.SessionTime.Location = new System.Drawing.Point(281, 389);
            this.SessionTime.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.SessionTime.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.SessionTime.Name = "SessionTime";
            this.SessionTime.Size = new System.Drawing.Size(200, 40);
            this.SessionTime.TabIndex = 41;
            this.SessionTime.Value = new System.DateTime(2026, 7, 3, 2, 30, 29, 965);
            // 
            // PatientSelect
            // 
            this.PatientSelect.Animated = true;
            this.PatientSelect.BackColor = System.Drawing.Color.Transparent;
            this.PatientSelect.BorderRadius = 8;
            this.PatientSelect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PatientSelect.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.PatientSelect.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.PatientSelect.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.PatientSelect.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.PatientSelect.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.PatientSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientSelect.ForeColor = System.Drawing.Color.White;
            this.PatientSelect.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(47)))));
            this.PatientSelect.ImageOffset = new System.Drawing.Point(-3, 0);
            this.PatientSelect.Location = new System.Drawing.Point(386, 195);
            this.PatientSelect.Margin = new System.Windows.Forms.Padding(4);
            this.PatientSelect.Name = "PatientSelect";
            this.PatientSelect.Size = new System.Drawing.Size(184, 40);
            this.PatientSelect.TabIndex = 42;
            this.PatientSelect.Text = "Select Patient";
            this.PatientSelect.Click += new System.EventHandler(this.PatientSelect_Click);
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
            this.AddPatientBtn.Image = global::ayurvedic_profile_managment_system.Properties.Resources.icons8_plus_96;
            this.AddPatientBtn.ImageOffset = new System.Drawing.Point(-4, 0);
            this.AddPatientBtn.Location = new System.Drawing.Point(373, 581);
            this.AddPatientBtn.Margin = new System.Windows.Forms.Padding(4);
            this.AddPatientBtn.Name = "AddPatientBtn";
            this.AddPatientBtn.Size = new System.Drawing.Size(197, 53);
            this.AddPatientBtn.TabIndex = 43;
            this.AddPatientBtn.Text = "Add Session";
            this.AddPatientBtn.Click += new System.EventHandler(this.AddPatientBtn_Click);
            // 
            // AddSessionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ayurvedic_profile_managment_system.Properties.Resources.ChatGPT_Image_Jul_5__2026__11_59_47_PM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(589, 647);
            this.Controls.Add(this.AddPatientBtn);
            this.Controls.Add(this.PatientSelect);
            this.Controls.Add(this.SessionTime);
            this.Controls.Add(this.SessionDate);
            this.Controls.Add(this.Therapy);
            this.Controls.Add(this.PatientName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "AddSessionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddSessionForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private Guna.UI2.WinForms.Guna2TextBox PatientName;
        private Guna.UI2.WinForms.Guna2ComboBox Therapy;
        private Guna.UI2.WinForms.Guna2DateTimePicker SessionDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker SessionTime;
        private Guna.UI2.WinForms.Guna2Button PatientSelect;
        private Guna.UI2.WinForms.Guna2Button AddPatientBtn;
    }
}