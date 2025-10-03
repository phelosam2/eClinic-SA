using MediConnect.Models;
using System.Collections.Generic;

namespace MediConnect
{
    public static class InMemoryStore
    {
        public static List<User> Users = new List<User>();
        public static List<DoctorProfile> Doctors = new List<DoctorProfile>();
        public static List<Appointment> Appointments = new List<Appointment>();
    }
}
