using ayurvedic_profile_managment_system.Forms.Session;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ayurvedic_profile_managment_system
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadPatientForm();
        }
        private void PatientBtn_Click(object sender, EventArgs e)
        {
            LoadPatientForm();
        }
        private void SessionBtn_Click(object sender, EventArgs e)
        {
            LoadSessionForm();

        }
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        void LoadPatientForm()
        {
            guna2Panel1.Controls.Clear();

            PatientForm frm = new PatientForm();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            guna2Panel1.Controls.Add(frm);
            frm.Show();
        }

        void LoadSessionForm()
        {
            guna2Panel1.Controls.Clear();

            SessionForm frm = new SessionForm();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            guna2Panel1.Controls.Add(frm);
            frm.Show();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_2(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pnlSideMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
