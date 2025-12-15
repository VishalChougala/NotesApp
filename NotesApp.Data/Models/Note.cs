using System;
using System.ComponentModel.DataAnnotations;

namespace NotesApp.Data.Models
{
    public class Note
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Data { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedDate { get; set; }
    }
}
