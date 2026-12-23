using Microsoft.Data.SqlClient;

namespace Domain
{
    public class EmployeeCertificate : AbsEntity
    {
        public Employee Employee { get; set; }
        public Certificate Certificate { get; set; }
        public DateTime StartDate { get; set; }
        public int Grade { get; set; }

        public override string TableName => "EmployeeCertificate";

        public override string GetIdColumn() => "IdEmployee";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["IdEmployee"] = Employee?.IdEmployee,
            ["IdCertificate"] = Certificate?.IdCertificate,
            ["StartDate"] = StartDate,
            ["Grade"] = Grade
        };

        public override string JoinKeys() =>
            "JOIN Employee ON Employee.IdEmployee = EmployeeCertificate.IdEmployee " +
            "JOIN Certificate ON Certificate.IdCertificate = EmployeeCertificate.IdCertificate";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<EmployeeCertificate> list = new List<EmployeeCertificate>();
            while (reader.Read())
            {
                Employee employee = new Employee
                {
                    IdEmployee = (int)reader["IdEmployee"],
                    Username = reader["Username"].ToString(),
                    Firstname = reader["FirstName"].ToString(),
                    Lastname = reader["LastName"].ToString(),
                    Position = reader["Position"].ToString()
                };
                Certificate certificate = new Certificate
                {
                    IdCertificate = (long)reader["IdCertificate"],
                    Name = reader["Name"].ToString(),
                    CertificateType = Enum.Parse<CertificateType>(reader["CertificateType"].ToString())
                };
                list.Add(new EmployeeCertificate
                {
                    Employee = employee,
                    Certificate = certificate,
                    StartDate = (DateTime)reader["StartDate"],
                    Grade = (int)reader["Grade"]
                });
            }
            return list.ConvertAll(x => (AbsEntity)x);
        }
    }
}