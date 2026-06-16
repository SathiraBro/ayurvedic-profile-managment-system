using System;
using System.Collections.Generic;

using System.Windows.Forms;

namespace ayurvedic_profile_managment_system
{
    public partial class Form1 : Form
    {
        List<Patient> patients = new List<Patient>();
        PatientRepository patientRepository = new PatientRepository();
        public Form1()
        {
            InitializeComponent();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            PatientGender.Items.Add("Male");
            PatientGender.Items.Add("Female");
            PatientGender.Items.Add("Other");

            patients = patientRepository.GetPatients();
            Refresh_Form();
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {

            if(!string.IsNullOrEmpty(PatientName.Text) && PatientAge.Value > 0  && 
                !string.IsNullOrEmpty(PatientGender.Text) && !string.IsNullOrEmpty(PhoneNumber.Text) && !string.IsNullOrEmpty(PatientAddress.Text))
            {
                Patient patient = new Patient(PatientName.Text,Convert.ToInt32(PatientAge.Value), PatientGender.Text, Convert.ToInt32(PhoneNumber.Text), PatientAddress.Text);
                patients.Add(patient);
                patientRepository.InsertPatient(patient);
            }

                Refresh_Form();
        }
        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if(patientgrid.SelectedRows.Count == 1)
            {
                Patient selecetedPatient = patientgrid.SelectedRows[0].DataBoundItem as Patient;
                patients.Remove(selecetedPatient);
                patientRepository.DeleteAccount(selecetedPatient.ID);
            }
            Refresh_Form();
        }
        void Refresh_Form()
        {
            PatientName.Text = null;
            PatientAge.Value = 0;
            PatientAddress.Text = null;
            PatientGender.Text = null;
            PhoneNumber.Text = null;

            patientgrid.DataSource = null;
            patientgrid.DataSource = patients;
        }


    }
}
