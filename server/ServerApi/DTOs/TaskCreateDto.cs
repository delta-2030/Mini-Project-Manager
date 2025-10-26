using System.ComponentModel.DataAnnotations;

namespace ServerApi.DTOs
{
    public class TaskCreateDto
    {
        [Required, StringLength(200)]
        public string Title { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
