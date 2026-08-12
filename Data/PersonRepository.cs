using Microsoft.EntityFrameworkCore;
using FirstApi.Domain;
using FirstApi.Application.Interfaces;

namespace FirstApi.Data
{
    public class PersonRepository : IPersonRepository
    {
        private readonly AppDbContext _context;

        public PersonRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return await _context.People.ToListAsync();
        }

        public async Task<Person> AddAsync(Person person)
        {
            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var person = await _context.People.FindAsync(id);
            if (person == null)
            {
                return false;
            }
            _context.People.Remove(person);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}