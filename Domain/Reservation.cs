using Microsoft.Data.SqlClient;

namespace Domain
{
    public class Reservation : AbsEntity
    {
        public long IdReservation { get; set; }
        public DateTime AppointmentTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; }
        public Employee Employee { get; set; }
        public User User { get; set; }
        public List<ReservationItem> Items { get; set; } = new List<ReservationItem>();

        public override string TableName => "[Reservation]";

        public override string GetIdColumn() => "IdReservation";

        public override Dictionary<string, object?> GetColumns() => new()
        {
            ["Status"] = Status,
            ["AppointmentTime"] = AppointmentTime,
            ["CreatedAt"] = CreatedAt,
            ["TotalAmount"] = TotalAmount,
            ["IdEmployee"] = Employee?.IdEmployee,
            ["IdUser"] = User?.IdUser,
            ["Notes"] = Notes
        };

        public override string JoinKeys() =>
            "JOIN [User] ON [User].IdUser = [Reservation].IdUser " +
            "JOIN MedicalProfile ON MedicalProfile.MedicalProfileId = [User].MedicalProfileId " +
            "JOIN Employee ON Employee.IdEmployee = [Reservation].IdEmployee";

        public override List<AbsEntity> Reader(SqlDataReader reader)
        {
            List<AbsEntity> reservations = new List<AbsEntity>();
            while (reader.Read())
            {
                long idReservation = (long)reader["IdReservation"];
                if (reservations.OfType<Reservation>().Any(r => r.IdReservation == idReservation))
                    continue;

                User user = new User
                {
                    IdUser = reader.GetInt64(reader.GetOrdinal("IdUser")),
                    FirstName = reader["FirstName"].ToString(),
                    LastName = reader["LastName"].ToString(),
                    Email = reader["Email"].ToString(),
                    MedicalProfile = new MedicalProfile
                    {
                        MedicalProfileId = (int)reader["MedicalProfileId"],
                        HealthCondition = reader["HealthCondition"].ToString(),
                        RecommendedTreatment = reader["RecommendedTreatment"].ToString()
                    }
                };

                Employee employee = new Employee
                {
                    IdEmployee = (int)reader["IdEmployee"],
                    Username = reader["Username"].ToString(),
                    // User i Employee imaju kolone istog naziva, pa se ime zaposlenog cita po indeksu
                    Firstname = reader[19].ToString(),
                    Lastname = reader[20].ToString(),
                    Position = reader["Position"].ToString()
                };

                reservations.Add(new Reservation
                {
                    IdReservation = idReservation,
                    Status = reader["Status"].ToString(),
                    CreatedAt = (DateTime)reader["CreatedAt"],
                    AppointmentTime = (DateTime)reader["AppointmentTime"],
                    TotalAmount = (decimal)reader["TotalAmount"],
                    Notes = reader["Notes"].ToString(),
                    User = user,
                    Employee = employee
                });
            }
            return reservations;
        }
    }
}