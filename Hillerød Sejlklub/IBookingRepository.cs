using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public interface IBookingRepository
    {
     //   public string addbooking(Booking booking);
        public void addBooking(Booking Booking);
        public void deactivebooking(Booking Booking);
   //     public void updateBooking(Booking updatedBooking);
        public Booking? getbyID(int BookingID);
        public void ReturnBoat(int BookingId);
        public void BookBoat(Medlem loggedInMedlem);

        public List<Booking> Getactiveboat();

        List<Booking> GetBookings();
        public List<Booking> GetactiveBoat();
    }
 }
