using EnterpriseManagementSystem.Application.Commands;
using  EnterpriseManagementSystem.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

//CQRS Pattern with MediatR Library 
namespace EnterpriseManagementSystem.API.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator mediator;

        public StudentController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult>createUser(CreateStudentCommand command)
        {
            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var result = await mediator.Send(new GetStudentQueries());
            return Ok(result);
        }

        [HttpGet("RequestMiddlewareDemo")]
        public IActionResult GetEmployeeUsingMiddleware()
        {

            return Ok("Middleware working");
        }

        [HttpGet("TestExceptionMiddleware")]
     public IActionResult TestException()
        {
            int x = 0;
            int y = 10 / x;
            return Ok(y);
        }   
    }
}
