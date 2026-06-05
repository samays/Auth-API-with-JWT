namespace DotNetKutuphaneler.DTOs
{
    public sealed record LoginRequestDto(string UserNameOrEmail, string Password)
    {
    }
}
