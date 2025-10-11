// Dans Models/Help/Item.cs
namespace WebApplicationTP2.Models.Help
{
    public class Item
    {
        public int Quantite { get; set; }
        public Product Prod { get; set; }

        public string Description => Prod?.Name;
        public float UnitePrice => Prod?.Price ?? 0;
        public int CategoryId => Prod?.CategoryId ?? 0;
        public Category Category => Prod?.Category;
        public float TotalPrice => UnitePrice * Quantite;

        public Item(Product p)
        {
            this.Prod = p;
            Quantite = 1;
        }

        public bool Equals(Item item)
        {
            return item.Prod.ProductId == this.Prod.ProductId;
        }
    }
}