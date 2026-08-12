using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FirstApi.Domain;
using FirstApi.Application.Interfaces;
using FirstApi.Application.DTOs;

namespace FirstApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonRepository _repository;

        public PersonController(IPersonRepository repository)
        {
            _repository = repository;
        }


[HttpGet]
    public async Task<List<PersonDTO>> GetAll()
    {
        var people = await _repository.GetAllAsync();

        var result = people.Select(p => new PersonDTO
        {
            Id = p.Id,
            Name = p.Name,
            Age = p.Age
        }).ToList();

        return result;
    }

    [HttpPost]
        public async Task<Person> Add(Person person)
        {
            return await _repository.AddAsync(person);
        }

        [HttpDelete("{id}")]
        public async Task<string> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            return result ? "Deleted" : "Not found";
        }
    }
}