using DotNetKutuphaneler.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace DotNetKutuphaneler.Content
{
    public sealed class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext()
        {
        }
        //db set yapmaya gerek yok IdentityDbContext sayesinde AppUser tablosuna ulaşabilicez
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
