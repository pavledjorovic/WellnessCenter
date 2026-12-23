using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class MedicalProfile : AbsEntity
    {
        public int MedicalProfileId { get; set; }
        public string HealthCondition { get; set; }
        public string RecommendedTreatment { get; set; }

        public override string TableName => "MedicalProfile";

        public override string GetIdColumn() => "MedicalProfileId";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["HealthCondition"] = HealthCondition,
            ["RecommendedTreatment"] = RecommendedTreatment
        };

        public override string JoinKeys() => "";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<AbsEntity> list = new List<AbsEntity>();
            while (reader.Read())
            {
                list.Add(new MedicalProfile
                {
                    MedicalProfileId = Convert.ToInt32(reader["MedicalProfileId"]),
                    HealthCondition = reader["HealthCondition"].ToString(),
                    RecommendedTreatment = reader["RecommendedTreatment"].ToString()
                });
            }
            return list;
        }
    }
}
