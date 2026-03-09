using server.Entities;
using server.Interface.Repository;
using server.Interface.Services;

namespace server.Services
{
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment environment;
        private readonly IImageRepository imageRepository;
        public ImageService(IWebHostEnvironment environment, IImageRepository imageRepository) 
        {
            this.environment = environment;
            this.imageRepository = imageRepository;
        }
        public async Task DeleteImageAsync(int id)
        {
            Image image = await imageRepository.GetByIdAsync(id);
            if (image == null) throw new ArgumentNullException("Image not found");
            var contentPath = environment.ContentRootPath;
            var imagePath = Path.Combine(contentPath, "Uploads");
            var fileNamewithPath = Path.Combine(imagePath, image.ImageUrl);
            if (Directory.Exists(fileNamewithPath))
            {
                Directory.Delete(fileNamewithPath);
            }
            await imageRepository.DeleteAsync(image);    
        }

        public async Task<Image> SaveImageAsync(IFormFile file)
        {
            if (file == null) throw new ArgumentNullException("File is empty");
            var contentPath = environment.ContentRootPath;
            var imagePath = Path.Combine(contentPath, "Uploads");
            if (!Directory.Exists(imagePath))
            {
                Directory.CreateDirectory(imagePath);
            }

            var imageName = file.FileName;
            var imageExt = Path.GetExtension(imageName);

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            if(!allowedExtensions.Contains(imageExt.ToLower()))
            {
                throw new InvalidOperationException("Unsupported file type");
            }

            var fileName = $"{Guid.NewGuid().ToString()}{imageExt}";

            var fileNamewithPath = Path.Combine(imagePath, fileName);

            using var fileStream = new FileStream(fileNamewithPath, FileMode.Create);

            await file.CopyToAsync(fileStream);

            Image image = new Image()
            {
                ImageUrl = fileName,
                ImageName = imageName,
                ImageNameExt = imageExt,
            };
            return await imageRepository.AddAsync(image);
        }
    }
}
