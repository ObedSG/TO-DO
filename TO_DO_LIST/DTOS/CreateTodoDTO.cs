using System.ComponentModel.DataAnnotations;

namespace TO_DO_LIST.Dtos;

public class CreateTodoDTO
{

    [Required]
    [MaxLength(100)]
    [MinLength(2)]
    public string titulo { get; set; } = "";


    
        


}
