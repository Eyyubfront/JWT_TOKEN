using AutoMapper;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.Auth;
using ConfigarutionPorject.Entities.DTOs.AuthDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ConfigarutionPorject.Controllers.AuthController
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
       private readonly UserManager<AppUser< Guid>> _userManager ;
        private readonly RoleManager<IdentityRole> _roleManager;
        IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly TokenOption _tokenOptions;

        public AuthController(UserManager<AppUser<Guid>> userManager,
            RoleManager<IdentityRole> roleManager,
            IMapper mapper,
            IConfiguration config)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _config = config;
            _tokenOptions = _config.GetSection("TokenOptions").Get<TokenOption>();
        }



        [HttpPost]

        public  async Task  <IActionResult> Register(RegisterDto register)
        {
           var user = _mapper.Map<AppUser<Guid>>(register);
            var result = await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    errors = result.Errors,
                    code = 400
                });

            }

            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole("User"));
            }


            var resultRole = await _userManager.AddToRoleAsync(user, "User");
            if (!resultRole.Succeeded)
            {
                return BadRequest(new
                {
                    errors = resultRole.Errors,
                    code = 400
                });
            }
            return Ok(new
            {
                message = "User registered successfully",
                code = 200
            });


        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginDtos login)
        {
           AppUser  <Guid> user = await _userManager.FindByNameAsync(login.Username);
            if (user == null)
            {
                return NotFound();
            }
            bool isPasswordValid = await _userManager.CheckPasswordAsync(user, login.Password);
            if (!isPasswordValid)
            {
                return Unauthorized();
            }
           
            SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOptions.SecurityKey));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha512Signature);
            JwtHeader header = new JwtHeader(signingCredentials);
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email)
            };
            foreach (var role in await _userManager.GetRolesAsync(user))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            JwtPayload payload = new JwtPayload(audience:_tokenOptions.Audience,issuer:_tokenOptions.Issuer,claims:claims,notBefore:DateTime.UtcNow,expires:DateTime.UtcNow.AddMinutes(_tokenOptions.AccessTokenExpiration));
            JwtSecurityToken token = new JwtSecurityToken(header,payload);
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            string jwt = tokenHandler.WriteToken(token);
            return Ok(new
            {
                Token = jwt,
                StatusCode = 200,
                Expires = _tokenOptions.AccessTokenExpiration
            });
        }

    }
}
