using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApiSample.ApplicationServices.Contracts;
using WebApiSample.ApplicationServices.Dtos.PersonDtos;
using WebApiSample.ResponseFramework;

namespace WebApiSample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonApplicationService _personApplicationService;

        #region [- Ctor() -]
        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }
        #endregion

        #region [- Post() -]

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostPersonDto postPersonDto)
        {
            if (postPersonDto == null || !ModelState.IsValid)
            {
                var errorResponse = new Response<object?>(
                    isSuccessful: false,
                    message: "Validation failed.",
                    errorMessage: "Please check the submitted values.",
                    result: null,
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _personApplicationService.Post(postPersonDto);

            var response = new Response<GetPersonDto>(
                result: result,
                isSuccessful: true,
                message: "Person created successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.Created);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- Put() -]

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] PutPersonDto putPersonDto)
        {
            if (putPersonDto == null || !ModelState.IsValid || putPersonDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Person data.",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _personApplicationService.Put(putPersonDto);

            if (result is null)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Person was not found.",
                    httpStatusCode: HttpStatusCode.NotFound);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var response = new Response<GetPersonDto>(
                result: result,
                isSuccessful: true,
                message: "Person updated successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- Delete() -]

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto == null || !ModelState.IsValid || deletePersonDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Person data.",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var result = await _personApplicationService.Delete(deletePersonDto);

            if (result is null)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Person was not found.",
                    httpStatusCode: HttpStatusCode.NotFound);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }

            var response = new Response<GetPersonDto>(
                result: result,
                isSuccessful: true,
                message: "Person deleted successfully.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- GetById() -]

        [HttpGet]
        public async Task<IActionResult> GetById([FromBody] GetPersonByIdDto getPersonByIdDto)
        {
            if (getPersonByIdDto == null || !ModelState.IsValid || getPersonByIdDto.Id == Guid.Empty)
            {
                var errorResponse = new Response<object?>(
                    errorMessage: "Invalid Person Id",
                    httpStatusCode: HttpStatusCode.BadRequest);

                return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
            }
            else
            {
                var result = await _personApplicationService.GetById(getPersonByIdDto);

                if (result is null)
                {
                    var errorResponse = new Response<object?>(
                        errorMessage: "Person was not found.",
                        httpStatusCode: HttpStatusCode.NotFound);

                    return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
                }

                var response = new Response<GetPersonDto>(
                    result: result,
                    isSuccessful: true,
                    message: "Person retrieved successfully.",
                    errorMessage: null,
                    httpStatusCode: HttpStatusCode.OK);

                return StatusCode((int)response.HttpStatusCode, response);
            }
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _personApplicationService.GetAll();

            var response = new Response<List<GetPersonDto>>(
                result: result,
                isSuccessful: true,
                message: result.Any()
                    ? "Persons retrieved successfully."
                    : "No persons found.",
                errorMessage: null,
                httpStatusCode: HttpStatusCode.OK);

            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion
    }
}