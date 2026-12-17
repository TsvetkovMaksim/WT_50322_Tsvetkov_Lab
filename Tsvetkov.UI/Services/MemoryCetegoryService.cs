using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;

namespace Tsvetkov.UI.Services
{
    public class MemoryCategoryService : ICategoryService
    {
        public Task<ResponseData<List<Category>>>
    GetCategoryListAsync()
        {
            var categories = new List<Category>
            {
                new Category
                {
                    Id = 1,
                    Name = "Juniors",
                    NormalizedName = "juniors"
                },
                new Category
                {
                    Id = 2,
                    Name = "Juveniles",
                    NormalizedName = "juveniles"
                },
                new Category
                {
                    Id = 3,
                    Name = "OpenClass",
                    NormalizedName = "open-class"
                },
                new Category
                {
                    Id = 4,
                    Name = "- Kids",
                    NormalizedName = "kids"
                }
            };

            var result = new ResponseData<List<Category>>();
            result.Data = categories;
            return Task.FromResult(result);
        }
    }
}
