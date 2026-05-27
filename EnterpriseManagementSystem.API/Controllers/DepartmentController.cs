
using  EnterpriseManagementSystem.Domain.Entities;
using EnterpriseManagementSystem.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using EnterpriseManagementSystem.Infrastructure.Data;

//CRUD Operation Web API with Entity Framework Core-One to Many Relationship

namespace EnterpriseManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly MyDbContext myDbContext;

        public DepartmentController(MyDbContext myDbContext)
        {
            this.myDbContext = myDbContext;
        }

        [HttpPost]
        public IActionResult AddDepartment(DepartmentDTO departmentDTO)
        {
            var existingDepartment = myDbContext.Departments.FirstOrDefault(d => d.Name == departmentDTO.Name);
            if (existingDepartment != null)
            {
                return BadRequest($"Department {departmentDTO.Name} already exists.");
            }

            var department = new Department
            {
                Name = departmentDTO.Name
            };

            myDbContext.Departments.Add(department);

            myDbContext.SaveChanges();

            return Ok("Department added successfully");
        }
    }
}
