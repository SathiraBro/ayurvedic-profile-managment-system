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
    public partial class Patient_Table : Form
    {
        public Patient patientName;

        List<Patient> patients = new List<Patient>();
        PatientRepository patientRepository = new PatientRepository(); 

        public Patient_Table()
        {
            InitializeComponent();
        }

        private void Patient_Table_Load(object sender, EventArgs e)
        {
            GridStyle();
            patients = patientRepository.GetPatients();
            PatientGridView.DataSource = patients;
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (PatientGridView.SelectedRows.Count == 1)
            {
                patientName = PatientGridView.SelectedRows[0].DataBoundItem as Patient;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please Select a row.");
            }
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

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string name = SearchBox.Text;
            DataTable dt = patientRepository.SearchPatient(name);
            patientRepository.GetSearchPatient(dt);

            PatientGridView.DataSource = patientRepository.GetSearchPatient(dt);
        }

        private void PatientGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }
    }
}
