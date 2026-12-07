using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class SejlklubMenuUI
        {

        private BookingService _bookingService;
        
            public SejlklubMenuUI(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public void RunUI()
        {
            Console.WriteLine("Velkommen til SejlPilot!");
            
            Console.WriteLine("Vælg en mulighed:");
            Console.WriteLine("1. Se aktive brugere");  
            Console.WriteLine("2.Booke en båd");
            Console.WriteLine("3.Se alle bådene");
            Console.WriteLine("4. Se vedligeholdelseslog");

            int choice = Convert.ToInt32(Console.ReadLine()); 

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Indtast nuværende tidspunkt (format: yyyy-MM-dd HH:mm):");
                    DateTime currentTime = DateTime.Parse(Console.ReadLine());
                    _bookingService.GetActiveUsers(currentTime);
                    break;
                


        }
        }
    }
}
