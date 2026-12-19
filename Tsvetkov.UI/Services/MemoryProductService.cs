using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Tsvetkov.UI.Services
{
    public class MemoryProductService : IProductService
    {
        List<Dancer> _dancers;
        List<Category> _categories;
        IConfiguration _config;

        public MemoryProductService(
     [FromServices] IConfiguration config,
     ICategoryService categoryService)
        {
            _config = config;

            _categories = categoryService.GetCategoryListAsync()
                .Result
                .Data;

            SetupData();
        }

        private void SetupData()
        {
            _dancers = new List<Dancer>
    {
        new Dancer
        {
            Id = 1,
            Name = "Иван",
            Surname = "Иванов",
            Height = 165,
            Age = 14,
            CategoryId = _categories.Find(c =>
                c.NormalizedName.Equals("juniors")).Id,
                Description = "Танцор группы Juniors",
Image = "/images/dancer1.png",
        },
        new Dancer
        {
            Id = 2,
            Name = "Анна",
            Surname = "Петрова",
            Height = 140,
            Age = 10,
            CategoryId = _categories.Find(c =>
                c.NormalizedName.Equals("juveniles")).Id,
                // Второй танцор
Description = "Танцор группы Juveniles",
Image = "/images/dancer2.png",
        },
        new Dancer
        {
            Id = 3,
            Name = "Максим",
            Surname = "Сидоров",
            Height = 180,
            Age = 21,
            CategoryId = _categories.Find(c =>
                c.NormalizedName.Equals("open-class")).Id,
                // Третий танцор
Description = "Танцор группы Open Class",
Image = "/images/dancer3.png",
        },
        new Dancer
        {
            Id = 4,
            Name = "Мария",
            Surname = "Смирнова",
            Height = 120,
            Age = 7,
            CategoryId = _categories.Find(c =>
                c.NormalizedName.Equals("kids")).Id,
                // Четвёртый танцор
Description = "Танцор группы Kids",
Image = "/images/dancer4.png",
        }
    };
        }

        //throw new Это временные заглушки.
        public Task<ResponseData<Dancer>> CreateProductAsync(Dancer product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Dancer>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }



        public Task<ResponseData<ListModel<Dancer>>> GetProductListAsync(
     string? categoryNormalizedName, int pageNo = 1)
        {
            var result = new ResponseData<ListModel<Dancer>>();

            int? categoryId = null;

            if (categoryNormalizedName != null)
                categoryId = _categories.Find(c =>
                    c.NormalizedName.Equals(categoryNormalizedName))?.Id;

            var data = _dancers
                .Where(d => categoryId == null ||
                    d.CategoryId.Equals(categoryId))
                .ToList();

            int itemsPerPage = _config.GetValue<int>("ItemsPerPage");

            int totalPages = (int)Math.Ceiling(
                (double)data.Count / itemsPerPage);

            var items = data
                .Skip((pageNo - 1) * itemsPerPage)
                .Take(itemsPerPage)
                .ToList();

            result.Data = new ListModel<Dancer>()
            {
                Items = items,
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет танцоров в выбранной группе";
            }

            return Task.FromResult(result);
        }






        public Task UpdateProductAsync(int id, Dancer product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
