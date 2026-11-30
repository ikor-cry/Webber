using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Webber.Models;

namespace Webber.Controllers
{
    [ApiController]
    [Route("api/LostItems")]
    public class LostItemsController : ControllerBase
    {
        // Общий список для запросов; хранится до перезапуска сервера.
        private static readonly List<LostItem> items = new()
    {
        new() { Id = 1, Name = "Ключи", Place = "Аудитория 205" },
        new() { Id = 2, Name = "Флешка", Place = "Библиотека" },
        new() { Id = 3, Name = "Наушники", Place = "Столовая" },
        new() { Id = 4, Name = "Студенческий билет", Place = "Холл" }
    };

        // 1. Получить все вещи (GET /api/lostitems)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(items);
        }

        // 2. Создать новую вещь (POST /api/lostitems)
        [HttpPost]
        public IActionResult Add([FromBody] LostItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Place)) return StatusCode(405, "название не может быть пустым");
            item.Id = items.Max(x => x.Id) + 1;
            items.Add(item);
            return StatusCode(201, item);
        }

        // === ЗАДАНИЯ 6 И 7 (СДЕЛАНО) ===

        // 3. Получить вещь по ID (GET /api/lostitems/2)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound(); // 404
            return Ok(item); // 200
        }

        // 4. Удалить вещь по ID (DELETE /api/lostitems/2)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound(); // 404

            items.Remove(item);
            return NoContent(); // 204
        }

        [HttpGet("search")]
        public IActionResult PlaceFind([FromQuery] string place)
        {
            if (string.IsNullOrEmpty(place)) return Ok(new List<LostItem>());

            var result = items.Where(s => s.Place == place).ToList();
            return Ok(result);
        }
        [HttpPatch("{id}/return")]
        public IActionResult ReturnItem(int id)
        {
            var item = items.FirstOrDefault(s=>s.Id == id);
            if (item == null) return NotFound();

            item.IsReturned = true;
            return Ok(item);
        }
    }
}
