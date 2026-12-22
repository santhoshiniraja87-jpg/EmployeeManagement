using EmployeeManagement.DAL;
using EmployeeManagement.Models;

namespace EmployeeManagement.BLL
{
    public class EmployeeService
    {
        private readonly EmployeeRepository _repository;

        public EmployeeService(EmployeeRepository repository)
        {
            _repository = repository;
        }

        public bool SaveEmployee(Employee employee)
        {
            if (employee.Salary == null || employee.Salary <= 0)
            {
                throw new ArgumentException(
                    "Salary must be greater than zero.");
            }

            if (decimal.Round(employee.Salary.Value, 2)
                != employee.Salary.Value)
            {
                throw new ArgumentException(
                    "Salary must have a maximum of two decimal places.");
            }

            return _repository.InsertEmployee(employee) > 0;
        }
    }
}