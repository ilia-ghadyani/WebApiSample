using WebApiSample.ApplicationServices.Dtos.PersonDtos;
using WebApiSample.Models.DomainModels.PersonAggregates;

namespace WebApiSample.Models.Services.Contracts
{
    public interface IPersonRepository
    {
        Task Insert(Person person);
        Task Update(Person person);
        Task<Person?> SelectPersonById(Person person);
        Task Delete(Person person);
        Task<List<Person>> SelectAll();
    }
}
