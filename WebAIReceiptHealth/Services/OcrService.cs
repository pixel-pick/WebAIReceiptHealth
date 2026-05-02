using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Text.RegularExpressions;
using Tesseract;
using WebAIReceiptHealth.Data;
using WebAIReceiptHealth.Models;

namespace WebAIReceiptHealth.Services
{
    public class OcrService
    {
        private readonly string _tessDataPath;

        public OcrService(string tessDataPath)
        {
            _tessDataPath = tessDataPath;
        }

        public async Task<string> ProcessReceiptAsync(Stream imageStream)
        {
            string rawText = "";

            //Обработка изображения
            using (var image = await Image.LoadAsync(imageStream))
            {
                image.Mutate(x => x
                .Grayscale()
                .Contrast(2.0f)
                .BinaryThreshold(0.8f));
                using var ms = new MemoryStream();
                await image.SaveAsPngAsync(ms);
                ms.Position = 0;

                using var engine = new TesseractEngine(_tessDataPath, "rus", EngineMode.Default);
                using var img = Pix.LoadFromMemory(ms.ToArray());
                using var page = engine.Process(img);
                rawText = page.GetText();
            }

            //обрезка текста
            return SmartTrimText(rawText);
        }

        private string SmartTrimText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(l => l.Trim())
                       .ToList();

            var cleanLines = lines.Where(l =>
                Regex.IsMatch(l, @"\d") || // Есть цифра
                Regex.IsMatch(l, @"[а-яА-ЯёЁ]") // Есть кириллица
            ).ToList();

            string finalCleanText = string.Join("\n", cleanLines.Select(l =>
                Regex.Replace(l, @"[^а-яА-ЯёЁ\s\.\-\,]", "")
            ));

            return finalCleanText;
        }
    }
}