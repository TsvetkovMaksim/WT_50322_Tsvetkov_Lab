using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;

namespace Tsvetkov.UI.Services
{
    public class ApiProductService(HttpClient httpClient, IConfiguration config) : IProductService
    {
        public async Task<ResponseData<ListModel<Dancer>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var queryData = new Dictionary<string, string?>
            {
                ["pageNo"] = pageNo.ToString(),
                ["pageSize"] = config.GetValue<int>("ItemsPerPage").ToString()
            };
            if (!string.IsNullOrEmpty(categoryNormalizedName))
                queryData.Add("category", categoryNormalizedName);
            var query = QueryString.Create(queryData);

            try
            {
                using var result = await httpClient.GetAsync(httpClient.BaseAddress + query.Value);
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadFromJsonAsync<ResponseData<ListModel<Dancer>>>();
                    if (response != null)
                        return response;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            catch (System.Text.Json.JsonException) { }

            return new ResponseData<ListModel<Dancer>>
            {
                Success = false, ErrorMessage = "Ошибка чтения API. Проверьте запуск Tsvetkov.API."
            };
        }

        public async Task<ResponseData<Dancer>> GetProductByIdAsync(int id)
        {
            try
            {
                using var result = await httpClient.GetAsync(id.ToString());
                if (result.IsSuccessStatusCode)
                {
                    var dancer = await result.Content.ReadFromJsonAsync<Dancer>();
                    if (dancer != null)
                        return new ResponseData<Dancer> { Data = dancer };
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            catch (System.Text.Json.JsonException) { }
            return new ResponseData<Dancer> { Success = false, ErrorMessage = "Объект не найден или API недоступен." };
        }

        // В этой работе контроллеры API принимают JSON. Передача файлов будет добавлена отдельно.
        public async Task<ResponseData<Dancer>> CreateProductAsync(Dancer product, IFormFile? formFile)
        {
            if (formFile != null)
                return new ResponseData<Dancer> { Success = false, ErrorMessage = "Загрузка файлов через API пока не реализована." };
            using var result = await httpClient.PostAsJsonAsync(string.Empty, product);
            if (result.IsSuccessStatusCode)
            {
                var dancer = await result.Content.ReadFromJsonAsync<Dancer>();
                if (dancer != null)
                    return new ResponseData<Dancer> { Data = dancer };
            }
            return new ResponseData<Dancer> { Success = false, ErrorMessage = "Ошибка создания объекта через API." };
        }

        public async Task UpdateProductAsync(int id, Dancer product, IFormFile? formFile)
        {
            if (formFile != null)
                throw new NotSupportedException("Загрузка файлов через API пока не реализована.");
            using var result = await httpClient.PutAsJsonAsync(id.ToString(), product);
            result.EnsureSuccessStatusCode();
        }

        public async Task DeleteProductAsync(int id)
        {
            using var result = await httpClient.DeleteAsync(id.ToString());
            result.EnsureSuccessStatusCode();
        }
    }
}
