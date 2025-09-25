using System.ComponentModel.DataAnnotations;

namespace ControleFuncionarios.Application.DTOs
{
    public class UpdateFuncionarioDto
    {
        [Required(ErrorMessage = "O ID é obrigatório.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O cargo é obrigatório.")]
        [StringLength(50, ErrorMessage = "O cargo deve ter no máximo 50 caracteres.")]
        public string Cargo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O departamento é obrigatório.")]
        [StringLength(50, ErrorMessage = "O departamento deve ter no máximo 50 caracteres.")]
        public string Departamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de contratação é obrigatória.")]
        [DataType(DataType.Date, ErrorMessage = "Formato de data inválido.")]
        public DateTime DataContratacao { get; set; }
    }
}