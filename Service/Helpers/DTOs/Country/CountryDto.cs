namespace Service.Helpers.DTOs.Country
{
    public class CountryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Population { get; set; }
        public string RegionName { get; set; }
        public ICollection<string> CityNames { get; set; }
    }
}
