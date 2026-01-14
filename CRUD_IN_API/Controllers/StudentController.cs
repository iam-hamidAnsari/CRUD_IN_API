using CRUD_IN_API.BLL;
using CRUD_IN_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_IN_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentsBLL _studentsBLL;
        public StudentController(StudentsBLL studentsBLL) { _studentsBLL = studentsBLL; }

        [HttpGet("/GetAllStudents")]
        public IActionResult GetAllStudents() {
            var data = _studentsBLL.GetAllStudents();
            if (data != null) {
                return Ok(data);
            }
            return BadRequest("No Records Found");
        }

        [HttpPost("/AddStd")]
        public IActionResult AddStudent(Student student) {
            bool IsInserted = _studentsBLL.AddStd(student);
            if (IsInserted) {
                return Ok("Student Added Successfully");
            }
            return BadRequest("Some Error Occured While Adding Student");
        }

        [HttpPut("/EditStd")]
        public IActionResult EditStudent(Student student) {
            bool IsInserted = _studentsBLL.EditStd(student);
            if (IsInserted)
            {
                return Ok("Student Edited Successfully");
            }
            return BadRequest("Some Error Occured While Editing Student");
        }

        [HttpDelete("/DeleteStd/{id}")]
        public IActionResult DeleteStd(int id) {
            bool IsInserted = _studentsBLL.DeleteStd(id);
            if (IsInserted)
            {
                return Ok("Student Deleted Successfully");
            }
            return BadRequest("Some Error Occured While deleting Student");
        }
    }
}
