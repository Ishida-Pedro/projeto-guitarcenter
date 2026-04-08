using System.ComponentModel.DataAnnotations;

namespace crudcomdb.Models;

public class Guitarra
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O modelo é obrigatório")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A marca é obrigatória")]
    public string Marca { get; set; } = string.Empty;

    // Campos técnicos para guitarras elétricas
    public string PerfilBraco { get; set; } = string.Empty;  
    public string Escala { get; set; } = string.Empty;       
    public string MaterialBraco { get; set; } = string.Empty; 
    public string MadeiraCorpo { get; set; } = string.Empty;  

    public string ImagemUrl { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero")]
    public decimal Preco { get; set; }

    // Relacionamento com Categoria (essencial para o Entity Framework)
    [Required(ErrorMessage = "A categoria é obrigatória")]
    public int CategoriaId { get; set; }
    
    public Categoria? Categoria { get; set; }
}