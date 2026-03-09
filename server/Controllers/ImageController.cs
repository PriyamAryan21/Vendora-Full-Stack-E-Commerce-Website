using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server.Dto;
using server.Entities;
using server.Interface.Services;

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IImageService imageService;
        public ImageController(IImageService imageService, IMapper mapper)
        {
            this.mapper = mapper;
            this.imageService = imageService;
        }

        [HttpPost]
        public async Task<ActionResult<ImageDtoRes>> Upload(IFormFile file)
        {
            Image image = await imageService.SaveImageAsync(file);
            mapper.Map<ImageDtoRes>(image);
            return Ok(image);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await imageService.DeleteImageAsync(id);
            return Ok();
        }
    }
}
