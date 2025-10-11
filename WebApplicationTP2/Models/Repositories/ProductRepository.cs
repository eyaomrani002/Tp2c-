using Microsoft.EntityFrameworkCore;

namespace WebApplicationTP2.Models.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public IList<Product> GetAll() =>
            _context.Products.Include(p => p.Category).OrderBy(p => p.Name).ToList();

        public Product GetById(int id) =>
            _context.Products.Include(p => p.Category).SingleOrDefault(p => p.ProductId == id);

        public void Add(Product p)
        {
            _context.Products.Add(p);
            _context.SaveChanges();
        }

        public Product Update(Product p)
        {
            var existing = _context.Products.Find(p.ProductId);
            if (existing != null)
            {
                existing.Name = p.Name;
                existing.Price = p.Price;
                existing.QteStock = p.QteStock;
                existing.CategoryId = p.CategoryId;
                existing.Image = p.Image;
                _context.SaveChanges();
            }
            return existing;
        }

        public void Delete(int id)
        {
            var p = _context.Products.Find(id);
            if (p != null)
            {
                _context.Products.Remove(p);
                _context.SaveChanges();
            }
        }


        public IQueryable<Product> GetAllProducts()
        {
            return _context.Products.Include(p => p.Category);
        }

        public IQueryable<Product> GetProductsByCategory(int? categoryId)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            return query;
        }
        public IList<Product> GetProductsByCategID(int? categId) =>
            _context.Products.Where(p => p.CategoryId == categId).Include(p => p.Category).ToList();

        public IList<Product> FindByName(string name) =>
            _context.Products
                .Where(p => p.Name.Contains(name) || p.Category.CategoryName.Contains(name))
                .Include(p => p.Category)
                .ToList();
    }
}