using System;
using System.Collections.Generic;
using System.Text;

namespace UyCommerce.Application.DTOs.Images
{
    public class GetCarouselImagesResponse
    {
        public List<GetCarouselImageDto> Images { get; set; } = [];
    }

    public class GetCarouselImageDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
