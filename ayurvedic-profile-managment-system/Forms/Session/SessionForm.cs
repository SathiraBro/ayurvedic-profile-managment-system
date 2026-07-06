using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ayurvedic_profile_managment_system.Forms.Session
{
    
    public partial class SessionForm : Form
    {
        List<TherapySession> sessions = new List<TherapySession>();
        SessionRepository sessionRepository = new SessionRepository();
        public SessionForm()
        {
            InitializeComponent();
        }

        private void SessionForm_Load(object sender, EventArgs e)
        {
            GridStyle();
            sessions = sessionRepository.GetSessions();
            RefreshForm();
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if (SessionGridView.SelectedRows.Count == 1)
            {
                TherapySession selecetedSession = SessionGridView.SelectedRows[0].DataBoundItem as TherapySession;
                sessions.Remove(selecetedSession);
                sessionRepository.DeleteSession(selecetedSession.SessionID);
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
            DataTable dt = sessionRepository.SearchSession(name);
            SessionGridView.DataSource = sessionRepository.GetSearchSession(dt);
        }

        void RefreshForm()
        {
            SessionGridView.DataSource = null;
            sessions = sessionRepository.GetSessions();
            SessionGridView.DataSource = sessions;
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddSessionForm addSessionForm = new AddSessionForm();
            if(addSessionForm.ShowDialog() == DialogResult.OK)
            {
                sessions.Add(addSessionForm.newtherapySession);
                sessionRepository.InsertSession(addSessionForm.newtherapySession);
            }
            RefreshForm();
        }


        void GridStyle()
        {
            SessionGridView.Font = new Font("Segoe UI", 10);
            SessionGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            SessionGridView.AlternatingRowsDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Regular);
            SessionGridView.RowTemplate.Height = 35;

            SessionGridView.RowsDefaultCellStyle.BackColor = Color.White;
            SessionGridView.AlternatingRowsDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#F5F5F5");

            SessionGridView.EnableHeadersVisualStyles = false;
            SessionGridView.ColumnHeadersDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#245624");
            SessionGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#245624");
            SessionGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            UpdateSession updateSession = new UpdateSession();

            if (SessionGridView.SelectedRows.Count == 1)
            {
                TherapySession selecetedSession = SessionGridView.SelectedRows[0].DataBoundItem as TherapySession;
                updateSession.GettingInfo(selecetedSession);
                if(updateSession.ShowDialog() == DialogResult.OK)
                {
                    sessionRepository.UpdateSession(selecetedSession.SessionID, updateSession.updateTherapySession); 
                }

            }
            else
            {
                MessageBox.Show("Please Select a row.");
            }
            RefreshForm();
        }

        private void SessionGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
