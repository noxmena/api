using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTOs;
using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;

namespace SchoolSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly IGenericRepo<Subject> _repo;

        public SubjectController(IGenericRepo<Subject> repo)
        {
            _repo = repo;
        }
        [HttpPost]
        public async Task<ActionResult> AddSubject(SubjectDTO dto)
        {
            var Sub = new Subject
            {
                Name = dto.Name,
                Description = dto.Description,
            };
            await _repo.Add(Sub);
            await _repo.SaveChange();
            return Ok();

        }
    }
}
