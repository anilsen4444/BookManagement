namespace Book_LibraryManagment.DTOs
{
    public class ProductDtos
    {
        public class ProductCreateDto
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public DateTime PublishedDate { get; set; }
            public int PageCount { get; set; }
            public string Genre { get; set; }
        }

        public class ProductUpdateDto
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public DateTime PublishedDate { get; set; }
            public int PageCount { get; set; }
            public string Genre { get; set; }
        }

        public class ProductReadDto
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public string ISBN { get; set; }
            public DateTime PublishedDate { get; set; }
            public int PageCount { get; set; }
            public string Genre { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }
    }
}
