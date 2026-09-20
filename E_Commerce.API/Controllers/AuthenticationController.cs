using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("Login")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
            => ToActionResult (await _authenticationService.LoginAsync(loginDto));


        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
            => ToActionResult(await _authenticationService.RegisterAsync(registerDto));

        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> EmailExists([FromQuery] string email)
             => ToActionResult(await _authenticationService.CheckEmailExistsAsync(email));

        [Authorize]
        [HttpGet("currentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken cancellationToken)
            => ToActionResult(await _authenticationService.GetCurrentUserAsync(GetEmailFromToken(), cancellationToken));
        

        [Authorize]
        [HttpPost("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress(CancellationToken ct)
             =>  ToActionResult(await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct));

        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpSertCurrentUserAddress(AddressDto addressDto, CancellationToken ct)
            => ToActionResult(await _authenticationService.UpSertUserAddressAsync(GetEmailFromToken(), addressDto, ct));
    }
}
