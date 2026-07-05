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
            this.PatientSelect = new System.Windows.Forms.Button();
            this.SessionTime = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.SessionDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.UpdateSessionBtn = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.Therapy = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.PatientName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // PatientSelect
            // 
            this.PatientSelect.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientSelect.Location = new System.Drawing.Point(39, 206);
            this.PatientSelect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PatientSelect.Name = "PatientSelect";
            this.PatientSelect.Size = new System.Drawing.Size(184, 33);
            this.PatientSelect.TabIndex = 39;
            this.PatientSelect.Text = "Select Patient";
            this.PatientSelect.UseVisualStyleBackColor = true;
            this.PatientSelect.Click += new System.EventHandler(this.PatientSelect_Click);
            // 
            // SessionTime
            // 
            this.SessionTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SessionTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.SessionTime.Location = new System.Drawing.Point(137, 486);
            this.SessionTime.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SessionTime.Name = "SessionTime";
            this.SessionTime.ShowUpDown = true;
            this.SessionTime.Size = new System.Drawing.Size(161, 30);
            this.SessionTime.TabIndex = 38;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label4.Location = new System.Drawing.Point(32, 481);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 37);
            this.label4.TabIndex = 37;
            this.label4.Text = "Time :";
            // 
            // SessionDate
            // 
            this.SessionDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SessionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.SessionDate.Location = new System.Drawing.Point(135, 402);
            this.SessionDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SessionDate.Name = "SessionDate";
            this.SessionDate.Size = new System.Drawing.Size(161, 30);
            this.SessionDate.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label2.Location = new System.Drawing.Point(32, 398);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 37);
            this.label2.TabIndex = 35;
            this.label2.Text = "Date :";
            // 
            // UpdateSessionBtn
            // 
            this.UpdateSessionBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateSessionBtn.Location = new System.Drawing.Point(281, 567);
            this.UpdateSessionBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UpdateSessionBtn.Name = "UpdateSessionBtn";
            this.UpdateSessionBtn.Size = new System.Drawing.Size(184, 50);
            this.UpdateSessionBtn.TabIndex = 34;
            this.UpdateSessionBtn.Text = "Update";
            this.UpdateSessionBtn.UseVisualStyleBackColor = true;
            this.UpdateSessionBtn.Click += new System.EventHandler(this.UpdateSessionBtn_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(29, 34);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(402, 46);
            this.label6.TabIndex = 33;
            this.label6.Text = "Update Therapy Session";
            // 
            // Therapy
            // 
            this.Therapy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Therapy.FormattingEnabled = true;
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
            this.Therapy.Location = new System.Drawing.Point(39, 319);
            this.Therapy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Therapy.Name = "Therapy";
            this.Therapy.Size = new System.Drawing.Size(425, 36);
            this.Therapy.TabIndex = 32;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label3.Location = new System.Drawing.Point(32, 267);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(195, 37);
            this.label3.TabIndex = 31;
            this.label3.Text = "Therapy Type :";
            // 
            // PatientName
            // 
            this.PatientName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientName.Location = new System.Drawing.Point(39, 167);
            this.PatientName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PatientName.Multiline = true;
            this.PatientName.Name = "PatientName";
            this.PatientName.ReadOnly = true;
            this.PatientName.Size = new System.Drawing.Size(425, 30);
            this.PatientName.TabIndex = 30;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label1.Location = new System.Drawing.Point(32, 127);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 37);
            this.label1.TabIndex = 29;
            this.label1.Text = "Patient Name : ";
            // 
            // UpdateSession
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 651);
            this.Controls.Add(this.PatientSelect);
            this.Controls.Add(this.SessionTime);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SessionDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.UpdateSessionBtn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Therapy);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.PatientName);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UpdateSession";
            this.Text = "UpdateSession";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button PatientSelect;
        private System.Windows.Forms.DateTimePicker SessionTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker SessionDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button UpdateSessionBtn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox Therapy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox PatientName;
        private System.Windows.Forms.Label label1;
    }
}