using System;

namespace Restaurant_Table_Keeper.Models
{
    /// <summary>
    /// Represents a table reservation
    /// </summary>
    public class Reservation
    {
        public int ReservationId { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ReservationTime { get; set; }
        public int PartySize { get; set; }
        public int TableNumber { get; set; }
        public string Notes { get; set; }
        public ReservationStatus Status { get; set; }

        public Reservation(int id, string customerName, string phoneNumber,
            DateTime reservationTime, int partySize, int tableNumber)
        {
            ReservationId = id;
            CustomerName = customerName;
            PhoneNumber = phoneNumber;
            ReservationTime = reservationTime;
            PartySize = partySize;
            TableNumber = tableNumber;
            Status = ReservationStatus.Confirmed;
        }
    }

    public enum ReservationStatus
    {
        Confirmed,
        Seated,
        Completed,
        Cancelled,
        NoShow
    }
}