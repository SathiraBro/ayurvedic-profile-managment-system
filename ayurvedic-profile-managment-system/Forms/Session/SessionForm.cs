using System;
using System.Collections.Generic;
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
            RefreshForm();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string name = SearchBox.Text;

            SessionGridView.DataSource = sessionRepository.SearchSession(name);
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
    }
}
