using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using static System.Collections.Specialized.BitVector32;

namespace ayurvedic_profile_managment_system
{
    public class SessionRepository
    {
        public void InsertSession(TherapySession session)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO SessionDetails
                (patient_name, therapy_type, session_date, session_time)
                VALUES
                (@patient_name, @therapy_type, @session_date, @session_time);
                SELECT SCOPE_IDENTITY();", con);

            cmd.Parameters.AddWithValue("@patient_name", session.PatientName);
            cmd.Parameters.AddWithValue("@therapy_type", session.TherapyType);
            cmd.Parameters.AddWithValue("@session_date", session.SessionDate);
            cmd.Parameters.AddWithValue("@session_time", session.SessionTime);

            con.Open();

            int newID = Convert.ToInt32(cmd.ExecuteScalar());
            session.SessionID = newID;

            con.Close();
        }

        public void UpdateSession(int id, TherapySession session)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                @"UPDATE SessionDetails
                  SET patient_name = @patient_name,
                      therapy_type = @therapy_type,
                      session_date = @session_date,
                      session_time = @session_time
                  WHERE session_id = @session_id", con);

            cmd.Parameters.AddWithValue("@session_id", id);
            cmd.Parameters.AddWithValue("@patient_name", session.PatientName);
            cmd.Parameters.AddWithValue("@therapy_type", session.TherapyType);
            cmd.Parameters.AddWithValue("@session_date", session.SessionDate);
            cmd.Parameters.AddWithValue("@session_time", session.SessionTime);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable SearchSession(string patientName)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM SessionDetails WHERE patient_name LIKE @name", con);

            cmd.Parameters.AddWithValue("@name", patientName + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        public List<TherapySession> GetSearchSession(DataTable dt)
        {
            List<TherapySession> sessions = new List<TherapySession>();

            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM SessionDetails", con);

            foreach (DataRow row in dt.Rows)
            {
                TherapySession session = new TherapySession(
                    row["patient_name"].ToString(),
                    row["therapy_type"].ToString(),
                    Convert.ToDateTime(row["session_date"]),
                    (TimeSpan)row["session_time"]
                );

                session.SessionID = Convert.ToInt32(row["session_id"]);

                sessions.Add(session);
            }

            return sessions;
        }

        public List<TherapySession> GetSessions()
        {
            List<TherapySession> sessions = new List<TherapySession>();

            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM SessionDetails", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                TherapySession session = new TherapySession(
                    row["patient_name"].ToString(),
                    row["therapy_type"].ToString(),
                    Convert.ToDateTime(row["session_date"]),
                    (TimeSpan)row["session_time"]
                );

                session.SessionID = Convert.ToInt32(row["session_id"]);

                sessions.Add(session);
            }

            return sessions;
        }

        public void DeleteSession(int id)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM SessionDetails WHERE session_id = @id", con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}