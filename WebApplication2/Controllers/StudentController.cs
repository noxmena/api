using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.DTOs.StudentDto;
using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;
using SchoolSystem.Repos.SttudentRepository;

namespace SchoolSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _repo;
        private readonly IGenericRepo<Teacher> _teach;

        public StudentController(IStudent repo, IGenericRepo<Teacher> teach)
        {
            _repo = repo;
            _teach = teach;
        }
        [HttpPost]

        public async Task<IActionResult> CreateStudent(AddNewStudent dto)
        {



            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,



                laptop = dto.laptopmodel != null ? new Laptop
                {
                    Modele = dto.laptopmodel
                } : null,
                Teacher = new List<Teacher>()
            };

            if (dto.Teachers != null && dto.Teachers.Any())
            {
                foreach (var id in dto.Teachers)
                {
                    var IsExist = await _teach.GetbyId(id);
                    if (IsExist == null)
                    {
                        return BadRequest($"Teacher with id {id} does not exist.");
                    }
                    student.Teacher.Add(IsExist);
                }
            }

            await _repo.Add(student);
            await _repo.SaveChange();
            return Ok();

        }

        [HttpGet]

        public async Task<IActionResult> GetAllStudents()
        {

            var stusents = await _repo.GetStudents();

            var stusntsDto = stusents.Select(x => new GetStudentDto
            {
                Name = x.Name,
                Email = x.Email,
                laptop = x.laptop == null ? null : new Getlaptop
                {
                    Modele = x.laptop.Modele
                },
                Teacher = x.Teacher.Select(w => new GetTeacherForStudent
                {
                    Name = w.Name,
                    Email = w.Email,
                    PhoneNumber = w.PhoneNumber
                }).ToList()

            }).ToList();

            return Ok(stusntsDto);
        }

        [HttpPut]

        public async Task<IActionResult> Update(int id, AddNewStudent dto)
        {
            var student = await _repo.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            student.Name = dto.Name;
            student.Email = dto.Email;
            if (dto.laptopmodel != null)
            {
                student.laptop.Modele = dto.laptopmodel;

            }

            

            if (dto.Teachers != null && dto.Teachers.Any())
            {
                student.Teacher.Clear();

                foreach (var Teacid in dto.Teachers)
                {
                    var IsExist = await _teach.GetbyId(Teacid);
                    if (IsExist == null)
                    {
                        return NotFound();
                    }
                    student.Teacher.Add(IsExist);
                }
            }

            await _repo.Update(student);
            await _repo.SaveChange();
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _repo.GetbyId(id);
            if (student == null)
            {
                return NotFound();
            }
            await _repo.Delete(student);
            await _repo.SaveChange();
            return Ok();
        }
    }
}
