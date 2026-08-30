using System.ComponentModel.DataAnnotations;

namespace EventManagement.API.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="You must Add a name")]
        public string Name { get; set; } = string.Empty;
    }
}
