using AutoMapper;
using DotNetKutuphaneler.DTOs;
using DotNetKutuphaneler.Models;
using DotNetKutuphaneler.Validators;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.ComponentModel;

namespace DotNetKutuphaneler.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(UserManager<AppUser> userManager, IMapper mapper,JwtProvider jwtProvider) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto request, CancellationToken cancellationToken)
        // Asenkron yapıda kullanıcı işlemi iptal ediyorsa  Cancallation bu metodu durdurur işlem yarım kalmadan kapat
        {
            RegisterDtoValidator validator = new RegisterDtoValidator();
            ValidationResult validationResult = validator.Validate(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            bool userNameExist = await userManager.Users.AnyAsync(p => p.UserName == request.UserName);
            if (userNameExist)
            {
                //new Message ile json formatında kullanıcıya mesaj dönebiliriz aksi halde frondend bunu çözemez 
                return BadRequest(new { Message = "Kullanıcı adı daha önce kayıt edildi." });
            }
            bool emailExist = await userManager.Users.AnyAsync(p => p.Email == request.Email);
            if (emailExist)
            {
                return BadRequest(new { Message = "Email adı daha önce kayıt edildi." });
            }
            //AppUser user = new()
            //{
            //    FirstName = request.Firstname,
            //    LastName = request.LastName,
            //    Email = request.Email,
            //    UserName = request.UserName
            //};
            AppUser user = mapper.Map<AppUser>(request); // Yukarıdaki kodu map ile kısaltmış olduk.
            IdentityResult result = await userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                return Ok(new { Message = "Kullanıcı kaydı başarılıdır" });
            }
            return BadRequest(new { Message = "Kayıt esnasında bir hata ile karşılaştık",
                Errors = result.Errors
            });

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
        {

            var user = await userManager.Users.FirstOrDefaultAsync(p => p.UserName == request.UserNameOrEmail || p.Email == request.UserNameOrEmail);
            if (user == null)
            {
                return BadRequest(new { Message = "Kullanıcı bulunamadı" });
            }
            var result = await userManager.CheckPasswordAsync(user, request.Password);
            if (result)
            {
                return Ok(new { Message = "Kullanıcı girişi başarılıdır.",
                    JWT=jwtProvider.CreateToken() });
            }
            return BadRequest(new { Message = "Kullanıcı girişi başarısızdır." });
        } 
    }
}
