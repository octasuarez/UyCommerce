using UyCommerce.Application.DTOs.Images;

namespace UyCommerce.Application.Contracts.ServicesAbstractions
{
    public interface IImagesService
    {
        Task AddCarouselImage(string name, Stream stream);
        Task UpdateCarouselImage(int id, string imgName, Stream stream);
        Task DeleteCarouselImage(int id);
        Task<GetCarouselImagesResponse> GetCarouselImages();
        Task SaveImageFile(string imgName, Stream stream, string path);
    }
}
