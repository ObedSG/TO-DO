namespace TO_DO_LIST.Dtos;

public class TodoDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public bool Completado { get; set; } = false;
    public DateOnly FechaCreacion { get; set; }
}
