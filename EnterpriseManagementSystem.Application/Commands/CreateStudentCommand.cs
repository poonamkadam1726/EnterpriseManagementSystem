using MediatR;

namespace EnterpriseManagementSystem.Application.Commands
{
    public class CreateStudentCommand : IRequest<string>
    {
        public string Name { get; set; }
        public string Department { get; set; }  
    }
}
