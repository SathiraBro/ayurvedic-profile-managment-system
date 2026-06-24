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
            pnlMain.Controls.Clear();

            PatientForm frm = new PatientForm();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlMain.Controls.Add(frm);
            frm.Show();
        }

        void LoadSessionForm()
        {
            pnlMain.Controls.Clear();

            SessionForm frm = new SessionForm();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlMain.Controls.Add(frm);
            frm.Show();
        }

    }
}
