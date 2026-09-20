using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
            => await _identityService.EmailExistsAsync(email, ct);

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userResult = await _identityService.FindUserByEmailAsync(email, ct);
            
            var user = userResult.data;
            var rolesResult = await _identityService.GetUserRoles(user.Email, ct);
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, rolesResult.data);
            return new UserDto()
            {
                Email = email,
                DisplayName = user.DisplayName,
                Token = token
            };
        }

        public Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            return _identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.FindUserByEmailAsync(loginDto.Email, ct);
            if(!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }


            var passwordResult = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password, ct);
            if(!passwordResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }

            if (!passwordResult.data)
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid EmailOr Password"));

            var user = userResult.data;
            var rolesResult = await _identityService.GetUserRoles(user.Email, ct); 
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, rolesResult.data);
            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateUserAsync(registerDto, ct);
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }

            var user = userResult.data;
            var rolesResult = await _identityService.GetUserRoles(user.Email, ct);
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, rolesResult.data);

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = userResult.data.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            });
        }

        public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertUserAddressAsync(email, addressDto, ct);
        }
    }
}
