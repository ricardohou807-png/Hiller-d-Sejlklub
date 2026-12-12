using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static Medlem;

namespace Hillerød_Sejlklub.Shared
{
    public class SejlklubMenuUI
    {

        private BookingService _bookingService;

        private IBådeRepository _bådeRepository;

        private IBegivenhederRepository _eventRepository;

        private IMedlemRepository _memberRepository;

        private IBookingRepository _bookingRepository;

        private Medlem loggedInMedlem;
        public SejlklubMenuUI(BookingService bookingService, IBådeRepository bådRepository, IBegivenhederRepository eventRepository, IMedlemRepository memberRepository, IBookingRepository bookingRepository)
        {
            _bookingService = bookingService;
            _bådeRepository = bådRepository;
            _eventRepository = eventRepository;
            _memberRepository = memberRepository;
            _bookingRepository = bookingRepository;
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
                    Console.WriteLine($"Velkommen administrator {loggedInMedlem.MemberName}! Dejligt at du er her!!");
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
                        //.WriteLine("Her kan du booke en båd:");
                        //GetAllMembers();
                        //break;
                    
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Her kan du booke en båd:");
                        Console.ResetColor();
                        _bookingRepository.BookBoat(loggedInMedlem);
                        break;


                    case 2:
                        //  Console.WriteLine("Her er alle bådene:");
                        //  GetAllBoats();
                        //    

                        Console.WriteLine("Både der sejler med forventet ankomst:");
                        Getactiveboat();
                        Console.WriteLine("\nTryk en tast for at fortsætte...");
                        Console.ReadKey();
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


                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)

                        {
                            RunUI();
                        }
                        break;

                    case 7:

                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du opdatere et medlemm.\nIndtast medlemsnummeret på det medlem, du vil opdatere:");
                            int memberId = Convert.ToInt32(Console.ReadLine());
                            Medlem memberToUpdate = _memberRepository.GetById(memberId);
                            Console.WriteLine("Hvad vil du opdatere? (1) Navn, (2) Telefonnummer,(3) Type");
                            int updateChoice = Convert.ToInt32(Console.ReadLine());

                            switch (updateChoice)
                            {
                                case 1:
                                    Console.WriteLine("Indtast det nye navn:");
                                    string newName = Console.ReadLine();
                                    memberToUpdate.MemberName = newName;
                                    _memberRepository.UpdateMember(memberToUpdate);
                                    Console.WriteLine("Medlemmet er opdateret.");
                                    break;
                                case 2:
                                    Console.WriteLine("Indtast det nye telefonnummer: ");
                                    string newNumber = Console.ReadLine();
                                    memberToUpdate.Phone = newNumber;
                                    _memberRepository.UpdateMember(memberToUpdate);
                                    Console.WriteLine("Medlemmet er opdateret");
                                    break;

                                case 3:
                                    Console.WriteLine("Indtast den nye type (Medlem, Bestyrelse eller Admin):");
                                    string newType = Console.ReadLine();

                                    if (Enum.TryParse(newType, out MemberType type))
                                    {
                                        memberToUpdate.Type = type;
                                        _memberRepository.UpdateMember(memberToUpdate);

                                        Console.WriteLine("Medlemmet er opdateret");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Ugyldig medlemstype.");
                                    }
                                    break;





                            }
                        }
                        break;

                    case 8:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du slette et medlem.\nIndtast medlemsnummer:");
                            int memberId = Convert.ToInt32(Console.ReadLine());
                            Medlem member = _memberRepository.GetById(memberId);
                            _memberRepository.DeleteMember(member);
                            Console.WriteLine("Medlemmet er slettet.");
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                        }
                        break;

                    case 9:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du oprette en båd.\nIndtast bådens ID: ");
                            int boatId = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Indtast bådens navn: ");
                            string boatName = Console.ReadLine();

                            Console.WriteLine("Indtast bådens type: ");
                            string boatType = Console.ReadLine();

                            Console.WriteLine("Hvad er bådens model?: ");
                            string boatModel = Console.ReadLine();

                            Console.WriteLine("Hvad er bådens længden?: ");
                            double boatLength = Convert.ToDouble(Console.ReadLine());

                            Console.WriteLine("Indtast bådens byggeår");
                            int boatYear = Convert.ToInt32(Console.ReadLine());

                            Både båd = new Både(boatId, boatName, boatType, boatModel, boatLength, boatYear);

                            _bådeRepository.AddBoat(båd);
                            Console.WriteLine("Båden er oprettet.");
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                        }

                        break;

                    case 10:

                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du opdatere en båd\nIndtast bådens ID: ");
                            int boatId = Convert.ToInt32(Console.ReadLine());
                            Både boatToUpdate = _bådeRepository.GetById(boatId);
                            Console.WriteLine("Hvad vil du gerne opdatere?: (1) ID, (2) Navn, (3) Type, (4) Model, (5) Længde, (6) Byggeår");
                            int updateChoice = Convert.ToInt32(Console.ReadLine());

                            switch (updateChoice)
                            {

                                case 1:
                                    Console.WriteLine("Indtast det nye ID:");
                                    int newId = Convert.ToInt32(Console.ReadLine());
                                    boatToUpdate.BoatId = newId;
                                    _bådeRepository.UpdateBoat(boatToUpdate);
                                    Console.WriteLine("Båden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;

                                case 2:
                                    Console.WriteLine("Indtast det nye navn:");
                                    string newName = Console.ReadLine();
                                    boatToUpdate.BoatName = newName;
                                    _bådeRepository.UpdateBoat(boatToUpdate);
                                    Console.WriteLine("Båden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;

                                case 3:
                                    Console.WriteLine("Indtast bådens type:");
                                    string newType = Console.ReadLine();
                                    boatToUpdate.Type = newType;
                                    _bådeRepository.UpdateBoat(boatToUpdate);
                                    Console.WriteLine("Båden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;

                                case 4:
                                    Console.WriteLine("Indtast bådens model:");
                                    string newModel = Console.ReadLine();
                                    boatToUpdate.Model = newModel;
                                    _bådeRepository.UpdateBoat(boatToUpdate);
                                    Console.WriteLine("Båden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;

                                case 5:
                                    Console.WriteLine("Indtast bådens byggeår:");
                                    int newYear = Convert.ToInt32(Console.ReadLine());
                                    boatToUpdate.ByggeÅr = newYear;
                                    _bådeRepository.UpdateBoat(boatToUpdate);
                                    Console.WriteLine("Båden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;
                            }


                        }
                        break;
                    case 11:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {


                        }
                        break;

                    case 12:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du slette en båd.\nIndtast bådens ID: ");
                            int boatId = Convert.ToInt32(Console.ReadLine());
                            Både boat = _bådeRepository.GetById(boatId);
                            _bådeRepository.DeleteBoat(boat);
                            Console.WriteLine("Båden er slettet");
                            Console.WriteLine("\nTryk en tast for at fortsætte...");
                            Console.ReadKey();
                        }
                        break;

                    case 13:

                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {

                            Console.WriteLine("Her kan du oprette en ny begivenhed.\nIndtast begivenhedsnavn:");
                            string eventName = Console.ReadLine();

                            Console.WriteLine("Indtast beskrivelsen ");
                            string description = Console.ReadLine();

                            Console.WriteLine("Indtast starttidspunkt: dd-MM-yyyy HH:mm");
                            DateTime startTime = Convert.ToDateTime(Console.ReadLine());


                            Console.WriteLine("Indtast sluttidspunkt: dd-MM-yyyy HH:mm");
                            DateTime endTime = Convert.ToDateTime(Console.ReadLine());

                            Console.WriteLine("Indtast stedet: ");
                            string location = Console.ReadLine();

                            Begivenheder Event = new Begivenheder(eventName, description, startTime, endTime, location);

                            _eventRepository.AddEvent(Event);
                            Console.WriteLine("Begivenheden er oprettet.");
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                        }
                        break;

                    case 14:
                        if(loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du opdatere en begivenhed.\nIndtast begivenhedsnavn: ");
                            string eventName = Console.ReadLine();
                            Begivenheder eventToUpdate = _eventRepository.GetByName(eventName);
                            Console.WriteLine("Hvad vil du gerne opdatere: (1) Begivenhedsnavn, (2) Beskrivelsen, (3) Starttidspunkt, (4) Sluttidspunkt, (5) Sted");
                            int updateChoice = Convert.ToInt32(Console.ReadLine());

                            switch (updateChoice)
                            {
                                case 1:
                                    Console.WriteLine("Indtast det nye navn:");
                                    string newName = Console.ReadLine();
                                    eventToUpdate.EventName = newName;
                                    _eventRepository.UpdateEvent(eventToUpdate);
                                    Console.WriteLine("Begivenheden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;
                                case 2:
                                    Console.WriteLine("Indtast den nye beskrivelse:");
                                    string newDescription = Console.ReadLine();
                                    eventToUpdate.Description = newDescription;
                                    _eventRepository.UpdateEvent(eventToUpdate);
                                    Console.WriteLine("Begivenheden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;
                                case 3:
                                    Console.WriteLine("Indtast det nye starttidspunkt:");
                                    DateTime newStart = Convert.ToDateTime(Console.ReadLine());
                                    eventToUpdate.StartTime = newStart;
                                    _eventRepository.UpdateEvent(eventToUpdate);
                                    Console.WriteLine("Begivenheden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;
                                case 4:
                                    Console.WriteLine("Indtast det nye sluttidspunkt:");
                                    DateTime newEnd = Convert.ToDateTime(Console.ReadLine());
                                    eventToUpdate.EndTime = newEnd;
                                    _eventRepository.UpdateEvent(eventToUpdate);
                                    Console.WriteLine("Begivenheden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;
                                case 5:
                                    Console.WriteLine("Indtast det nye sted:");
                                    string newLocation = Console.ReadLine();
                                    eventToUpdate.Location = newLocation;
                                    _eventRepository.UpdateEvent(eventToUpdate);
                                    Console.WriteLine("Begivenheden er opdateret.");
                                    Console.WriteLine("\nTryk på en tast for at fortsætte...");
                                    Console.ReadKey();
                                    break;

                                 }
                           }
                        break;

                    case 15:
                        
                                if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                                {
                                    Console.WriteLine("Her kan du slette en begivenhed.\nIndtast begivenhedensnavn: ");
                                    string eventName = Console.ReadLine();
                                    Begivenheder Event = _eventRepository.GetByName(eventName);
                                    _eventRepository.DeleteEvent(Event);
                                    Console.WriteLine("Begivenheden er slettet");
                                    Console.WriteLine("\nTryk en tast for at fortsætte...");
                                    Console.ReadKey();
                                }
                                break;
                            
                    case 16:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            RunUI();
                        }
                        break;

                    case 17: // Afslut programmet
                        Console.Clear();
                        Console.WriteLine("Tak for denne gang!");
                        Environment.Exit(0);
                        break;



                }


            }

        }
    


        
    


        public void ShowMemberMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se forventet ankomst for bådene");
            Console.WriteLine("3.Ankommet");
            Console.WriteLine("4.Begivenheder");
            Console.WriteLine("5.Blogs");
            Console.WriteLine("6.Log ud");
        }

        public void ShowBestyrelseMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se forventet ankomst for bådene");
            Console.WriteLine("3.Ankommet");
            Console.WriteLine("4.Begivenheder");
            Console.WriteLine("5.Blogs");
            Console.WriteLine("6.Opret blog");
            Console.WriteLine("7.Log ud");
        }

        public void ShowAdminMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se forventet ankomst for bådene");
            Console.WriteLine("3.Ankommet");
            Console.WriteLine("4.Begivenheder");
            Console.WriteLine("5.Blogs");
            Console.WriteLine("6.Opret blog");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Medlemmer");
            Console.ResetColor();
            Console.WriteLine("7.Vis alle medlemmer");
            Console.WriteLine("6.Opret medlem");  //kun admin
            Console.WriteLine("7.Opdater medlem");
            Console.WriteLine("8.Slet medlem");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Bådene");
            Console.ResetColor();
            Console.WriteLine("9.Opret en båd");
            Console.WriteLine("10.Opdater en båd");
            Console.WriteLine("11.Anmelde Reparation/Vedligeholdelse");
            Console.WriteLine("Log med fejlene");
           //  VedligeholdelsesLog per båd
            Console.WriteLine("12.Slet en båd");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Begivenheder");
            Console.ResetColor();
            Console.WriteLine("13.Opret en begivenhed");
            Console.WriteLine("14.Opdater en begivenhed");
            Console.WriteLine("15.Slet en begivenhed");
            Console.WriteLine("16.Log ud - vælg ny profil");
            Console.WriteLine("17.Luk programmet");
        }


        public void GetAllMembers() // Admin menu 6
        {


            foreach (Medlem member in _memberRepository.GetAllMembers().Values)

                Console.WriteLine(member);

        }

        public void GetAllBoats() // Admin menu ?
        {

            foreach (Både boat in _bådeRepository.GetAllBoats())
            {
                Console.WriteLine(boat);
            }
        }

        public void GetAllEvents() // Admin menu 3
        {
            foreach (Begivenheder begivenhed in _eventRepository.GetAllEvents())
            {
                Console.WriteLine(begivenhed);
                Console.WriteLine();
            }
        }


        public void Getactiveboat() //Admin menu 2
        {

            foreach (Booking booking in _bookingRepository.Getactiveboat())
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine(booking);
                Console.ResetColor();
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

        }
    }
}



