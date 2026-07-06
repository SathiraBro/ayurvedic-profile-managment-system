using Guna.UI2.WinForms;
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
    public partial class PatientForm : Form
    {

        List<Patient> patients = new List<Patient>();
        PatientRepository patientRepository = new PatientRepository();

        public PatientForm()
        {
            InitializeComponent();
        }
        private void PatientForm_Load(object sender, EventArgs e)
        {
            GridStyle();


            //Setting Patient Informations
            patients = patientRepository.GetPatients();
            RefreshForm();
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddPatientForm patientForm = new AddPatientForm();

            if (patientForm.ShowDialog() == DialogResult.OK)
            {
                patients.Add(patientForm.newPatient);
                patientRepository.InsertPatient(patientForm.newPatient);
            }

            RefreshForm();
        }
        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if (PatientGridView.SelectedRows.Count == 1)
            {
                Patient selecetedPatient = PatientGridView.SelectedRows[0].DataBoundItem as Patient;
                patients.Remove(selecetedPatient);
                patientRepository.DeletePatient(selecetedPatient.ID);
            }
            else
            {
                MessageBox.Show("Please Select a row.");
            }
            RefreshForm();
        }

        void RefreshForm()
        {
            PatientGridView.DataSource = null;
            patients = patientRepository.GetPatients();
            PatientGridView.DataSource = patients;
        }

        void GridStyle()
        {
            PatientGridView.Font = new Font("Segoe UI", 10);
            PatientGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            PatientGridView.AlternatingRowsDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Regular);
            PatientGridView.RowTemplate.Height = 35;

            PatientGridView.RowsDefaultCellStyle.BackColor = Color.White;
            PatientGridView.AlternatingRowsDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#F5F5F5");

            PatientGridView.EnableHeadersVisualStyles = false;
            PatientGridView.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#245624");
            PatientGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#245624");
            PatientGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
           


        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            UpdatePatientForm updatePatientForm = new UpdatePatientForm();
            if (PatientGridView.SelectedRows.Count == 1)
            {
                Patient selecetedPatient = PatientGridView.SelectedRows[0].DataBoundItem as Patient;
                updatePatientForm.GettingInfo(selecetedPatient);
                patients.Remove(selecetedPatient);

                if(updatePatientForm.ShowDialog() == DialogResult.OK)
                {
                    patientRepository.UpdatePatient(selecetedPatient.ID, updatePatientForm.updatePatient);
                   
                }

            }
            else
            {
                MessageBox.Show("Please Select a row.");
            }
            RefreshForm();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string name = SearchBox.Text;
            DataTable dt = patientRepository.SearchPatient(name);
            patientRepository.GetSearchPatient(dt);

            PatientGridView.DataSource = patientRepository.GetSearchPatient(dt); 
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void PatientGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PatientGridView_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
