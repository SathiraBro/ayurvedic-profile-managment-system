namespace ayurvedic_profile_managment_system.Forms.Session
{
    partial class UpdateSession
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateSession));
            this.PatientSelect = new Guna.UI2.WinForms.Guna2Button();
            this.PatientName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Therapy = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SessionTime = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.SessionDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.UpdateSessionBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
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
            this.PatientSelect.Location = new System.Drawing.Point(386, 190);
            this.PatientSelect.Margin = new System.Windows.Forms.Padding(4);
            this.PatientSelect.Name = "PatientSelect";
            this.PatientSelect.Size = new System.Drawing.Size(184, 40);
            this.PatientSelect.TabIndex = 45;
            this.PatientSelect.Text = "Select Patient";
            this.PatientSelect.Click += new System.EventHandler(this.PatientSelect_Click);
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
            this.PatientName.Location = new System.Drawing.Point(36, 190);
            this.PatientName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.PatientName.Name = "PatientName";
            this.PatientName.PlaceholderText = "Enter Patient Name";
            this.PatientName.SelectedText = "";
            this.PatientName.Size = new System.Drawing.Size(329, 40);
            this.PatientName.TabIndex = 44;
            this.PatientName.TextChanged += new System.EventHandler(this.PatientName_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 163);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 23);
            this.label5.TabIndex = 43;
            this.label5.Text = "Patient Name";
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
            this.Therapy.Location = new System.Drawing.Point(36, 288);
            this.Therapy.Name = "Therapy";
            this.Therapy.Size = new System.Drawing.Size(329, 36);
            this.Therapy.TabIndex = 47;
            this.Therapy.Tag = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 258);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 23);
            this.label1.TabIndex = 46;
            this.label1.Text = "Therapy Type";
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
            this.SessionTime.Location = new System.Drawing.Point(281, 384);
            this.SessionTime.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.SessionTime.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.SessionTime.Name = "SessionTime";
            this.SessionTime.Size = new System.Drawing.Size(200, 40);
            this.SessionTime.TabIndex = 51;
            this.SessionTime.Value = new System.DateTime(2026, 7, 3, 2, 30, 29, 965);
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
            this.SessionDate.Location = new System.Drawing.Point(39, 384);
            this.SessionDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.SessionDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.SessionDate.Name = "SessionDate";
            this.SessionDate.Size = new System.Drawing.Size(200, 40);
            this.SessionDate.TabIndex = 50;
            this.SessionDate.Value = new System.DateTime(2026, 7, 3, 2, 30, 29, 965);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(279, 358);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 23);
            this.label3.TabIndex = 49;
            this.label3.Text = "Session Time";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(38, 358);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 23);
            this.label7.TabIndex = 48;
            this.label7.Text = "Session Date";
            // 
            // UpdateSessionBtn
            // 
            this.UpdateSessionBtn.Animated = true;
            this.UpdateSessionBtn.BackColor = System.Drawing.Color.Transparent;
            this.UpdateSessionBtn.BorderRadius = 8;
            this.UpdateSessionBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UpdateSessionBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.UpdateSessionBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.UpdateSessionBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.UpdateSessionBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.UpdateSessionBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(36)))));
            this.UpdateSessionBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateSessionBtn.ForeColor = System.Drawing.Color.White;
            this.UpdateSessionBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(107)))), ((int)(((byte)(47)))));
            this.UpdateSessionBtn.Image = global::ayurvedic_profile_managment_system.Properties.Resources.icons8_save_1001;
            this.UpdateSessionBtn.ImageOffset = new System.Drawing.Point(-4, 0);
            this.UpdateSessionBtn.Location = new System.Drawing.Point(373, 581);
            this.UpdateSessionBtn.Margin = new System.Windows.Forms.Padding(4);
            this.UpdateSessionBtn.Name = "UpdateSessionBtn";
            this.UpdateSessionBtn.Size = new System.Drawing.Size(197, 53);
            this.UpdateSessionBtn.TabIndex = 52;
            this.UpdateSessionBtn.Text = "Update Session";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(42, 81);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 17);
            this.label2.TabIndex = 53;
            this.label2.Text = "Modify Therapy Session Details";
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
            this.label8.Size = new System.Drawing.Size(393, 45);
            this.label8.TabIndex = 54;
            this.label8.Text = "Update Therapy Session";
            // 
            // UpdateSession
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ayurvedic_profile_managment_system.Properties.Resources.ChatGPT_Image_Jul_5__2026__11_59_47_PM;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(589, 647);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.UpdateSessionBtn);
            this.Controls.Add(this.SessionTime);
            this.Controls.Add(this.SessionDate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Therapy);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PatientSelect);
            this.Controls.Add(this.PatientName);
            this.Controls.Add(this.label5);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UpdateSession";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdateSession";
            this.Load += new System.EventHandler(this.UpdateSession_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button PatientSelect;
        private Guna.UI2.WinForms.Guna2TextBox PatientName;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2ComboBox Therapy;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2DateTimePicker SessionTime;
        private Guna.UI2.WinForms.Guna2DateTimePicker SessionDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2Button UpdateSessionBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
    }
}