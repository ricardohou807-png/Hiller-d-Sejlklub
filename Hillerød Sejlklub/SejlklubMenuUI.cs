using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class SejlklubMenuUI
    {

        private BookingService _bookingService;

        private IBådeRepository _bådeRepository;


        public SejlklubMenuUI(BookingService bookingService)
        {
            _bookingService = bookingService;
            
        }

        public void RunUI()
        {
            while (true)
            {
                Forening forening = new Forening("Hillerød Sejlklub", "Hillerød", "info@eksempel.dk", "www.eksempel.dk");
                Console.WriteLine($"Velkommen til {forening.Foreningsnavn}!!!!");
                Console.WriteLine("        |    |    |");
                Console.WriteLine("       )_)  )_)  )_)");
                Console.WriteLine("      )___))___))___)");
                Console.WriteLine("     )____)____)_____)");
                Console.WriteLine("   _____|____|____|_____");
                Console.WriteLine("   \\                   /");
                Console.WriteLine(" ~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("Vælg en mulighed:");
                Console.WriteLine("1.Se aktive brugere");
                Console.WriteLine("2.Se alle bådene");


                int choice = Convert.ToInt32(Console.ReadLine());


                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Indtast nuværende tidspunkt (format: yyyy-MM-dd HH:mm):");
                        DateTime currentTime = DateTime.Parse(Console.ReadLine());
                        _bookingService.GetActiveUsers(currentTime);
                        break;



                        case 2:
                           Console.WriteLine("Her er alle bådene:");
                         GetAllBoats();
                        break;
                }
            }
        }  
            public void GetAllMembers() {

            List<MedlemRepositoryDict> allMembers = new List<MedlemRepositoryDict>();
            foreach (MedlemRepositoryDict member in allMembers)
            
                Console.WriteLine(member);
           }

            public void GetAllBoats()
        { 
            
         foreach (Både boat  in _bådeRepository.GetAllBoats())
            {
               Console.WriteLine(boat);
            }
        }
    }
    }

