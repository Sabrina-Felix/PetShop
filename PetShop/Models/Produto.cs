using System.ComponentModel.DataAnnotations;

namespace PetShop.Models
{
    public class Produto
    {
        public Guid ProdutoId { get; set; }
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [MinLength(5, ErrorMessage = "O nome deve ter no mínimo 5 caracteres")]
        public string ProdutoNome { get; set; }
        public Guid CategoriaId { get; set; }
       
        public Categoria? Categoria { get; set; }
        [Required(ErrorMessage = "O campo Preço Unitário é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage ="O valor unitário deve ser positivo ou zero.")]
        
        public decimal PrecoUnitario { get; set; }
        [Required(ErrorMessage ="O campo Estoque Mínimo é obrigatório.")]

        public int EstoqueMinimo { get; set; }
        [Required(ErrorMessage ="O campo Estoque Atual é obrigatório.")]
        public int EstoqueAtual {  get; set; }
        
   
    }
}
