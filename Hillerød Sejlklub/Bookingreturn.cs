using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace Hillerød_Sejlklub
{
    internal class Bookingreturn
    {

        private readonly IBådeRepository _bådeRepository;

        public Bookingreturn(IBådeRepository bådeRepository)
        {
            _bådeRepository = bådeRepository;
        }


        //***

        public void Bookingreturnmetode(IBookingRepository bookingRepository)
        { 
        Console.WriteLine("Velkommen hjem");
        Console.WriteLine(" ");    
        Console.WriteLine("Indtast dit bookingnr:");    
        bool svar = int.TryParse(Console.ReadLine(), out int bookingId);

            if (svar == true)
            {
                Booking? booking = bookingRepository.getbyID(bookingId);
                if (booking != null)
                { 



                    Console.WriteLine(" ");
                Console.WriteLine("Er båden sejlklar igen J/N? ");
                bool sejlklar = Console.ReadLine()?.Trim().ToUpper() == "J";
                if (sejlklar == true)
                {
                    BookingReturConfirm(booking);
                }
                else
                {
                    BookingReturConfirmVedligehold(booking.BoatId, booking.MedlemId);
                    BookingReturConfirm(booking);
                }
            }
            else
            {
                throw new ArgumentException("Bookingnr. findes ikke.");
            }
        }
        }

        void BookingReturConfirm(Booking booking)
        {
            booking.ReturEndTime = DateTime.Now;
            Console.WriteLine("Tak for i dag.");
        }

        void BookingReturConfirmVedligehold(int BoatId, int MedlemId)
        {
            //Motor opdatering af vedligeholdesLog 
            Console.WriteLine("Beskriv fejl og mangler");
            string? fejlbesk = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(fejlbesk))
            {
                Console.WriteLine("Fejlbeskrivelse mangler.");
                return;
            }
            //BoatID = boatId
            //MemberID = memberId
            //ReportDate = dateTime Now
            //Description = fejlbesk
            //Type = Reparation

            Både? boat = _bådeRepository.GetById(BoatId);

            if (boat == null)
            {
               Console.WriteLine("Båden blev ikke fundet.");
            }

            int nytLogId = _bådeRepository.GetAllBoats()
                .SelectMany(boat => boat.reports)
                .Select(log => log.VedLogId)
                .DefaultIfEmpty(0)
                .Max() + 1;

            VedligeholdelsesLog nyFejl = new VedligeholdelsesLog(
                nytLogId,
                BoatId,
                MedlemId,
                DateTime.Now,
                fejlbesk,
                false,
                VedligeholdelsesLog.LogType.Reparation);

            _bådeRepository.AddMaintenanceLog(BoatId, nyFejl);

            Console.WriteLine("Fejlmeldingen er registreret.");
        }

     
    }
 
}
