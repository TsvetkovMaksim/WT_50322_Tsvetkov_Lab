using Tsvetkov.API.Data;
using Tsvetkov.API.Services;
using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Tsvetkov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DancersController(AppDbContext context, ImageStorage imageStorage) : ControllerBase
    {
        // GET: api/dancers?category=houses&pageNo=1&pageSize=3
        [HttpGet]
        public async Task<ActionResult<ResponseData<ListModel<Dancer>>>> GetDancers(
            string? category, int pageNo = 1, int pageSize = 3)
        {
            var result = new ResponseData<ListModel<Dancer>>();
            if (pageNo < 1 || pageSize < 1)
            {
                result.Success = false;
                result.ErrorMessage = "Номер и размер страницы должны быть больше нуля.";
                return BadRequest(result);
            }

            var data = context.Dancers.AsNoTracking().Include(b => b.Category)
                .Where(b => string.IsNullOrEmpty(category)
                    || b.Category!.NormalizedName == category);
            int count = await data.CountAsync();
            if (count == 0)
            {
                result.Data = new ListModel<Dancer>();
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
                return result;
            }

            int totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (pageNo > totalPages)
                pageNo = totalPages;

            result.Data = new ListModel<Dancer>
            {
                Items = await data.OrderBy(b => b.Id)
                    .Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };
            return result;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Dancer>> GetDancer(int id)
        {
            var dancer = await context.Dancers.AsNoTracking()
                .Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
            return dancer == null ? NotFound() : dancer;
        }

        [HttpPost]
        public async Task<ActionResult<Dancer>> PostDancer(Dancer dancer)
        {
            if (dancer.Id != 0)
                return BadRequest("Id нового объекта назначается базой данных.");
            if (!await context.Categories.AnyAsync(c => c.Id == dancer.CategoryId))
                return BadRequest("Категория не найдена.");

            dancer.Category = null;
            context.Dancers.Add(dancer);
            await context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDancer), new { id = dancer.Id }, dancer);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutDancer(int id, Dancer dancer)
        {
            if (id != dancer.Id)
                return BadRequest();
            if (!await context.Categories.AnyAsync(c => c.Id == dancer.CategoryId))
                return BadRequest("Категория не найдена.");

            dancer.Category = null;
            context.Entry(dancer).State = EntityState.Modified;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.Dancers.AnyAsync(b => b.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        // POST api/dancers/5 — multipart form-data с полем image.
        [HttpPost("{id:int}")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult<Dancer>> SaveImage(int id, IFormFile image)
        {
            var dancer = await context.Dancers.FindAsync(id);
            if (dancer == null) return NotFound();
            var name = await imageStorage.SaveAsync(image);
            if (name == null) return BadRequest("Выберите PNG, JPEG, GIF или WebP размером до 5 МБ.");
            var oldImage = dancer.Image;
            var url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/Images/{name}";
            dancer.Image = url;
            try { await context.SaveChangesAsync(); }
            catch
            {
                imageStorage.Delete(url, Request.Host);
                throw;
            }
            if (oldImage != null && !await context.Dancers.AnyAsync(b => b.Image == oldImage))
                imageStorage.Delete(oldImage, Request.Host);
            return Ok(dancer);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDancer(int id)
        {
            var dancer = await context.Dancers.FindAsync(id);
            if (dancer == null)
                return NotFound();
            var oldImage = dancer.Image;
            context.Dancers.Remove(dancer);
            await context.SaveChangesAsync();
            if (oldImage != null && !await context.Dancers.AnyAsync(b => b.Image == oldImage))
                imageStorage.Delete(oldImage, Request.Host);
            return NoContent();
        }
    }
}
