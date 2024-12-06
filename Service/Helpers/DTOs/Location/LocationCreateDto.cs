namespace Service.Helpers.DTOs.Location
{
    public class LocationCreateDto
    {
        public string StreetAddress { get; set; }
        public string PostalCode { get; set; }
        public int CityId { get; set; }
    }
}
