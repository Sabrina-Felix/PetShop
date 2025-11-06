using System.ComponentModel.DataAnnotations;

namespace PetShop.Models
{
    public class MovimentacaoEstoque
    {
        public Guid MovimentacaoEstoqueId { get; set; }
        public string? TipoMovimentacao { get; set; }

        [Required(ErrorMessage = "O campo Data de Movimentação é obrigatório.")]
        public DateTime? DataMovimentacao { get; set; }
        
        public Guid ProdutoId { get; set; }
        public Produto? Produto { get; set; }
        
        [Required(ErrorMessage ="O campo Quantidade é obrigatório.")]
        [Range(0, Int32.MaxValue, ErrorMessage ="A quantidade deve ser positivo ou zero.")]
        public int Quantidade { get; set; }
        
        [Required(ErrorMessage = "O campo Preço Unitário é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "O Preço Unitário deve ser positivo ou zero.")]
        
        public decimal ValorUnitario { get; set; }
        
        public string? UsuarioId { get; set; }
    }
}
