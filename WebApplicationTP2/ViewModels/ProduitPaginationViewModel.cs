// Dans Models/ViewModels/ProduitPaginationViewModel.cs
using System.Collections.Generic;

namespace WebApplicationTP2.Models.ViewModels
{
    public class ProduitPaginationViewModel
    {
        public List<Product> Products { get; set; }
        public int PageActuelle { get; set; }
        public int TotalPages { get; set; }
        public int? CategoryId { get; set; }
        public List<Category> Categories { get; set; }
    }
}