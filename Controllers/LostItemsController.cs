using _246K_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _246K_API.Controllers
{
    [ApiController]                 // контроллер предназначен для Web API
    [Route("api/[controller]")]    // адрес: /api/lostitems
    public class LostItemsController : ControllerBase
    {
        // Общий список для запросов; хранится до перезапуска сервера.
        private static List<LostItem> items = new()
    {
        new() { Id = 1, Name = "Ключи", Place = "Аудитория 205" },
        new() { Id = 2, Name = "Флешка", Place = "Библиотека" },
        new() { Id = 3, Name = "Наушники", Place = "Столовая" },
        new() { Id = 4, Name = "Студенческий билет", Place = "Холл" }
    };

        [HttpGet]                    // GET /api/lostitems
        public IActionResult GetAll()
        {
            return Ok(items);        // HTTP 200 и список в формате JSON
        }

        [HttpGet("{id:int}")]

        public IActionResult GetById(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]                   // POST /api/lostitems
        public IActionResult Add([FromBody] LostItem item)
        {
            // Сервер сам назначает ID: следующий после максимального.
            item.Id = items.Count == 0 ? 1 : items.Max(x => x.Id) + 1;
            items.Add(item);         // добавляем объект в память сервера
            return StatusCode(201, item); // HTTP 201 и созданный объект

        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteItem(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return BadRequest();

            items.Remove(item);
            return NoContent();
        }

    }
}