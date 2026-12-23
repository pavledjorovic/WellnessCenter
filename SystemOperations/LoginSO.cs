using Domain;

namespace SystemOperations
{
    public class LoginSO : BaseSO
    {
        private readonly Employee employee;
        public Employee Result { get; private set; }

        public LoginSO(Employee employee)
        {
            this.employee = employee;
        }

        protected override void ExecuteConcreteOperation()
        {
            Employee? found = broker
                .GetByCondition(new Employee(), "Username = @username", new() { ["username"] = employee.Username })
                .Cast<Employee>()
                .FirstOrDefault();

            if (found == null || !PasswordHasher.Verify(employee.Password ?? "", found.Password))
                throw new Exception("Korisnicko ime i sifra nisu ispravni.");

            // Hash lozinke se ne salje klijentu
            found.Password = null;
            Result = found;
        }
    }
}
