using System;
using System.Collections.Generic;
using System.Reflection;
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

        private Medlem loggedInMedlem;
        public SejlklubMenuUI(BookingService bookingService, IBådeRepository bådRepository, IBegivenhederRepository eventRepository, IMedlemRepository memberRepository)
        {
            _bookingService = bookingService;
            _bådeRepository = bådRepository;
            _eventRepository = eventRepository;
            _memberRepository = memberRepository;

        }


        public void RunUI()
        {
            Console.WriteLine("Log ind med dit medlemsnummer:");
            int memberId = Convert.ToInt32(Console.ReadLine());

            try
            {
                loggedInMedlem = _memberRepository.GetById(memberId);


                // Admin-login
                if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Velkommen administrator {loggedInMedlem.MemberName}!Dejligt at du er her!!");
                    Console.ResetColor();
                    Console.WriteLine();
                    MainMenu();
                    return;
                }

                else
                    if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Velkommen {loggedInMedlem.MemberName}! Dejligt at du er her!!");
                        Console.ResetColor();
                        Console.WriteLine();
                        MainMenu();
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Velkommen {loggedInMedlem.MemberName}!");
                        Console.ResetColor();
                        Console.WriteLine();
                        MainMenu();
                        return;
                    }

            }
            catch (ArgumentException)
            {
                Console.WriteLine("Medlemsnummeret findes ikke. Prøv igen.");
                RunUI();
            }
        }

        public void MainMenu()
        {
            while (true)
            {

                Forening forening = new Forening("Hillerød Sejlklub", "Hillerød", "info@eksempel.dk", "www.eksempel.dk");
                Console.WriteLine($"Velkommen til {forening.Foreningsnavn}!!!!");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("        |    |    |");
                Console.WriteLine("       )_)  )_)  )_)");
                Console.WriteLine("      )___))___))___)");
                Console.WriteLine("     )____)____)_____)");
                Console.WriteLine("   _____|____|____|_____");
                Console.WriteLine("   \\                   /");
                Console.WriteLine(" ~~~~~~~~~~~~~~~~~~~~~~~");
                Console.ResetColor();
                Console.WriteLine("Vælg en mulighed:");
                if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                {
                    ShowAdminMenu();
                }
                else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)
                {
                    ShowBestyrelseMenu();
                }
                else
                {
                    ShowMemberMenu();

                }

                    int choice = Convert.ToInt32(Console.ReadLine());


                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Her kan du booke en båd:");
                            GetAllMembers();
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
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("Tillykke!!, du er tilmeldt!!");
                                Console.ResetColor();
                                Begivenheder begivenhed = _eventRepository.GetByName(eventName);

                                foreach (Medlem medlem in begivenhed.Participants)
                                {
                                    Console.WriteLine($"Deltager for {eventName} er: {medlem.MemberName}");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    MainMenu();
                                
                                }
                            }
                            break;



                        

                        case 5:

                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her er vores medlemmer:");
                            GetAllMembers();
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                            MainMenu();


                        }

                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)
                        {
                            Console.WriteLine("Du kan oprette en ny blog:");
                            // Opret blog logik her
                            
                            
                            
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();
                            MainMenu();
                                }

                        else if (loggedInMedlem.Type == Medlem.MemberType.Medlem)

                                    {
                                        Console.WriteLine("Du er logget ud.");
                                        RunUI();
                                    }
                                
                                break;

                    case 6:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du oprette et nyt medlem.\nIndtast medlemsnummer:");
                            int memberId = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Indtast navn: ");
                            string name = Console.ReadLine();

                            Console.Write("Indtast telefonnummer: ");
                            string phone = Console.ReadLine();

                            Medlem member = new Medlem(memberId, name, phone, Medlem.MemberType.Medlem);

                            _memberRepository.AddMember(member);
                            Console.WriteLine("Medlemmet er oprettet.");
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();
                            
                        }
                        break;
                }
                }


            }
        
    


        public void ShowMemberMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se alle bådene");
            Console.WriteLine("3.Begivenheder");
            Console.WriteLine("4.Blogs");
            Console.WriteLine("5.Log ud");
        }

        public void ShowBestyrelseMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se alle bådene");
            Console.WriteLine("3.Begivenheder");
            Console.WriteLine("4.Blogs");
            Console.WriteLine("5.Opret blog");
            Console.WriteLine("6.Log ud");
        }

        public void ShowAdminMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se alle bådene");
            Console.WriteLine("3.Begivenheder");
            Console.WriteLine("4.Blogs");
            Console.WriteLine("5.Vis alle medlemmer");
            Console.WriteLine("6.Opret medlem");
            Console.WriteLine("7.Opdater medlem");
            Console.WriteLine("8.Slet medlem");
            Console.WriteLine("9.Opret booking");
            Console.WriteLine("10.Vis alle bookinger");
            Console.WriteLine("11.Opdater booking");
            Console.WriteLine("12.Slet booking");
            Console.WriteLine("13.Log ud");
        }


       public void GetAllMembers() 
         {

           
            foreach (Medlem member in _memberRepository.GetAllMembers().Values)
            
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
    

