using SQLite;
using System;

namespace WordEditor.Models
{
    [Table("Documents")]
    public class Document
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(255)]
        public string Title { get; set; } = "Untitled Document";

        public string HtmlContent { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastModified { get; set; } = DateTime.UtcNow;
    }
}
