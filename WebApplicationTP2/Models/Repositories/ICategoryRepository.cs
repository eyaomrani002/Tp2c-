namespace WebApplicationTP2.Models.Repositories
{
    public interface ICategoryRepository
    {
        Category GetById(int id);
        IList<Category> GetAll();
        void Add(Category c);
        Category Update(Category c);
        void Delete(int id);
    }
}
