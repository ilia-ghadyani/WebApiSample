using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.PersonDtos
{
    public class DeletePersonDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
