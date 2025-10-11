// Dans ViewModels/OrderViewModel.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationTP2.ViewModels
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "L'adresse de livraison est requise")]
        [Display(Name = "Adresse de livraison")]
        public string Address { get; set; }

        [Required(ErrorMessage = "La méthode de paiement est requise")]
        [Display(Name = "Méthode de paiement")]
        public string PaymentMethod { get; set; }

        public float TotalAmount { get; set; }
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
    }

    public class CartItemViewModel
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
        public float Total => Price * Quantity;
    }
}