using FirstApi.Domain;

namespace FirstApi.Application.Interfaces
{
    public interface IPersonRepository
    {
        Task<List<Person>> GetAllAsync();
        Task<Person> AddAsync(Person person);
        Task<bool> DeleteAsync(int id);
    }
}