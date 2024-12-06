namespace Service.Helpers.DTOs.Region
{
    public class RegionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<string> CountryNames { get; set; }
    }
}
