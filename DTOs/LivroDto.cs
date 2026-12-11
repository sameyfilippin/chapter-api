using System.ComponentModel.DataAnnotations;

namespace Chapter.API.DTOs;

public class LivroDto
{
    [Required(ErrorMessage = "O titulo e obrigatorio.")]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? QuantidadePaginas { get; set; }

    public bool? Disponivel { get; set; }
}
