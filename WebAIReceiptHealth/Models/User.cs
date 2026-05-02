using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAIReceiptHealth.Models
{
    public class User
    {
        [Key]
        public string Login { get; set; } = string.Empty;
        public List<ReceiptRecord> Records { get; set; } = new();
    }

    public class ReceiptRecord
    {
        //заголовки в таблице
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime ScanDate { get; set; }
        public string ExtractedText { get; set; } = string.Empty;
    }
}