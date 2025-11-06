using System.ComponentModel.DataAnnotations;

namespace PetShop.Models
{
    public class Categoria
    {
        public Guid CategoriaId { get; set; }
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [MinLength(5,ErrorMessage ="O nome deve ter no mínimo 5 caracteres")]
        public string CategoriaName { get; set; }   
    }
}
