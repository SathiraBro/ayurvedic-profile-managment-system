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
            RefreshForm();
        }

        void RefreshForm()
        {

            PatientGridView.DataSource = null;
            PatientGridView.DataSource = patients;
        }

        void GridStyle()
        {
            PatientGridView.Font = new Font("Segoe UI", 11);
            PatientGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);
            PatientGridView.RowTemplate.Height = 35;

            PatientGridView.RowsDefaultCellStyle.BackColor = Color.White;
            PatientGridView.AlternatingRowsDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#F5F5F5");

            PatientGridView.EnableHeadersVisualStyles = false;
            PatientGridView.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#43A047");
            PatientGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
        }

        private void StyleButton()
        {
            AddBtn.BackColor = ColorTranslator.FromHtml("#4CAF50");

            AddBtn.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#66BB6A");

            AddBtn.FlatAppearance.MouseDownBackColor =
                ColorTranslator.FromHtml("#388E3C");


            UpdateBtn.BackColor = ColorTranslator.FromHtml("#2196F3");

            UpdateBtn.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#42A5F5");

            UpdateBtn.FlatAppearance.MouseDownBackColor =
                ColorTranslator.FromHtml("#1976D2");



            RemoveBtn.BackColor = ColorTranslator.FromHtml("#F44336");

            RemoveBtn.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#EF5350");

            RemoveBtn.FlatAppearance.MouseDownBackColor =
                ColorTranslator.FromHtml("#D32F2F");


            SearchBtn.BackColor = ColorTranslator.FromHtml("#FF9800");

            SearchBtn.FlatAppearance.MouseOverBackColor =
                ColorTranslator.FromHtml("#FFB74D");

            SearchBtn.FlatAppearance.MouseDownBackColor =
                ColorTranslator.FromHtml("#F57C00");
        }

    }
}
