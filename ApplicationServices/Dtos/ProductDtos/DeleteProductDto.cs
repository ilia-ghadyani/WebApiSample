using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.ProductDtos
{
    public class DeleteProductDto
    {
        [Required]
        public Guid Id { get; set; }
    }
}
