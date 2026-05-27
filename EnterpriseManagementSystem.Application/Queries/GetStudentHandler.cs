
using EnterpriseManagementSystem.Application.Interfaces;
using EnterpriseManagementSystem.Application.Queries;
using EnterpriseManagementSystem.Domain.Entities;
using MediatR;

namespace EnterpriseManagementSystem.Application.Queries
{
    public class GetStudentHandler : IRequestHandler<GetStudentQueries, List<Student>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public Task<List<Student>> Handle(GetStudentQueries request, CancellationToken cancellationToken)
        {
            var students = _studentRepository.GetAll();

            return Task.FromResult(students);
        }
    }
}