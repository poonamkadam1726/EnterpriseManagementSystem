
using EnterpriseManagementSystem.Domain.Entities;
namespace EnterpriseManagementSystem.Domain.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }

    }
}
