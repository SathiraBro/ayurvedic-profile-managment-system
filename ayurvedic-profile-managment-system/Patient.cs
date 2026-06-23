using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ayurvedic_profile_managment_system
{
    public class Patient
    {
        public int ID { get; private set; }
        public string PatientName { get; set; }
        public int PatientAge { get; set; }
        public string PatientGender { get; set; }
        public string PhoneNumber { get; set; }
        public string PatientAddress { get; set; }


        public Patient(string name, int age, string gender, string number, string address)
        {
            PatientName = name;
            PatientAge = age;
            PatientGender = gender;
            PhoneNumber = number;
            PatientAddress = address;
        }


        public void SetID(int id)
        {
            ID = id;
        }
    }
}
