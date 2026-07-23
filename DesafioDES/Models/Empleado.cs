using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DesafioDES.Models;
public class Empleado
{
    [Key]
    public int Id { get; set; } // Código único

    [Required(ErrorMessage = "El nombre del empleado es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "La fecha de contratación es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Contratación")]
    public DateTime FechaContratacion { get; set; }

    [Required(ErrorMessage = "El salario es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 999999999.99, ErrorMessage = "El salario debe ser mayor a cero y no puede ser negativo.")]
    public decimal Salario { get; set; }

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; } // Opcional

    // Clave foránea
    [Required(ErrorMessage = "Debe asignar un departamento.")]
    [Display(Name = "Departamento")]
    public int DepartamentoId { get; set; }

    [ForeignKey("DepartamentoId")]
    public Departamento? Departamento { get; set; }
}