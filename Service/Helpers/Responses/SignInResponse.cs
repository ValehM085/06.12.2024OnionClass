namespace Service.Helpers.Responses
{
    public class SignInResponse
    {
        public bool HasError { get; set; }
        public IEnumerable<string>? ErrorMessages { get; set; }
    }
}
