using Microsoft.EntityFrameworkCore;
using Book_LibraryManagment.Models; 

namespace Book_LibraryManagment.Context
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options)
            : base(options)
        {
        }

        public DbSet<BookModel> Books { get; set; }
    }
}
