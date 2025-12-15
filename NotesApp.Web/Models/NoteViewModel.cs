using System.ComponentModel.DataAnnotations;

namespace NotesApp.Web.Models
{
    public class NoteViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Content { get; set; }
    }
}
