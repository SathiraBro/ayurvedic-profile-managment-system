using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;


namespace ayurvedic_profile_managment_system
{
    public class PatientRepository
    {
        public void InsertPatient(Patient patient)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Patient(p_name,p_age,p_gender,p_number,p_address) VALUES(@p_name,@p_age,@p_gender,@p_number,@p_address); SELECT SCOPE_IDENTITY();",con);


            cmd.Parameters.AddWithValue("@p_name", patient.PatientName);
            cmd.Parameters.AddWithValue("@p_age", patient.PatientAge);
            cmd.Parameters.AddWithValue("@p_gender", patient.Gender);
            cmd.Parameters.AddWithValue("@p_number", patient.PhoneNumber);
            cmd.Parameters.AddWithValue("@p_address", patient.PatientAddress);

            con.Open();

            int newID = Convert.ToInt32(cmd.ExecuteScalar());
            patient.SetID(newID);

            con.Close();

        }
        public void UpdatePatient(int id, Patient patient)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                @"UPDATE Patient
          SET p_name = @p_name,
              p_age = @p_age,
              p_gender = @p_gender,
              p_number = @p_number,
              p_address = @p_address
          WHERE id = @id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@p_name", patient.PatientName);
            cmd.Parameters.AddWithValue("@p_age", patient.PatientAge);
            cmd.Parameters.AddWithValue("@p_gender", patient.Gender);
            cmd.Parameters.AddWithValue("@p_number", patient.PhoneNumber);
            cmd.Parameters.AddWithValue("@p_address", patient.PatientAddress);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable SearchPatient(string name)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Patient WHERE p_name LIKE @name", con);

            cmd.Parameters.AddWithValue("@name",name + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }
        public List<Patient> GetSearchPatient(DataTable dt)
        {

            List<Patient> patients = new List<Patient>();
            Database db = new Database();
            SqlConnection con = db.GetConnection();

            foreach (DataRow row in dt.Rows)
            {
                Patient patient = new Patient(row["p_name"].ToString(), Convert.ToInt32(row["p_age"]), row["p_gender"].ToString(), Convert.ToInt32(row["p_number"]), row["p_address"].ToString());

                patient.SetID(Convert.ToInt32(row["ID"]));

                patients.Add(patient);
            }

            return patients;
        }
        public List<Patient> GetPatients()
        {
            List<Patient> patients = new List<Patient>();

            Database db = new Database();
            SqlConnection con = db.GetConnection();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Patient",con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach(DataRow row in dt.Rows)
            {
                Patient patient = new Patient(row["p_name"].ToString(), Convert.ToInt32(row["p_age"]), row["p_gender"].ToString(), Convert.ToInt32(row["p_number"]), row["p_address"].ToString());

                patient.SetID(Convert.ToInt32(row["ID"]));

                patients.Add(patient);
            }

            return patients;
        }

        public void DeletePatient(int id)
        {
            Database db = new Database();
            SqlConnection con = db.GetConnection();


            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Patient WHERE ID = @ID", con);

            cmd.Parameters.AddWithValue("@ID", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

    }
}
