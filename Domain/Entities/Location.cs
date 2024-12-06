using Domain.Common;
using System.Diagnostics;

namespace Domain.Entities
{
    public class Location : BaseEntity
    {
        public string StreetAddress { get; set; }
        public string PostalCode { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
        public ICollection<Department> Departments { get; set; }
    }
}
