using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BookingRepositoryDict : IBookingRepository
    {

        Dictionary<int, Booking> bookings = new();

        
        //Metode til at finde både som er ude at sejlepå nuværende tidspunkt
       
            public List<Booking> Getactiveboat()
        {
            List<Booking> activeBoats = new();

            foreach (Booking booking in bookings.Values)
            {
                if (booking.BookingEndTime >= DateTime.Now &&
                    booking.ReturEndTime == null &&
                    booking.BookingKategori == BookingType.Booking)
                {
                    activeBoats.Add(booking);
                }
            }

            return activeBoats;
        }
       
        //Book en båd, ved indlogning får vi memberId og dermed adgang til MemberName
        //Vælg et tidspunkt for sejllads og vælg hvilke både som er ledige
        //indtast bånummeret og lav en booking

        public void BookBoat(Medlem loggedInMedlem)
        {
            Console.Clear();
            int memberId = loggedInMedlem.MemberId;
            Console.WriteLine($"Bookingen oprettes til {loggedInMedlem.MemberName} ({memberId})");

            bool validstartTime = false;
            DateTime startDato = default;
            bool validslutTime = false;
            DateTime slutDato = default;

            while (validstartTime == false || startDato <= DateTime.Now)
            {
                Console.WriteLine("Indtast starttidspunkt (dd-MM-yyyy HH:mm)");
                string? startTime = Console.ReadLine();
                validstartTime = DateTime.TryParseExact(startTime, "dd-MM-yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out startDato);
                    
            
                if (validstartTime == false || startDato <= DateTime.Now)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ugyldigt starttidspunkt. Prøv igen.");
                    Console.ResetColor();
                }
            }

            while (validslutTime == false || slutDato <= startDato)
            {
                Console.WriteLine("Indtast sluttidspunkt (dd-MM-yyyy HH:mm)");
                string? slutTime = Console.ReadLine();
                validslutTime = DateTime.TryParseExact(slutTime, "dd-MM-yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out slutDato);

                if (validslutTime == false || slutDato <= startDato)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ugyldigt sluttidspunkt. Prøv igen.");
                    Console.ResetColor();
                }
            }
            Console.WriteLine("Indtast bookingnummer:");
            int bookingId = Convert.ToInt32(Console.ReadLine());

            // BoatId
            Console.WriteLine("Indtast nummeret på båden, du vil booke:");
            int boatId = Convert.ToInt32(Console.ReadLine());

            // Havn
            Console.WriteLine("Indtast havnen, hvor båden skal afleveres:");
            string havn = Console.ReadLine() ?? "";

            // Activebooking
            bool activebooking = false;

            // BookingKategori
            BookingType bookingKategori = BookingType.Booking;

            Booking newBooking = new Booking(bookingId,memberId,boatId,havn,startDato.ToString("dd-MM-yyyy HH:mm"),slutDato.ToString("dd-MM-yyyy HH:mm"),activebooking,bookingKategori);

            addBooking(newBooking);

            Console.ForegroundColor = ConsoleColor.Blue;
           
            Console.WriteLine("Tak for at du har booket en båd:");
            Console.WriteLine($"Medlem: {loggedInMedlem.MemberName}");
            Console.WriteLine($"Medlemsnummer: {memberId}");
            Console.WriteLine($"Din booking starter: {startDato:dd-MM-yyyy HH:mm}");
            Console.WriteLine($"Din booking slutter: {slutDato:dd-MM-yyyy HH:mm}");

        }

        public List<Booking> GetactiveBoat()
        {
            return bookings.Values
                .Where(b => b.BookingEndTime >= DateTime.Now &&
                            b.BookingKategori == BookingType.Booking)
                .ToList();
        }

        public void addBooking(Booking booking)
       {
            bookings.Add(booking.BookingId, booking);
           
        }

        public List<Booking> GetBookings()
        {
            List<Booking> activeBookings = new();

            foreach (Booking booking in bookings.Values)
            {
                if (booking.Activebooking == true)
                {
                    activeBookings.Add(booking);      
                }
            }
            return activeBookings;
        }

        public void deactivebooking(Booking booking)
        {
                booking.Activebooking = false;
                Console.WriteLine("Booking er fjernet");
                return;
        }

        //  public void updateBooking(Booking updatedBooking)
        //  {
        //  Motor
        //  return ;
        //  }

            // public string getbyID(int MedlemId, int BootId, string Havn, DateTime BookingStartTime, DateTime BookingEndTime)
            public Booking? getbyID(int BookingId)
            {
            bookings.TryGetValue(BookingId, out Booking? booking);
            Console.WriteLine($"BookingId: {BookingId}"); //;\nBådeId: {BootId}\nHavn: {Havn}\nStartTime: {BookingStartTime}\nEndTime: {BookingEndTime}");
            return booking;
            }
      

    public void ReturnBoat(int BookingId)
    {
        if (bookings.TryGetValue(BookingId, out Booking? booking))
            {
                if (booking.ReturEndTime == null && booking.Activebooking == true && booking.BookingKategori == BookingType.Booking && booking.BookingStartTime <= DateTime.Now)
                {
                    booking.ReturEndTime = DateTime.Now;
                }

                else 
                {
                    throw new InvalidOperationException("Bookingen kan ikke registreres som returneret");
                }
            }
            else
            {
            throw new KeyNotFoundException("Booking findes ikke");
            }

        return ;

        }
    }
}