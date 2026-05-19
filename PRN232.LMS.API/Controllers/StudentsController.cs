using System;
using System.Dynamic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Models;
using PRN232.LMS.Services.BusinessModels;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // GET /api/students
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] string? search,
            [FromQuery] string? sort,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10,
            [FromQuery] string? fields = null,
            [FromQuery] string? expand = null)
        {
            var (items, pageNum, pageSize, totalItems, totalPages) = await _service.GetPagedAsync(search, sort, page, size);

            var expandEnrollments = !string.IsNullOrWhiteSpace(expand) && expand.Split(',').Select(e => e.Trim().ToLower()).Contains("enrollments");

            // shape items
            var shaped = items.Select(i => ShapeStudent(i, fields, expandEnrollments)).ToList();

            var response = new
            {
                success = true,
                message = "Request processed successfully",
                data = shaped,
                pagination = new
                {
                    page = pageNum,
                    pageSize = pageSize,
                    totalItems,
                    totalPages
                },
                errors = (object?)null
            };

            return Ok(response);
        }

        // GET /api/students/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] string? expand = null)
        {
            var expandEnrollments = !string.IsNullOrWhiteSpace(expand) && expand.Split(',').Select(e => e.Trim().ToLower()).Contains("enrollments");
            var model = await _service.GetByIdAsync(id, expandEnrollments);
            if (model == null)
                return NotFound(new ApiResponse { Success = false, Message = "Student not found", Data = null, Errors = null });

            var shaped = ShapeStudent(model, null, expandEnrollments);
            return Ok(new ApiResponse { Success = true, Message = "Request processed successfully", Data = shaped, Errors = null });
        }

        private object ShapeStudent(StudentModel model, string? fields, bool includeEnrollments)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return new StudentResponse
                {
                    StudentId = model.StudentId,
                    FullName = model.FullName,
                    Email = model.Email,
                    DateOfBirth = model.DateOfBirth,
                    Enrollments = includeEnrollments ? model.Enrollments : null
                };
            }

            var fieldSet = fields.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim().ToLower()).ToHashSet();
            IDictionary<string, object?> exp = new ExpandoObject();

            if (fieldSet.Contains("studentid")) exp["studentId"] = model.StudentId;
            if (fieldSet.Contains("fullname")) exp["fullName"] = model.FullName;
            if (fieldSet.Contains("email")) exp["email"] = model.Email;
            if (fieldSet.Contains("dateofbirth")) exp["dateOfBirth"] = model.DateOfBirth;
            if (fieldSet.Contains("enrollments") && includeEnrollments) exp["enrollments"] = model.Enrollments;

            return exp;
        }
    }
}