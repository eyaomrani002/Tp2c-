using System.ComponentModel.DataAnnotations;

namespace WebApplicationTP2.ViewModels
{
    public class EditRoleViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Le nom du rôle est requis")]
        [Display(Name = "Nom du rôle")]
        public string RoleName { get; set; }

        public List<string> Users { get; set; } = new List<string>();
    }
}