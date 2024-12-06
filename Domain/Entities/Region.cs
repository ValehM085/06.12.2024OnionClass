using Domain.Common;

namespace Domain.Entities
{
    public class Region : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Country> Countries { get; set; }
    }
}
