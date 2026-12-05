using UyCommerce.Application.DTOs.Reviews;

namespace UyCommerce.Application.Contracts.ServicesAbstractions
{
    public interface IReviewService
    {
        Task<GetReviewsResponse> GetReviews();
        Task DeleteReview(int id);
        Task CreateReview(CreateReviewRequest reviewDto, int userId);
        Task UpdateReview(UpdateReviewRequest updatedReview, int userId);
        Task<GetReviewsAndProductsResponse> GetReviewsAndProductos(int id);
    }

}
