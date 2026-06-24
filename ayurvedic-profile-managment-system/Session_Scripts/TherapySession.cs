using System;
namespace ayurvedic_profile_managment_system
{

    public class TherapySession
    {
        public int SessionID { get; set; }
        public string PatientName { get; set; }
        public string TherapyType { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }

        public TherapySession(string patientName, string therapyType, DateTime sessionDate, TimeSpan sessionTime)
        {
            PatientName = patientName;
            TherapyType = therapyType;
            SessionDate = sessionDate;
            SessionTime = sessionTime;
        }
    }
}