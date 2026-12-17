using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;

namespace Tsvetkov.UI.Services
{
    public interface ICategoryService
    {
        /// <summary> 
        /// Получение списка всех категорий 
        /// </summary> 
        /// <returns></returns> 
        public Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
