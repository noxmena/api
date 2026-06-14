using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTOs.TeacherDTO;
using SchoolSystem.Models;
using SchoolSystem.Repos.TeacherRepository;

namespace SchoolSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly  ITeacher _tea;

        public TeacherController(ITeacher tea)
        {
            _tea = tea;
        }


        [HttpPost]
        public async Task<IActionResult> AddNewTeacher(AddTeacherDto dto)
        {
            var teach = new Teacher
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                SubjectId = dto.SubjectId
            };
            await _tea.Add(teach);
            await _tea.SaveChange();
            return Ok();
        }




        [HttpGet]
        public async Task<IActionResult> GetTeacher(int id)
        {

            var teach= await _tea.GetTeacherAsync(id);
            if (teach == null)
                return NotFound();

            var teacher = new GetTeacherDto
            {
                Name = teach.Name,
                Email = teach.Email,
                PhoneNumber = teach.PhoneNumber,
                SubjectId = teach.SubjectId
            };

            return Ok(teacher);
        }

    }
}
