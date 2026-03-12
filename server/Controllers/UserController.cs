using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dto;
using server.Interface.Repository;

namespace server.Controllers
{
    public class UserController: ControllerBase
    {
        private readonly IUserRepository userRepository;
        public UserController(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        [HttpGet]
        [Route("getallusers")]
        //[Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<ResponseDto>> GetAll()
        {
            ResponseDto responseDto = new ResponseDto();
            responseDto.Data = await userRepository.GetAllUsers();
            return Ok(responseDto);
        }
    }
}
