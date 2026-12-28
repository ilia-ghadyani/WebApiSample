using WebApiSample.ApplicationServices.Contracts;
using WebApiSample.ApplicationServices.Dtos.ProductDtos;
using WebApiSample.Models.DomainModels.ProductAggregates;
using WebApiSample.Models.Services.Contracts;

namespace WebApiSample.ApplicationServices.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        private readonly IProductRepository _productRepository;

        #region [- Ctor() -]
        public ProductApplicationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task<GetProductDto> Post(PostProductDto postProductDto)
        {
            ArgumentNullException.ThrowIfNull(postProductDto);

            var product = new Product
            {
                Title = postProductDto.Title,
                DescriptionRecord = postProductDto.DescriptionRecord,
                UnitPrice = postProductDto.UnitPrice,
            };
            await _productRepository.Insert(product);

            var getProductDto = new GetProductDto
            {
                Title = product.Title,
                DescriptionRecord = product.DescriptionRecord,
                UnitPrice = product.UnitPrice,
            };
            return getProductDto;
        }
        #endregion

        #region [- Put() -]
        public async Task<GetProductDto?> Put(PutProductDto putProductDto)
        {
            ArgumentNullException.ThrowIfNull(putProductDto);

            var product = new Product
            {
                Id = putProductDto.Id,
            };
            var existProduct = await _productRepository.SelectProductById(product);

            if (existProduct is null)
            {
                return null;
            }
            existProduct.Title = putProductDto.Title;
            existProduct.DescriptionRecord = putProductDto.DescriptionRecord;
            existProduct.UnitPrice = putProductDto.UnitPrice;

            await _productRepository.Update(existProduct);

            var getProductDto = new GetProductDto
            {
                Title = existProduct.Title,
                DescriptionRecord = existProduct.DescriptionRecord,
                UnitPrice = existProduct.UnitPrice,
            };
            return getProductDto;
        }
        #endregion

        #region [- Delete() -]
        public async Task<GetProductDto?> Delete(DeleteProductDto deleteProductDto)
        {
            ArgumentNullException.ThrowIfNull(deleteProductDto);

            var product = new Product
            {
                Id = deleteProductDto.Id,
            };
            var existProduct = await _productRepository.SelectProductById(product);

            if (existProduct is null)
            {
                return null;
            }
            await _productRepository.Delete(existProduct);

            var getProductDto = new GetProductDto
            {
                Title = existProduct.Title,
                DescriptionRecord = existProduct.DescriptionRecord,
                UnitPrice = existProduct.UnitPrice,
            };
            return getProductDto;
        }
        #endregion

        #region [- GetById() -]
        public async Task<GetProductDto?> GetById(GetProductByIdDto getProductByIdDto)
        {
            ArgumentNullException.ThrowIfNull(getProductByIdDto);

            var product = new Product
            {
                Id = getProductByIdDto.Id,
            };

            var existProduct = await _productRepository.SelectProductById(product);

            if (existProduct is null)
            {
                return null;
            }

            var getProductDto = new GetProductDto
            {
                Title = existProduct.Title,
                DescriptionRecord = existProduct.DescriptionRecord,
                UnitPrice = existProduct.UnitPrice
            };
            return getProductDto;
        }
        #endregion

        #region [- GetAll() -]
        public async Task<List<GetProductDto>> GetAll()
        {
            var products = await _productRepository.SelectAll();
            var getProductDtos = new List<GetProductDto>();
            foreach (var item in products)
            {
                var getProductDto = new GetProductDto()
                {
                    Title = item.Title,
                    DescriptionRecord = item.DescriptionRecord,
                    UnitPrice = item.UnitPrice,
                };
                getProductDtos.Add(getProductDto);
            }
            return getProductDtos;
        }
        #endregion
    }
}
