using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography;
using WebAIReceiptHealth.Data;
using WebAIReceiptHealth.Models;
using Microsoft.AspNetCore.Http;
using WebAIReceiptHealth.Services;

namespace WebAIReceiptHealth.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        private readonly EncryptionService _encryption;
        private readonly OcrService _ocr;
        private readonly AiService _ai;

        public IndexModel(AppDbContext db, EncryptionService enc, OcrService ocr, AiService ai)
        {
            _db = db; _encryption = enc; _ocr = ocr; _ai = ai;
        }

        [BindProperty] public string? EncryptedLogin { get; set; }
        public string? CurrentLogin { get; set; }
        public string? AiResponse { get; set; }

        public async Task OnGetAsync() //изначально тут был await, но тк работает не стоит менять
        {
            if (TempData["AiResult"] != null)
            {
                AiResponse = TempData["AiResult"] as string;
            }
            var cookie = Request.Cookies["UserLogin"]; //печеньки с логином
            if (!string.IsNullOrEmpty(cookie))
            {
                try {
                    CurrentLogin = _encryption.Decrypt(cookie);
                    EncryptedLogin = cookie;
                } catch { 
                    Response.Cookies.Delete("UserLogin");
                }
            }
        }

        public async Task<IActionResult> OnPostLoginAsync(string login)
        {
            var encrypted = _encryption.Encrypt(login);
            Response.Cookies.Append("UserLogin", encrypted, new CookieOptions { HttpOnly = true, Secure = true }); //запись логина в печенек

            var user = await _db.Users.FindAsync(login);
            if (user == null)
            {
                _db.Users.Add(new User { Login = login });
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUploadReceiptAsync(IFormFile receiptFile, string encryptedLogin)
        {
            EncryptedLogin = encryptedLogin;
            var login = _encryption.Decrypt(encryptedLogin);

            if (receiptFile != null)
            {
                var user = await _db.Users.FindAsync(login);
                if (user == null)
                {
                    user = new User { Login = login };
                    _db.Users.Add(user);
                    await _db.SaveChangesAsync();
                }

                using var stream = receiptFile.OpenReadStream();
                var text = await _ocr.ProcessReceiptAsync(stream);

                _db.ReceiptRecords.Add(new ReceiptRecord
                {
                    UserId = login,
                    ScanDate = DateTime.Now,
                    ExtractedText = text
                });

                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostGenerateAIAsync(string encryptedLogin)
        {
            EncryptedLogin = encryptedLogin;
            var login = _encryption.Decrypt(encryptedLogin);
            var result = await _ai.GenerateAdviceAsync(login);
            TempData["AiResult"] = result;
            return RedirectToPage();
        }

        public IActionResult OnPostLogoutAsync()
        {
            Response.Cookies.Delete("UserLogin"); //удаляем логин из печенек при выходе
            return RedirectToPage();
        }
    }
}