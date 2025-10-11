namespace WebApplicationTP2.Models.Repositories
{
    public interface IProductRepository
    {
        Product GetById(int id);
        IList<Product> GetAll();
        void Add(Product p);
        Product Update(Product p);
        void Delete(int id);
        IList<Product> GetProductsByCategID(int? categId);
        IList<Product> FindByName(string name);
        // Nouvelle méthode pour la pagination
        IQueryable<Product> GetAllProducts();

        // Méthode pour les produits par catégorie avec pagination
        IQueryable<Product> GetProductsByCategory(int? categoryId);

    }
}