using System.ComponentModel.DataAnnotations;

namespace Bookweb.Models
{
    public class CreateBookViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Author is required")]
        public string Author { get; set; }
    }
}
