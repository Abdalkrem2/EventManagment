using System.ComponentModel.DataAnnotations;

namespace EventManagement.API.Models
{
    public class Event
    {
        public int Id {  get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        [Required]
        public string Location { get; set; }=string.Empty;
        public string Description { get; set; }= string.Empty;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }   //Navigation Property

    }
}
