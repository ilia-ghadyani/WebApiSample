using WebApiSample.ApplicationServices.Dtos.PersonDtos;
namespace WebApiSample.ApplicationServices.Contracts
{
    public interface IPersonApplicationService
    {
        Task<GetPersonDto> Post(PostPersonDto postPersonDto);
        Task<GetPersonDto?> Put(PutPersonDto putPersonDto);
        Task<GetPersonDto?> Delete(DeletePersonDto deletePersonDto);
        Task<GetPersonDto?> GetById(GetPersonByIdDto getPersonByIdDto);
        Task<List<GetPersonDto>> GetAll();
    }
}
