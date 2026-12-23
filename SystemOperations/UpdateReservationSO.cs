using Domain;

namespace SystemOperations
{
    public class UpdateReservationSO : BaseSO
    {
        private readonly Reservation reservation;
        public Reservation Result { get; private set; }

        public UpdateReservationSO(Reservation reservation)
        {
            this.reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Update(reservation, reservation.IdReservation);

            // Stavke se brisu i ponovo upisuju u istoj transakciji
            broker.DeleteByCondition(new ReservationItem(), "IdReservation = @idReservation",
                                     new() { ["idReservation"] = reservation.IdReservation });

            foreach (ReservationItem item in reservation.Items)
            {
                item.IdReservation = reservation.IdReservation;
                broker.Add(item);
            }

            Result = reservation;
        }
    }
}
