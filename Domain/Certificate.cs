using Microsoft.Data.SqlClient;

namespace Domain
{
    public enum CertificateType
    {
        Relaxation, Medical, Beauty
    }

    public class Certificate : AbsEntity
    {
        public long IdCertificate { get; set; }
        public string Name { get; set; }
        public CertificateType CertificateType { get; set; }

        public override string TableName => "Certificate";

        public override string GetIdColumn() => "IdCertificate";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["Name"] = Name,
            ["CertificateType"] = CertificateType.ToString()
        };

        public override string JoinKeys() => "";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<AbsEntity> certificates = new List<AbsEntity>();
            while (reader.Read())
            {
                certificates.Add(new Certificate
                {
                    IdCertificate = (long)reader["IdCertificate"],
                    Name = reader["Name"].ToString(),
                    CertificateType = Enum.Parse<CertificateType>(reader["CertificateType"].ToString())
                });
            }
            return certificates;
        }
    }
}