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

        public async Task<ResponseData<Dancer>> CreateProductAsync(Dancer product, IFormFile? formFile)
        {
            Dancer? created = null;
            try
            {
                using var result = await httpClient.PostAsJsonAsync(string.Empty, product);
                if (!result.IsSuccessStatusCode)
                    return Failure("Не удалось создать танцора. Проверьте данные и выбранную группу.");
                created = await result.Content.ReadFromJsonAsync<Dancer>();
                if (created == null) return Failure("API вернул пустой ответ при создании танцора.");
                if (formFile != null) created = await SaveImageAsync(created.Id, formFile);
                return new ResponseData<Dancer> { Data = created };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                // Если второй запрос не удался, удаляем незавершённую новую запись.
                if (created != null)
                {
                    try
                    {
                        using var rollback = await httpClient.DeleteAsync(created.Id.ToString());
                        if (!rollback.IsSuccessStatusCode)
                            return Failure($"Танцор создан (Id {created.Id}), но изображение не сохранено. Откройте редактирование.");
                    }
                    catch (Exception rollbackError) when (rollbackError is HttpRequestException or TaskCanceledException)
                    {
                        return Failure($"Проверьте API: танцор мог быть создан (Id {created.Id}). Проверьте список перед повторной попыткой.");
                    }
                }
                return Failure("Не удалось сохранить танцора или изображение. Проверьте запуск API, формат и размер файла.");
            }
        }

        public async Task UpdateProductAsync(int id, Dancer product, IFormFile? formFile)
        {
            using var result = await httpClient.PutAsJsonAsync(id.ToString(), product);
            if (!result.IsSuccessStatusCode)
                throw new HttpRequestException("Не удалось сохранить изменения танцора.");
            if (formFile != null)
            {
                try { await SaveImageAsync(id, formFile); }
                catch (HttpRequestException)
                { throw new HttpRequestException("Данные танцора сохранены, но новое изображение не загружено. Повторите выбор файла."); }
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            using var result = await httpClient.DeleteAsync(id.ToString());
            if (!result.IsSuccessStatusCode)
                throw new HttpRequestException("Не удалось удалить танцора. Проверьте запуск API.");
        }

        private async Task<Dancer> SaveImageAsync(int id, IFormFile image)
        {
            using var content = new MultipartFormDataContent();
            using var stream = new StreamContent(image.OpenReadStream());
            content.Add(stream, "image", Path.GetFileName(image.FileName));
            using var result = await httpClient.PostAsync(id.ToString(), content);
            if (!result.IsSuccessStatusCode)
                throw new HttpRequestException("Не удалось загрузить изображение.");
            return await result.Content.ReadFromJsonAsync<Dancer>()
                ?? throw new HttpRequestException("API не вернул сохранённое изображение.");
        }

        private static ResponseData<Dancer> Failure(string message) => new()
        { Success = false, ErrorMessage = message };
    }
}
