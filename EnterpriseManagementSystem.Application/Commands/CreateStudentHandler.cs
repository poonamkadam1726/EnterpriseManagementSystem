
using EnterpriseManagementSystem.Application.Interfaces;
using EnterpriseManagementSystem.Domain.Entities;
using MediatR;

namespace EnterpriseManagementSystem.Application.Commands
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, string>
    {
        private readonly IStudentRepository _studentRepository;

        public CreateStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public Task<string> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Id = _studentRepository.GetAll().Count + 1,
                Name = request.Name,
                Department = request.Department
            };

            _studentRepository.Add(student);

            return Task.FromResult("Student created successfully");
        }
    }
}