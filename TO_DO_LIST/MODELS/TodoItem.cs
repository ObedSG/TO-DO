using System.ComponentModel.DataAnnotations;

namespace TO_DO_LIST.modelos;

public class TodoItem
{

    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [MinLength(2)]
    public string Titulo { get; set; } = "";

    
    public bool Completado { get; set; } = false;



    public DateOnly FechaCreacion { get; set; } = DateOnly.FromDateTime(DateTime.Now);


}