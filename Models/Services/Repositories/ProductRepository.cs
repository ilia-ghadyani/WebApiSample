using Microsoft.EntityFrameworkCore;
using WebApiSample.ApplicationServices.Dtos.ProductDtos;
using WebApiSample.Models.DomainModels.ProductAggregates;
using WebApiSample.Models.Services.Contracts;

namespace WebApiSample.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public ProductRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            try
            {
                _projectDbContext.Add(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            try
            {
                _projectDbContext.Update(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- SelectProductById() -]
        public async Task<Product?> SelectProductById(GetProductByIdDto getProductByIdDto)
        {
            ArgumentNullException.ThrowIfNull(getProductByIdDto);

            try
            {
                var Product = await _projectDbContext.Product.FindAsync(getProductByIdDto.Id);
                return Product;
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            try
            {
                _projectDbContext.Remove(product);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- SelectAll() -]
        public async Task<List<Product>> SelectAll()
        {
            try
            {
                return await _projectDbContext.Product.ToListAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
    }
}
