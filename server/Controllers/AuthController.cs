using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dto;
using server.Entities;
using server.Helper;
using server.Interface.Repository;
using server.Utils;

namespace server.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository userRepository;
        private readonly IJwtHelper helper;
        public AuthController(IUserRepository userRepository, IJwtHelper helper)
        {
            this.userRepository = userRepository;
            this.helper = helper;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<ResponseDto>> Login([FromBody] LoginUserReqDto req)
        {
            User? user = await this.userRepository.GetUserByEmail(req.Email);
            ResponseDto res = new ResponseDto();


            if (user == null)
            {
                res.isSuccessed = false;
                res.Message = "Invalid Credentials!";
                return BadRequest(res);
            }

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
            {
                res.isSuccessed = false;
                res.Message = "Invalid Credentials!";
                return BadRequest(res);
            }

            var RefreshToken = helper.GenerateRefreshToken();

            user.RefreshToken = RefreshToken;
            user.RefreshTokenExpire = DateTime.Now.AddDays(2);

            await userRepository.UpdateUser(user);

            LoginUserResDto userDetails = new LoginUserResDto()
            {
                AccessToken = this.helper.GenerateJwtToken(user),
                RefreshToken = RefreshToken
            };

            res.Data = userDetails;

            return Ok(userDetails);
        }

        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<ResponseDto>> Register([FromBody] RegisterUserReqDto req)
        {
            User? user = await this.userRepository.GetUserByEmail(req.Email);
            ResponseDto res = new ResponseDto();

            if (user != null)
            {
                res.isSuccessed = false;
                res.Message = $"User with email {req.Email} already exists !";
                return BadRequest(res);
            }

            User newUser = new User()
            {
                Username = req.Username,
                Email = req.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
                Role = UserRoles.USER.ToString(),
                Address = req.Address
            };

            bool result = await this.userRepository.AddUser(newUser);

            if (!result)
            {
                res.isSuccessed = false;
                res.Message = "Something went wrong while creating user!";
                return BadRequest(res);
            }

            res.Message = "User created successfully!";
            return Ok(res);
        }

        [HttpPost]
        [Route("register-admin")]
        public async Task<ActionResult<ResponseDto>> RegisterAdmin([FromBody] RegisterUserReqDto req)
        {
            User? user = await this.userRepository.GetUserByEmail(req.Email);
            ResponseDto res = new ResponseDto();

            if (user != null)
            {
                res.isSuccessed = false;
                res.Message = $"User with email {req.Email} already exists !";
                return BadRequest(res);
            }

            User newUser = new User()
            {
                Username = req.Username,
                Email = req.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
                Role = UserRoles.ADMIN.ToString(),
                Address = req.Address
            };

            bool result = await this.userRepository.AddUser(newUser);

            if (!result)
            {
                res.isSuccessed = false;
                res.Message = "Something went wrong while creating user!";
                return BadRequest(res);
            }

            res.Message = "User created successfully!";
            return Ok(res);
        }
        [HttpPost]
        [Route("refresh-token")]
        public async Task<ActionResult<ResponseDto>> RefreshToken([FromBody] RefreshTokenDto req)
        {
            ResponseDto res = new ResponseDto();
            if (req.RefreshToken == null || req.AccessToken == null)
            {
                res.isSuccessed = false;
                res.Message = "Invalid Request!";
                return BadRequest(res);
            }

            var refreshToken = req.RefreshToken;
            var accessToken = req.AccessToken;

            var principal = helper.GetPrincipalFromExpiredToken(accessToken);
            var email = principal.Identity.Name;

            User? user = await this.userRepository.GetUserByEmail(email);

            if (user == null || user.RefreshToken!= refreshToken || user.RefreshTokenExpire<=DateTime.Now)
            {
                res.isSuccessed = false;
                res.Message = "Invalid Request!";
                return BadRequest(res);
            }

            refreshToken = helper.GenerateRefreshToken();
            accessToken = helper.GenerateJwtToken(user);
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpire = DateTime.Now.AddDays(2);

            await userRepository.UpdateUser(user);

            RefreshTokenDto data = new RefreshTokenDto()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            res.Data = data;

            return Ok(res);

        }

        [HttpPost, Authorize]
        [Route("revoke")]
        public async Task<ActionResult<ResponseDto>> Revoke()
        {
            ResponseDto res = new ResponseDto();
            var email = User.Identity.Name;
            User? user = await this.userRepository.GetUserByEmail(email);
            if (user == null)
            { 
                res.isSuccessed = false;
                res.Message = "Invalid Request!";
                return BadRequest(res);
            }
            user.RefreshToken = "";
            await this.userRepository.UpdateUser(user);

            res.Message = "User successfully logged out";

            return Ok(res);
        }
    }
}
