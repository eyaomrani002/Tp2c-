// Dans Models/Help/ListeCart.cs
using System.Collections.Generic;
using System.Linq;

namespace WebApplicationTP2.Models.Help
{
    public class ListeCart
    {
        public List<Item> Items { get; private set; }
        public static readonly ListeCart Instance;

        static ListeCart()
        {
            Instance = new ListeCart();
            Instance.Items = new List<Item>();
        }

        protected ListeCart() { }

        public void AddItem(Product prod)
        {
            var existingItem = Items.FirstOrDefault(a => a.Prod.ProductId == prod.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantite++;
            }
            else
            {
                Item newItem = new Item(prod);
                newItem.Quantite = 1;
                Items.Add(newItem);
            }
        }

        public void SetLessOneItem(Product prod)
        {
            var item = Items.FirstOrDefault(a => a.Prod.ProductId == prod.ProductId);
            if (item != null)
            {
                if (item.Quantite <= 1)
                {
                    RemoveItem(prod);
                }
                else
                {
                    item.Quantite--;
                }
            }
        }

        public void RemoveItem(Product prod)
        {
            var item = Items.FirstOrDefault(a => a.Prod.ProductId == prod.ProductId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public float GetSubTotal()
        {
            return Items.Sum(i => i.TotalPrice);
        }

        public void Clear()
        {
            Items.Clear();
        }
    }
}