using System.ComponentModel.DataAnnotations;

namespace WebApiSample.ApplicationServices.Dtos.ProductDtos
{
    public class PutProductDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Title { get; set; }

        [Required]
        [MaxLength(100)]
        public string DescriptionRecord { get; set; }

        [Required]
        [Range(0.01, 1000000)]
        public decimal UnitPrice { get; set; }
    }
}
