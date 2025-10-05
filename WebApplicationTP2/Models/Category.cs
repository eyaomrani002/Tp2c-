using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationTP2.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Nom")]
        public string CategoryName { get; set; }

        // ➜ Ajoute [ValidateNever] ou rends la collection nullable
        [ValidateNever]
        public ICollection<Product> Products { get; set; }
    }
}