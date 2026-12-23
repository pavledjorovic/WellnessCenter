using Domain;

namespace Client.GuiController
{
    public interface IReservationItemReceiver
    {
        void AddReservationItemToGrid(ReservationItem item);
        void RemoveReservationItemFromGrid(ReservationItem item);
        List<ReservationItem> GetReservationItems();
    }
}

