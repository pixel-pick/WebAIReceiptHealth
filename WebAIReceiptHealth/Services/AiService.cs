using System.Text;
using System.Text.Json;
using WebAIReceiptHealth.Models;
using WebAIReceiptHealth.Data;
using Microsoft.EntityFrameworkCore;

namespace WebAIReceiptHealth.Services
{
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _db;

        public AiService(HttpClient httpClient, AppDbContext db)
        {
            _httpClient = httpClient;
            _db = db;
        }

        public async Task<string> GenerateAdviceAsync(string login) //генерация совета
        {
            var records = await _db.ReceiptRecords
                .Where(r => r.UserId == login)
                .Select(r => r.ExtractedText)
                .ToListAsync();

            string allData = string.Join("\n", records);
            if (string.IsNullOrEmpty(allData)) return "Данных для анализа пока нет.";
            //промпт для ии, mvp версия, для полной можно сделать модульным
            var prompt = $"Вот сырые, но очищенные данные из чека. Проанализируй их и извлеки список покупок, цены и названия продуктов. На основе данных посоветуй что стоит убрать, заменить для более здорового питания. Ответ должен быть на русском и без особых форматов, только текст. [Сырые данные: {allData}]";
            Console.WriteLine(allData);
            var requestBody = new
            {
                model = "gemma4:e2b",//название модели из ollama
                prompt = prompt,
                stream = false //потому что вывод разом
            };

            try //проверка ответа
            {
                var response = await _httpClient.PostAsJsonAsync("http://localhost:11434/api/generate", requestBody);

                if (!response.IsSuccessStatusCode)
                    return $"Ошибка Ollama: {response.StatusCode}";

                var content = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(content);

                if (doc.RootElement.TryGetProperty("response", out var responseProperty))
                {
                    return responseProperty.GetString() ?? "Пустой ответ от ИИ";
                }

                return "Не удалось найти поле 'response' в ответе Ollama";
            }
            catch (Exception ex)
            {
                return $"Ошибка при запросе к ИИ: {ex.Message}";
            }
        }
    }
}