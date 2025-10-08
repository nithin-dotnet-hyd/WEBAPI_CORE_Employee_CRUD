using WEBAPI_CORE_Employee_CRUD.Models;

namespace WEBAPI_CORE_Employee_CRUD.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employee> _employees = new List<Employee>();
        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        public void DeleteEmployee(int id)
        {
            var emp = GetEmployeeById(id);
            if(emp != null)
            {
                _employees.Remove(emp);
            }
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _employees;
        }

        public Employee GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Employee> GetEmployeesByDept(string dept)
        {
            return _employees.Where(x => x.Department.Equals(dept, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void UpdateEmployee(int id, Employee employee)
        {
            var emp = GetEmployeeById(id);
            if(emp != null)
            {
                emp.Name = employee.Name;
                emp.Department = employee.Department;
                emp.MobileNo= employee.MobileNo;
                emp.Email = employee.Email;
            }
        }

        public void UpdateEmployeeEmail(int id, string email)
        {
            var emp = GetEmployeeById(id);
            if (emp != null)
            {
                emp.Email = email;
            }
        }
    }
}
