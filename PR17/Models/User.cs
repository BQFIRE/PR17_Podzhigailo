using System.Collections.Generic;
using System.Linq;

namespace PR17.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public RoleType Role { get; set; }
        public bool IsFrozen { get; set; }
        public string PhotoPath { get; set; }
        public List<ServiceType> MasterServices { get; set; } = new List<ServiceType>();

        public string MasterServicesText
        {
            get
            {
                return MasterServices.Count == 0
                    ? "Услуги не выбраны"
                    : string.Join(", ", MasterServices.Select(service => service.Name));
            }
        }

        public override string ToString()
        {
            return $"{FullName} ({Role})";
        }
    }
}
