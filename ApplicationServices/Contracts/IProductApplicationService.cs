using WebApiSample.ApplicationServices.Dtos.ProductDtos;

namespace WebApiSample.ApplicationServices.Contracts
{
    public interface IProductApplicationService
    {
        Task<GetProductDto> Post(PostProductDto postProductDto);
        Task<GetProductDto?> Put(PutProductDto putProductDto);
        Task<GetProductDto?> Delete(DeleteProductDto deleteProductDto);
        Task<GetProductDto?> GetById(GetProductByIdDto getProductByIdDto);
        Task<List<GetProductDto>> GetAll();
    }
}
