using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TO_DO_LIST.DATA;
using TO_DO_LIST.Dtos;
using TO_DO_LIST.modelos;

namespace TO_DO_LIST.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoController : ControllerBase
{

    private readonly AppDbContext _context;

    public TodoController(AppDbContext contex)
    {
        _context = contex;
    }



    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var todos = await _context.TodoItems.ToListAsync();

        return Ok(todos);
    }



    [HttpGet("{id}")]
    public async Task<IActionResult> GetByID(int id)
    {
        var todo = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
        if (todo == null)
            return NotFound();

        return Ok(todo);

    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoDTO itemDTO)
    {


        if (itemDTO == null)
            return BadRequest();
        
        var todoItem= new TodoItem
        {
           Titulo= itemDTO.titulo,
              Completado= false,
                FechaCreacion= DateOnly.FromDateTime(DateTime.Now)
         };

        _context.TodoItems.Add(todoItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByID), new {id =todoItem.Id }, todoItem);


    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDTO updateDTO)
    {
        var item = await _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);

        if (item == null)
            return NotFound();
        if (updateDTO.Titulo != null)
            item.Titulo = updateDTO.Titulo; // Actualizar solo si no es nulo de lo contrario mantener el valor existente
        if (updateDTO.Completado != null)
            item.Completado = updateDTO.Completado.Value; // Actualizar solo si no es nulo de lo contrario mantener el valor existente
        item.FechaCreacion = DateOnly.FromDateTime(DateTime.Now);


        _context.TodoItems.Update(item);
        await _context.SaveChangesAsync();

        return NoContent();


    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete (int id)
    {
        var item = await _context.TodoItems.FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
            return NotFound();

        _context.Remove(item);
        await _context.SaveChangesAsync();

        return Ok();

    }









 }
