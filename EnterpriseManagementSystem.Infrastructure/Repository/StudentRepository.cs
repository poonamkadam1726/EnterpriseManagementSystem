
using EnterpriseManagementSystem.Application.Interfaces;
using EnterpriseManagementSystem.Domain.Entities;

namespace EnterpriseManagementSystem.Infrastructure.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> students = new List<Student>();

        public List<Student> GetAll()
        {
            return students;
        }

        public void Add(Student student)
        {
            students.Add(student);
        }
    }
}