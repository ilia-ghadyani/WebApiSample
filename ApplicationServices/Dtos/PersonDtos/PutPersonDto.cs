using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.PersonDtos
{
    public class PutPersonDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(30)]
        public string LastName { get; set; }
    }
}
