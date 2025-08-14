using System;
using System.Collections.Generic;
using static Book_LibraryManagment.DTOs.ProductDtos;

namespace Book_LibraryManagment.Models
{
    public class PagedResultBook<T>
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public IEnumerable<ProductReadDto> Items { get; set; } = new List<ProductReadDto>();
    }
}
