namespace DotNetKutuphaneler.DTOs
{
    //parametreleri değiştirmiycez classı sildik
    public sealed record RegisterDto(string UserName,string Firstname, string LastName,string Email,string Password)
    {
    }
}
