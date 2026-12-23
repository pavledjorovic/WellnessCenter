using Domain;

namespace SystemOperations
{
    public class GetAllEmployeesSO : BaseSO
    {
        public List<Employee> Result { get; private set; }

        protected override void ExecuteConcreteOperation()
        {
            Result = broker.GetAll(new Employee()).Cast<Employee>().ToList();

            // Hash lozinke se ne salje klijentu
            foreach (Employee employee in Result)
                employee.Password = null;
        }
    }
}
