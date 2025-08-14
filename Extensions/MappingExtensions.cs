using Book_LibraryManagment.Models;
using static Book_LibraryManagment.DTOs.ProductDtos;

namespace Book_LibraryManagment.Extensions
{
    public static class MappingExtensions
    {
        // Convert Book to BookReadDto
        public static ProductReadDto ToReadDto(this BookModel b) => new()
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            ISBN = b.ISBN,
            PublishedDate = b.PublishedDate,
            PageCount = b.PageCount,
            Genre = b.Genre,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt
        };

        
        public static void ProductUpdateDto(this BookModel b, ProductUpdateDto dto)
        {
            b.Title = dto.Title;
            b.Author = dto.Author;
            b.ISBN = dto.ISBN;
            b.PublishedDate = dto.PublishedDate;
            b.PageCount = dto.PageCount;
            b.Genre = dto.Genre;
            b.UpdatedAt = DateTime.UtcNow; // Update timestamp
        }
    }
}
