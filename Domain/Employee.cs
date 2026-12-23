
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Employee : AbsEntity
    {
        public int IdEmployee { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Position { get; set; }

        public string FullName => $"{Firstname} {Lastname}";

        public override string TableName => "Employee";

        public override string GetIdColumn() => "IdEmployee";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["Username"] = Username,
            ["Password"] = Password,
            ["FirstName"] = Firstname,
            ["LastName"] = Lastname,
            ["Position"] = Position
        };

        public override string JoinKeys()
        {
            return "";
        }

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<Employee> employeers = new List<Employee>();

            while (reader.Read())
            {
                Employee employee = new Employee
                {
                    IdEmployee = (int)reader["IdEmployee"],
                    Username = reader["Username"].ToString(),
                    Password = reader["Password"].ToString(),
                    Firstname = reader["FirstName"].ToString(),
                    Lastname = reader["LastName"].ToString(),
                    Position = reader["Position"].ToString()
                };

                employeers.Add(employee);
            }

            return employeers.ConvertAll(x => (AbsEntity)x);
        }
    }
}
