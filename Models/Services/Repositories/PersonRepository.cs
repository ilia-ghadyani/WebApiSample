using Microsoft.EntityFrameworkCore;
using WebApiSample.Models.DomainModels.PersonAggregates;
using WebApiSample.Models.Services.Contracts;

namespace WebApiSample.Models.Services.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly ProjectDbContext _projectDbContext;

        #region [- Ctor() -]
        public PersonRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            try
            {
                _projectDbContext.Add(person);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            try
            {
                _projectDbContext.Update(person);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            try
            {
                _projectDbContext.Remove(person);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion

        #region [- SelectPersonById() -]
        public async Task<Person?> SelectPersonById(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            try
            {
                var existPerson = await _projectDbContext.Person.FindAsync(person.Id);
                return existPerson;
            }
            catch (Exception)
            {

                throw;
            }

        }
        #endregion


        #region [- SelectAll() -]
        public async Task<List<Person>> SelectAll()
        {
            try
            {
                return await _projectDbContext.Person.ToListAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
    }
}
