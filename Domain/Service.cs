using Microsoft.Data.SqlClient;

namespace Domain
{
    public enum Category
    {
        Relaxation, Medical, Beauty
    }
    public enum TypeService
    {
        Pool, Sauna, RelaxMassage, SportsMassage, TherapyMassage, AntiCelluliteMassage,
        ElectroTherapy, HydroTherapy, Physiotherapy,
        FacialTreatment
    }
    public class Service : AbsEntity
    {
        public int IdService { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public TypeService TypeService { get; set; }
        public decimal TotalPrice { get; set; }

        public override string TableName => "Service";

        public override string GetIdColumn() => "IdService";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["Name"] = Name,
            ["Category"] = Category.ToString(),
            ["TypeService"] = TypeService.ToString(),
            ["Price"] = TotalPrice
        };

        public override string JoinKeys() => "";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<Service> services = new List<Service>();
            while (reader.Read())
            {
                services.Add(new Service
                {
                    IdService = (int)reader["IdService"],
                    Name = reader["Name"].ToString(),
                    Category = Enum.Parse<Category>(reader["Category"].ToString()),
                    TypeService = Enum.Parse<TypeService>(reader["TypeService"].ToString()),
                    TotalPrice = (decimal)reader["Price"]
                });
            }
            return services.ConvertAll(x => (AbsEntity)x);
        }
    }
}