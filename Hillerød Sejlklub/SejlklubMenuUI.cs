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

        private IBegivenhederRepository _eventRepository;

        private IMedlemRepository _memberRepository;
        public SejlklubMenuUI(BookingService bookingService,IBådeRepository bådRepository, IBegivenhederRepository eventRepository, IMedlemRepository memberRepository)
        {
            _bookingService = bookingService;
            _bådeRepository = bådRepository;
            _eventRepository = eventRepository;
            _memberRepository = memberRepository;

        }

        public void RunUI()
        {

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
                Console.WriteLine("3.Begivenheder");
                Console.WriteLine("4.Blogs");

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

                    case 3:

                        Console.WriteLine("Vores begivenheder er:");
                        GetAllEvents();
                        Console.WriteLine("Vil du tilmelde dig til en begivenhed? (ja/nej)");
                        string answer = Console.ReadLine();
                        if (answer == "ja")
                        {
                            Console.WriteLine("Indtast dit medlemsnummer:");
                            int memberId = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Indtast navnet på begivenheden, du vil tilmelde dig:");
                            string eventName = Console.ReadLine();
                            _eventRepository.RegisterMemberToEvent(memberId, eventName, _memberRepository);
                            Console.WriteLine("Tillykke!!, du er tilmeldt!!");
                            Begivenheder begivenhed = _eventRepository.GetByName(eventName);

                            foreach (Medlem medlem in begivenhed.Participants)
                            {
                                Console.WriteLine($"Deltager for {eventName} er: {medlem.MemberName}");

                            }

                        }

                        break;
                }
            }
        }
                        
                
            
        

                       
                            //  case 3: Console.WriteLine("Vores begivenheder er:");
                        //        _bookingService.GetAllEvents();
                        //      break;


                
            
         
            public void GetAllMembers() 
        {

            List<MedlemRepositoryDict> allMembers = new List<MedlemRepositoryDict>();
            foreach (MedlemRepositoryDict member in allMembers)
            
                Console.WriteLine(member);

           }

        public void GetAllBoats()
        {

            foreach (Både boat in _bådeRepository.GetAllBoats())
            {
                Console.WriteLine(boat);
            }
        }

        public void GetAllEvents()
        {
            foreach (Begivenheder begivenhed in _eventRepository.GetAllEvents())
            {
                Console.WriteLine(begivenhed);
                Console.WriteLine();
            }
        }
        }


    }
    

