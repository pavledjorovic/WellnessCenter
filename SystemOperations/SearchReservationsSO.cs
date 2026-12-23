using Domain;

namespace SystemOperations
{
    public class SearchReservationsSO : BaseSO
    {
        private readonly long? idUser;
        private readonly int? idEmployee;
        private readonly int? idService;
        private readonly string? status;

        public List<Reservation> Result { get; private set; }

        public SearchReservationsSO(long? idUser, int? idEmployee, int? idService, string? status)
        {
            this.idUser = idUser;
            this.idEmployee = idEmployee;
            this.idService = idService;
            this.status = status;
        }

        protected override void ExecuteConcreteOperation()
        {
            string condition = "1=1";
            Dictionary<string, object?> parameters = new();

            if (idUser.HasValue)
            {
                condition += " AND [Reservation].IdUser = @idUser";
                parameters["idUser"] = idUser.Value;
            }
            if (idEmployee.HasValue)
            {
                condition += " AND [Reservation].IdEmployee = @idEmployee";
                parameters["idEmployee"] = idEmployee.Value;
            }
            if (idService.HasValue)
            {
                condition += @" AND EXISTS (
                    SELECT 1 FROM ReservationItem ri
                    WHERE ri.IdReservation = [Reservation].IdReservation AND ri.IdService = @idService)";
                parameters["idService"] = idService.Value;
            }
            if (!string.IsNullOrEmpty(status))
            {
                condition += " AND [Reservation].Status = @status";
                parameters["status"] = status;
            }

            Result = broker.GetByCondition(new Reservation(), condition, parameters).Cast<Reservation>().ToList();

            foreach (Reservation reservation in Result)
            {
                reservation.Items = broker
                    .GetByCondition(new ReservationItem(), "ReservationItem.IdReservation = @idReservation",
                                    new() { ["idReservation"] = reservation.IdReservation })
                    .Cast<ReservationItem>()
                    .ToList();
            }
        }
    }
}
