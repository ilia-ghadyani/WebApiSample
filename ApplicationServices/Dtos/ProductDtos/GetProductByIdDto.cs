using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.ProductDtos
{
    public class GetProductByIdDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
