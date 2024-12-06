namespace Service.Helpers.Responses
{
    public class SignUpResponse
    {
        public bool HasError { get; set; }
        public IEnumerable<string>? ErrorMessages { get; set; }
    }
}
