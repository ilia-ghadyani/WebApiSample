using WebApiSample.ApplicationServices.Dtos.ProductDtos;
using WebApiSample.Models.DomainModels.ProductAggregates;

namespace WebApiSample.Models.Services.Contracts
{
    public interface IProductRepository
    {
        Task Insert(Product product);
        Task Update(Product product);
        Task<Product?> SelectProductById(GetProductByIdDto getProductByIdDto);
        Task Delete(Product product);
        Task<List<Product>> SelectAll();
    }
}
