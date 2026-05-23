namespace bai5._2380614610.Models
{
    using Microsoft.EntityFrameworkCore;

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Lập trình" },
                new Category { CategoryId = 2, CategoryName = "Cuộc sống" },
                new Category { CategoryId = 3, CategoryName = "Sức khỏe" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Price = 350000,
                    CategoryId = 1,
                    Description = "Cuốn sách kinh điển về viết mã sạch...",
                    ImageCover = "clean-code.jpg"
                },
                new Book
                {
                    BookId = 2,
                    Title = "Đắc Nhân Tâm",
                    Author = "Dale Carnegie",
                    Price = 120000,
                    CategoryId = 2,
                    Description = "Cuốn sách về giao tiếp và cuộc sống...",
                    ImageCover = "dac-nhan-tam.jpg"
                }
            );
        }
    }
}
