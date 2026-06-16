using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;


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
            cmd.Parameters.AddWithValue("@p_gender", patient.PatientGender);
            cmd.Parameters.AddWithValue("@p_number", patient.PhoneNumber);
            cmd.Parameters.AddWithValue("@p_address", patient.PatientAddress);

            con.Open();

            int newID = Convert.ToInt32(cmd.ExecuteScalar());
            patient.SetID(newID);

            con.Close();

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

        public void DeleteAccount(int id)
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
