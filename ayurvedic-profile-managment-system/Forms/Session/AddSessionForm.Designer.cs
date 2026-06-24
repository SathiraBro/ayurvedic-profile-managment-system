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
            this.AddPatientBtn = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.PatientName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Therapy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SessionDate = new System.Windows.Forms.DateTimePicker();
            this.SessionTime = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.PatientSelect = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // AddPatientBtn
            // 
            this.AddPatientBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddPatientBtn.Location = new System.Drawing.Point(211, 465);
            this.AddPatientBtn.Name = "AddPatientBtn";
            this.AddPatientBtn.Size = new System.Drawing.Size(138, 41);
            this.AddPatientBtn.TabIndex = 23;
            this.AddPatientBtn.Text = "Add";
            this.AddPatientBtn.UseVisualStyleBackColor = true;
            this.AddPatientBtn.Click += new System.EventHandler(this.AddPatientBtn_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(22, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(298, 37);
            this.label6.TabIndex = 22;
            this.label6.Text = "Therapy Session Form";
            // 
            // PatientName
            // 
            this.PatientName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientName.Location = new System.Drawing.Point(29, 140);
            this.PatientName.Multiline = true;
            this.PatientName.Name = "PatientName";
            this.PatientName.ReadOnly = true;
            this.PatientName.Size = new System.Drawing.Size(320, 25);
            this.PatientName.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label1.Location = new System.Drawing.Point(24, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 30);
            this.label1.TabIndex = 12;
            this.label1.Text = "Patient Name : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label3.Location = new System.Drawing.Point(24, 221);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 30);
            this.label3.TabIndex = 16;
            this.label3.Text = "Therapy Type :";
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
            this.Therapy.Location = new System.Drawing.Point(29, 263);
            this.Therapy.Name = "Therapy";
            this.Therapy.Size = new System.Drawing.Size(320, 29);
            this.Therapy.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label2.Location = new System.Drawing.Point(24, 327);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 30);
            this.label2.TabIndex = 24;
            this.label2.Text = "Date :";
            // 
            // SessionDate
            // 
            this.SessionDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SessionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.SessionDate.Location = new System.Drawing.Point(101, 331);
            this.SessionDate.Name = "SessionDate";
            this.SessionDate.Size = new System.Drawing.Size(122, 26);
            this.SessionDate.TabIndex = 25;
            // 
            // SessionTime
            // 
            this.SessionTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SessionTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.SessionTime.Location = new System.Drawing.Point(103, 399);
            this.SessionTime.Name = "SessionTime";
            this.SessionTime.ShowUpDown = true;
            this.SessionTime.Size = new System.Drawing.Size(122, 26);
            this.SessionTime.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.label4.Location = new System.Drawing.Point(24, 395);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 30);
            this.label4.TabIndex = 26;
            this.label4.Text = "Time :";
            // 
            // PatientSelect
            // 
            this.PatientSelect.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PatientSelect.Location = new System.Drawing.Point(29, 171);
            this.PatientSelect.Name = "PatientSelect";
            this.PatientSelect.Size = new System.Drawing.Size(138, 27);
            this.PatientSelect.TabIndex = 28;
            this.PatientSelect.Text = "Select Patient";
            this.PatientSelect.UseVisualStyleBackColor = true;
            this.PatientSelect.Click += new System.EventHandler(this.PatientSelect_Click);
            // 
            // AddSessionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 529);
            this.Controls.Add(this.PatientSelect);
            this.Controls.Add(this.SessionTime);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SessionDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.AddPatientBtn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Therapy);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.PatientName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddSessionForm";
            this.Text = "AddSessionForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button AddPatientBtn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox PatientName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox Therapy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker SessionDate;
        private System.Windows.Forms.DateTimePicker SessionTime;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button PatientSelect;
    }
}