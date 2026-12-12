using WebApiSample.ApplicationServices.Contracts;
using WebApiSample.ApplicationServices.Dtos.PersonDtos;
using WebApiSample.Models.DomainModels.PersonAggregates;
using WebApiSample.Models.Services.Contracts;

namespace WebApiSample.ApplicationServices.Services
{
    public class PersonApplicationService : IPersonApplicationService
    {
        private readonly IPersonRepository _personRepository;

        #region [- Ctor() -]
        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task<GetPersonDto> Post(PostPersonDto postPersonDto)
        {
            ArgumentNullException.ThrowIfNull(postPersonDto);

            var person = new Person
            {
                FirstName = postPersonDto.FirstName,
                LastName = postPersonDto.LastName,

            };
            await _personRepository.Insert(person);

            var getPersonDto = new GetPersonDto
            {
                FirstName = person.FirstName,
                LastName = person.LastName
            };

            return getPersonDto;
        }
        #endregion

        #region [- Put() -]
        public async Task<GetPersonDto?> Put(PutPersonDto putPersonDto)
        {
            ArgumentNullException.ThrowIfNull(putPersonDto);

            var getPersonByIdDto = new GetPersonByIdDto()
            {
                Id = putPersonDto.Id,
            };
            var person = await _personRepository.SelectPersonById(getPersonByIdDto);

            if (person is null)
            {
                return null;
            }

            person.FirstName = putPersonDto.FirstName;
            person.LastName = putPersonDto.LastName;

            await _personRepository.Update(person);

            var getPersonDto = new GetPersonDto
            {
                FirstName = person.FirstName,
                LastName = person.LastName
            };

            return getPersonDto;
        }
        #endregion

        #region [- Delete() -]
        public async Task<GetPersonDto?> Delete(DeletePersonDto deletePersonDto)
        {
            ArgumentNullException.ThrowIfNull(deletePersonDto);

            var getPersonByIdDto = new GetPersonByIdDto
            {
                Id = deletePersonDto.Id
            };

            var person = await _personRepository.SelectPersonById(getPersonByIdDto);

            if (person is null)
            {
                return null;
            }

            var getPersonDto = new GetPersonDto
            {
                FirstName = person.FirstName,
                LastName = person.LastName
            };

            await _personRepository.Delete(person);

            return getPersonDto;
        }
        #endregion

        #region [- GetById() -]
        public async Task<GetPersonDto?> GetById(GetPersonByIdDto getPersonByIdDto)
        {
            ArgumentNullException.ThrowIfNull(getPersonByIdDto);

            var person = await _personRepository.SelectPersonById(getPersonByIdDto);

            if (person is null)
            {
                return null;
            }

            var getPersonDto = new GetPersonDto
            {
                FirstName = person.FirstName,
                LastName = person.LastName
            };
            return getPersonDto;
        } 
        #endregion

        #region [- GetAllPerson() -]
        public async Task<List<GetPersonDto>> GetAll()
        {
            var persons = await _personRepository.SelectAll();
            var getPersonDtos = new List<GetPersonDto>();
            foreach (var item in persons)
            {
                var getPersonDto = new GetPersonDto()
                {
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                };
                getPersonDtos.Add(getPersonDto);
            }
            return getPersonDtos;
        }
        #endregion
    }
}
