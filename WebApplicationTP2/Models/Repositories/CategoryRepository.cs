namespace WebApplicationTP2.Models.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) => _context = context;

        public IList<Category> GetAll() =>
            _context.Categories.OrderBy(c => c.CategoryName).ToList();

        public Category GetById(int id) => _context.Categories.Find(id);

        public void Add(Category c)
        {
            _context.Categories.Add(c);
            _context.SaveChanges(); // ← cet appel DOIT être présent
        }

        public Category Update(Category c)
        {
            var existing = _context.Categories.Find(c.CategoryId);
            if (existing != null)
            {
                existing.CategoryName = c.CategoryName;
                _context.SaveChanges();
            }
            return existing;
        }

        public void Delete(int id)
        {
            var c = _context.Categories.Find(id);
            if (c != null)
            {
                _context.Categories.Remove(c);
                _context.SaveChanges();
            }
        }
    }
}
