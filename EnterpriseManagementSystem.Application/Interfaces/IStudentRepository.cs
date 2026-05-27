using EnterpriseManagementSystem.Domain.Entities;

namespace EnterpriseManagementSystem.Application.Interfaces
{
    public interface IStudentRepository
    {
        List<Student> GetAll();

        void Add(Student student);
    }
}