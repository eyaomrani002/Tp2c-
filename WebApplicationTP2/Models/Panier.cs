// Dans Models/Panier.cs
using System.ComponentModel.DataAnnotations;

namespace WebApplicationTP2.Models
{
    public class Panier
    {
        public int PanierId { get; set; }
        public string UserId { get; set; }
    }
}