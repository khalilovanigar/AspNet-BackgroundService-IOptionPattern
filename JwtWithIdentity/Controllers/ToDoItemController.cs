using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.Entities.Concretes;
using Microsoft.AspNetCore.Mvc;

namespace JwtWithIdentity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoItemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ToDoItemController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddItem([FromBody] ToDoItem item)
        {
            if (item == null)
                return BadRequest("Item bos ola bilmez");

            await _context.ToDoItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return Ok("ToDoItem elave olundu");
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var items = _context.ToDoItems.ToList();
            return Ok(items);
        }
    }
}