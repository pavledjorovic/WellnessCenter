using Microsoft.Data.SqlClient;
using System.Text.Json.Serialization;

namespace Domain
{
    public enum DayOfWeek
    {
        Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
    }

    public class ReservationItem : AbsEntity
    {
        public long ItemNumber { get; set; }
        public long IdReservation { get; set; }
        [JsonIgnore] public Reservation Reservation { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public Service Service { get; set; }
        public decimal TotalPrice { get; set; }

        public override string TableName => "ReservationItem";

        public override string GetIdColumn() => "ItemNumber";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["StartTime"] = StartTime.ToTimeSpan(),
            ["EndTime"] = EndTime.ToTimeSpan(),
            ["DayOfWeek"] = DayOfWeek.ToString(),
            ["TotalPrice"] = TotalPrice,
            ["IdReservation"] = IdReservation,
            ["IdService"] = Service?.IdService
        };

        public override string JoinKeys() =>
            "JOIN Service ON Service.IdService = ReservationItem.IdService " +
            "JOIN [Reservation] ON [Reservation].IdReservation = ReservationItem.IdReservation";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<ReservationItem> items = new List<ReservationItem>();
            while (reader.Read())
            {
                try
                {
                    Service service = new Service
                    {
                        IdService = (int)reader["IdService"],
                        Name = reader["Name"].ToString(),
                        Category = Enum.Parse<Category>(reader["Category"].ToString()),
                        TypeService = Enum.Parse<TypeService>(reader["TypeService"].ToString()),
                        TotalPrice = (decimal)reader["Price"]
                    };

                    items.Add(new ReservationItem
                    {
                        ItemNumber = (long)reader["ItemNumber"],
                        Service = service,
                        TotalPrice = (decimal)reader["TotalPrice"],
                        StartTime = TimeOnly.FromTimeSpan((TimeSpan)reader["StartTime"]),
                        EndTime = TimeOnly.FromTimeSpan((TimeSpan)reader["EndTime"]),
                        DayOfWeek = Enum.Parse<DayOfWeek>(reader["DayOfWeek"].ToString()),
                        IdReservation = (long)reader["IdReservation"]
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Greška pri parsiranju ReservationItem: " + ex.Message);
                    throw;
                }
            }
            return items.ConvertAll(x => (AbsEntity)x);
        }
    }
}