using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ayurvedic_profile_managment_system.Forms.Session
{
    public partial class AddSessionForm : Form
    {
        public TherapySession newtherapySession;
        public AddSessionForm()
        {
            InitializeComponent();
        }

        private void AddPatientBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(PatientName.Text) || string.IsNullOrEmpty(Therapy.Text))
                {
                    MessageBox.Show("Fill all informations");
                }
                else
                {
                    newtherapySession = new TherapySession(PatientName.Text, Therapy.Text, SessionDate.Value.Date, SessionTime.Value.TimeOfDay);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Some values are wrong.Try Again");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Some values are too long.Try Again");
            }
        }

        private void PatientSelect_Click(object sender, EventArgs e)
        {
            Patient_Table patient_Table = new Patient_Table();
            if(patient_Table.ShowDialog() == DialogResult.OK)
            {
                PatientName.Text = patient_Table.patientName.PatientName;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void PatientName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Therapy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
