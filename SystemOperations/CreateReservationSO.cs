using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace SystemOperations
{
    public class CreateReservationSO : BaseSO
    {
        private readonly Reservation reservation;
        public long InsertedReservationID { get; private set; }
        public CreateReservationSO(Reservation reservation)
        {
            this.reservation = reservation;

        }
        protected override void ExecuteConcreteOperation()
        {
            Validate();
            reservation.TotalAmount = reservation.Items.Sum(item => item.TotalPrice);
            InsertedReservationID = broker.AddAndReturnId(reservation);
            reservation.IdReservation = InsertedReservationID;

            foreach (var item in reservation.Items)
            {
                item.IdReservation = InsertedReservationID;
                broker.Add(item);

            }
        }

        private void Validate()
        {
            if (reservation.Items == null || reservation.Items.Count == 0)
                throw new Exception("Rezervacija mora imati bar jednu stavku.");

            foreach (var item in reservation.Items)
            {
                foreach (var other in reservation.Items)
                {
                    if (item == other) continue;

                    if (item.DayOfWeek == other.DayOfWeek &&
                        item.StartTime < other.EndTime &&
                        item.EndTime > other.StartTime)
                    {
                        throw new Exception($"Stavke se preklapaju u terminu za dan {item.DayOfWeek}!");
                    }
                }
            }
        }
    }
}
