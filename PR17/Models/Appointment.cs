using System;

namespace PR17.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public User Client { get; set; }
        public User Master { get; set; }
        public DateTime DateTime { get; set; }
        public ServiceType ServiceType { get; set; }
        public string PaymentMethod { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }
        public bool IsBooked
        {
            get { return Client != null; }
        }
    }
}
