using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Domain
{
    public class User : AbsEntity
    {
        public long IdUser { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public string Name
        {
            get => FirstName + " " + LastName;
        }
        public MedicalProfile MedicalProfile { get; set; }

        public override string TableName => "[User]";

        public override string GetIdColumn() => "IdUser";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["FirstName"] = FirstName,
            ["LastName"] = LastName,
            ["Email"] = Email,
            ["MedicalProfileId"] = MedicalProfile?.MedicalProfileId
        };

        public override string JoinKeys()
        {
            return " INNER JOIN MedicalProfile ON [User].MedicalProfileId = MedicalProfile.MedicalProfileId ";
        }

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<AbsEntity> users = new List<AbsEntity>();

            while (reader.Read())
            {
                MedicalProfile medicalprofile = new MedicalProfile
                {
                    MedicalProfileId = (int)reader["MedicalProfileId"],

                    HealthCondition = reader["HealthCondition"].ToString(),
                    RecommendedTreatment = reader["RecommendedTreatment"].ToString()
                };
                User user = new User
                {
                    IdUser = reader.GetInt64(reader.GetOrdinal("IdUser")),
                    
                    FirstName = reader["FirstName"].ToString(),
                   
                    LastName = reader["LastName"].ToString(),
                   
                    Email = reader["Email"].ToString(),

                    MedicalProfile = medicalprofile
                };

                users.Add(user);
            }
            return users.ConvertAll(x => (AbsEntity)x);
        }
    }
}
