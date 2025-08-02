using Polyakova_HW_19.Data.Entities;
using Polyakova_HW_19.Models.DTO;
namespace Polyakova_HW_19.Services
{
    public interface IEmployeeService
    {
        IList<Employee> GetEmployees();
        Employee? GetEmployeeById(int id);
        void DeleteEmployeeById(int id);
        void CreateEmployee(EmployeeDTO employeeDTO);
        void UpdateEmployee(EmployeeDTO employeeDTO, int id);
    }
}
