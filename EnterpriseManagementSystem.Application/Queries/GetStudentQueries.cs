using MediatR;
using EnterpriseManagementSystem.Domain.Entities;

namespace EnterpriseManagementSystem.Application.Queries

{
    public class GetStudentQueries : IRequest<List<Student>>
    {

    }
}