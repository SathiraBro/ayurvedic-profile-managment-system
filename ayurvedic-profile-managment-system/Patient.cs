using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ayurvedic_profile_managment_system
{
    public class Patient
    {
        public int p_id { get; set; }
        public string p_name { get; set; }
        public int p_age { get; set; }
        public string p_gender { get; set; }
        public int p_number { get; set; }
        public string p_address { get; set; }


        public Patient(int id,string name,int age,string gender,int number,string address)
        {
            p_id = id;
            p_name = name;
            p_age = age;
            p_gender = gender;
            p_number = number;
            p_address = address;
        }

    }
}
