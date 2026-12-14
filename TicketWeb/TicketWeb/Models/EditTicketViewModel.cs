using System.ComponentModel.DataAnnotations;

namespace TicketWeb.Models
{
    public class EditTicketViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Enter a whole number greater than 0")]
        public int UsersAffected { get; set; }
        public string Category { get; set; } = "";
    }
}
