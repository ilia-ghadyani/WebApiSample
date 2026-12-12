using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApiSample.ApplicationServices.Contracts;
using WebApiSample.ApplicationServices.Dtos.ProductDtos;
using WebApiSample.ResponseFramework;

namespace WebApiSample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductApplicationService _productApplicationService;

        #region [- Ctor() -]
        public ProductController(IProductApplicationService productApplicationService)
        {
            _productApplicationService = productApplicationService;
        }
        #endregion

        #region [- PostProduct() -]

        [HttpPost("PostProduct")]
        public async Task<IActionResult> PostProduct([FromBody] PostProductDto postProductDto)
        {
            if (postProductDto == null || !ModelState.IsValid)
            {
                var errorResponse = new Response<object?>(
                    isSuccessful: false,
                    message: "Validation failed.",
                    errorMessage: "Please check the submitted values.",
                    result: null,
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _productApplicationService.Post(postProductDto);

            var response = new Response<GetProductDto>(
                result: result,
                isSuccessful: true,
                message: "Product created successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.Created);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- PutProduct() -]

        [HttpPut("PutProduct")]
        public async Task<IActionResult> PutProduct([FromBody] PutProductDto putProductDto)
        {
            if (putProductDto == null || !ModelState.IsValid || putProductDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Product data.",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _productApplicationService.Put(putProductDto);

            if (result is null)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Product was not found.",
                    httpStatusCode: HttpStatusCode.NotFound);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var response = new Response<GetProductDto>(
                result: result,
                isSuccessful: true,
                message: "Product updated successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- DeleteProduct() -]

        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromBody] DeleteProductDto deleteProductDto)
        {
            if (deleteProductDto == null || !ModelState.IsValid || deleteProductDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Product data.",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _productApplicationService.Delete(deleteProductDto);

            if (result is null)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Product was not found.",
                    httpStatusCode: HttpStatusCode.NotFound);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var response = new Response<GetProductDto>(
                result: result,
                isSuccessful: true,
                message: "Product deleted successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- GetProductById() -]

        [HttpGet("GetProductById")]
        public async Task<IActionResult> GetProductById(
            [FromBody] GetProductByIdDto getProductByIdDto)
        {
            if (getProductByIdDto == null || !ModelState.IsValid || getProductByIdDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Product Id.",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _productApplicationService.GetById(getProductByIdDto);

            if (result is null)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Product was not found.",
                    httpStatusCode: HttpStatusCode.NotFound);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var response = new Response<GetProductDto>(
                result: result,
                isSuccessful: true,
                message: "Product retrieved successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- GetAllProduct() -]

        [HttpGet("GetAllProduct")]
        public async Task<IActionResult> GetAllProduct()
        {
            var result = await _productApplicationService.GetAll();

            var response = new Response<List<GetProductDto>>(
                result: result,
                isSuccessful: true,
                message: result.Any()
                    ? "Products retrieved successfully."
                    : "No products found.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion
    }
}