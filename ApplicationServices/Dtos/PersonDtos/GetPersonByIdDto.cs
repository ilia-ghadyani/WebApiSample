using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.PersonDtos
{
    public class GetPersonByIdDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
