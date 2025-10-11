// Dans Models/Order.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationTP2.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Address { get; set; }

        public float TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }

        // Lien avec l'utilisateur Identity
        public string UserId { get; set; }

        // Liste des articles de la commande
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}