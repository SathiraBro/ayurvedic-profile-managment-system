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
    public partial class UpdatePatientForm : Form
    {
        public Patient updatePatient;
        public UpdatePatientForm()
        {
            InitializeComponent();
        }
        private void UpdatePatientForm_Load(object sender, EventArgs e)
        {

        }
        private void AddPatientBtn_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(PatientName.Text) || string.IsNullOrEmpty(PatientNumber.Text) || string.IsNullOrEmpty(Address.Text) || Age.Value < 0 || string.IsNullOrEmpty(Gender.Text))
                {
                    MessageBox.Show("Fill all informations");
                }
                else
                {
                    updatePatient = new Patient(PatientName.Text, Convert.ToInt16(Age.Value), Gender.Text, Convert.ToInt32(PatientNumber.Text), Address.Text);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter Valid Number. Number cannot be contained characters.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Number is too long.");
            }
            finally
            {
                PatientNumber.Text = null;
            }
        }


        public void GettingInfo(Patient patient)
        {
            PatientName.Text = patient.PatientName;
            PatientNumber.Text = Convert.ToString(patient.PhoneNumber);
            Age.Value = patient.PatientAge;
            Address.Text = patient.PatientAddress;
            Gender.Text = patient.Gender;
        }
    }
}
