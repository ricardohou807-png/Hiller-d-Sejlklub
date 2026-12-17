using System;
using System.Collections.Generic;
using System.Linq.Expressions;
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

        private IBlogRepository _blogRepository;

        private Medlem loggedInMedlem;
        public SejlklubMenuUI(BookingService bookingService, IBådeRepository bådRepository, IBegivenhederRepository eventRepository, IMedlemRepository memberRepository, IBookingRepository bookingRepository, IBlogRepository blogRepository)
        {
            _bookingService = bookingService;
            _bådeRepository = bådRepository;
            _eventRepository = eventRepository;
            _memberRepository = memberRepository;
            _bookingRepository = bookingRepository;
            _blogRepository = blogRepository;
        }


        public void RunUI()
        {
            Console.WriteLine("Log ind med et af de følgende medlemsnumre: 1001,1002,1003,1004");
            int memberId = Convert.ToInt32(Console.ReadLine());

            try
            {
                loggedInMedlem = _memberRepository.GetById(memberId);
                Console.Clear();

                // Admin-login
                if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Velkommen administrator {loggedInMedlem.MemberName}! Dejligt at du er her!!");
                    Console.ResetColor();
                    MainMenu();
                    return;
                }

                else
                    if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Velkommen bestyrelsesmedlem {loggedInMedlem.MemberName}! Dejligt at du er her!!");
                        Console.ResetColor();
                        Console.WriteLine();
                        MainMenu();
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Velkommen {loggedInMedlem.MemberName}! Dejligt at du er her!");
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
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Tak fordi at har booke en båd:");
                        Console.ResetColor();
                       _bookingRepository.BookBoat(loggedInMedlem);
                        Console.ResetColor();

                        Console.WriteLine("\nTryk på en tast for at fortsætte...");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;


                    case 2:
                        
                        Console.Clear();
                        Console.WriteLine("Både der sejler med forventet ankomst:");
                        Getactiveboat();
                        Console.WriteLine("\nTryk en tast for at fortsætte...");
                        Console.ReadKey();
                        break;

                    case 3:

                        // Ankomst
                        Console.Clear();
                        Bookingreturn hjemkomst = new Bookingreturn(_bådeRepository);

                        hjemkomst.Bookingreturnmetode(_bookingRepository);

                        Console.WriteLine("\nTryk en tast for at fortsætte...");
                        Console.ReadKey();

                        break;

                    case 4:

                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her er vores medlemmer:");
                            GetAllMembers();
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                            MainMenu();
                        }


                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse || loggedInMedlem.Type == Medlem.MemberType.Medlem)
                        {
                            Console.WriteLine("Vores begivenheder er:");
                            GetAllEvents();
                            Console.WriteLine("Vil du tilmelde dig til en begivenhed? (ja/nej)");
                            string answer2 = Console.ReadLine();


  try { 
                            if (answer2 == "ja")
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


                            else if (answer2 == "nej")
                            {
                                Console.WriteLine("Tak for svar, vi ses næste gang!!!");
                                Console.WriteLine();
                            }
                                else
                                {
                                    throw new ArgumentException();
                                }
                            }

                            catch(ArgumentException)
                            {
                                 Console.WriteLine("Jeg forstår ikke dit svar. Skriv ja eller nej.Tryk 4 igen..");
                                 Console.WriteLine();
                            }
                        }
                        break;


                    case 5:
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


                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse || loggedInMedlem.Type == Medlem.MemberType.Medlem)
                        {
                            Console.WriteLine("Her er vores blogs:");
                            GetAllBlogs();
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                            MainMenu();
                        }
                        break;

                    case 6:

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

                                default:
                                    Console.WriteLine($"Ugyldigt valg");
                                    break;
                            }

                        }




                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)
                        {

                            Console.WriteLine("Her kan du oprette en blog\nIndtast blognummer: ");
                            int blogNr = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Hvad er blogs navnet?: ");
                            string blogName = Console.ReadLine();

                            Console.WriteLine("Skriv bloggen: ");
                            string blogContent = Console.ReadLine();

                            Blog blog = new Blog(blogNr, blogName, blogContent);

                            _blogRepository.AddBlog(blog);
                            Console.WriteLine("Bloggen er oprettet");
                            Console.WriteLine("\nTryk en tast for at fortsætte...");
                            Console.ReadKey();

                        }

                        else if (loggedInMedlem.Type == Medlem.MemberType.Medlem)
                        {
                            RunUI();
                        }


                        break;



                    case 7:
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

                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)

                        {
                            Console.WriteLine("Her kan du redigere indlæggene\nIndtast blogs nummeret: ");
                            int blogNr = Convert.ToInt32(Console.ReadLine());
                            Blog blogToUpdate = _blogRepository.GetById(blogNr);
                            Console.WriteLine("Hvad vil du gerne redigere? (1) Blogsnummer, (2) Blogsnavn, (3) Blogsindhold");
                            int updateChoice = Convert.ToInt32(Console.ReadLine());

                            switch (updateChoice)
                            {
                                case 1:
                                    Console.WriteLine("Indtast det nye nummer: ");
                                    int newId = Convert.ToInt32(Console.ReadLine());
                                    blogToUpdate.BlogId = newId;
                                    _blogRepository.UpdateBlog(blogToUpdate);
                                    Console.WriteLine("Bloggen er redigeret");
                                    Console.WriteLine("\nTryk en tast for fortsætte");
                                    Console.ReadKey();
                                    break;

                                case 2:
                                    Console.WriteLine("Indtast det nye navn");
                                    string newName = Console.ReadLine();
                                    blogToUpdate.BlogName = newName;
                                    _blogRepository.UpdateBlog(blogToUpdate);
                                    Console.WriteLine("Bloggen er redigeret");
                                    Console.WriteLine("\nTryk en tast for fortsætte");
                                    Console.ReadKey();
                                    break;

                                case 3:
                                    Console.WriteLine("Skriv det nye indhold");
                                    string newContent = Console.ReadLine();
                                    blogToUpdate.Content = newContent;
                                    _blogRepository.UpdateBlog(blogToUpdate);
                                    Console.WriteLine("Bloggen er redigeret");
                                    Console.WriteLine("\nTryk en tast for fortsætte");
                                    Console.ReadKey();
                                    break;

                            }
                        }


                        break;

                    case 8:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine();
                            Console.WriteLine("Her er vores både:");
                            Console.WriteLine();
                            GetAllBoats();
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                            MainMenu();
                        }

                        else if (loggedInMedlem.Type == Medlem.MemberType.Bestyrelse)

                        {
                            RunUI();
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
                            Console.WriteLine("Indtast båden ID:");
                            int boatID = Convert.ToInt32(Console.ReadLine());
                            Både BoatToUpdate = _bådeRepository.GetById(boatID);

                            if (BoatToUpdate != null)
                            {
                                Console.WriteLine("Hvad vil tu gerne anmelde?\n(1) Vedligeholdelse, (2) Reparation");
                                int report = Convert.ToInt32(Console.ReadLine());
                                VedligeholdelsesLog.LogType logType = VedligeholdelsesLog.LogType.Vedligeholdelse;

                                switch (report)
                                {
                                    case 1:
                                        logType = VedligeholdelsesLog.LogType.Vedligeholdelse;
                                        break;
                                    case 2:
                                        logType = VedligeholdelsesLog.LogType.Reparation;
                                        break;
                                    default:
                                        Console.WriteLine("Ugyldilt valg.");
                                        break;
                                }




                                if (report == 1 || report == 2)
                                {
                                    Console.WriteLine("Beskriv reparationen eller vedligeholdelsen");
                                    string description = Console.ReadLine();
                                    VedligeholdelsesLog newLog = new VedligeholdelsesLog(1, boatID, loggedInMedlem.MemberId, DateTime.Now, description, false, logType);
                                    _bådeRepository.AddMaintenanceLog(boatID, newLog);
                                    Console.WriteLine("Anmeldensen er gemt");
                                    Console.WriteLine($"Navn: {BoatToUpdate.BoatName}");
                                    Console.WriteLine($"ID: {BoatToUpdate.BoatId}");
                                    Console.WriteLine($"Type: {BoatToUpdate.Type}");
                                    Console.WriteLine($"Model: {BoatToUpdate.Model}");
                                    Console.WriteLine($"Længde: {BoatToUpdate.Length}");
                                    Console.WriteLine($"Byggeår: {BoatToUpdate.ByggeÅr}");

                                    // Printer Fejllog med rød farve
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("\nFejllog:");
                                    Console.ResetColor();

                                    // Printer anmeldelserne
                                    foreach (VedligeholdelsesLog anmeldelse in BoatToUpdate.reports)
                                    {
                                        Console.WriteLine(anmeldelse);
                                    }

                                    Console.WriteLine("Tryk en tast for at fortsætte...");
                                    Console.ReadKey();


                                }
                                else
                                {
                                    Console.WriteLine("Ugyldigt valg");
                                }
                            }
                        }
                        break;

                    case 12:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Både på værksted:");

                            GetBoatsOnWorkshop();

                            Console.WriteLine("Tryk en tast for at fortsætte...");
                            Console.ReadKey();
                        }
                        break;

                    case 13:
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

                    case 14:

                        Console.WriteLine("Vores begivenheder er:");
                        GetAllEvents();
                        Console.WriteLine("Vil du tilmelde dig til en begivenhed? (ja/nej)");
                        string answer1 = Console.ReadLine();
                  
                    try
                        { 
                        if (answer1 == "ja")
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
                        else if (answer1 == "nej")
                        {
                            Console.WriteLine("Tak for svar, vi ses næste gang!!!");
                            Console.WriteLine();
                        }
                        else
                        {
                            throw new ArgumentException();
                        }
                }

                            catch(ArgumentException)
                            {
                    Console.WriteLine("Jeg forstår ikke dit svar. Skriv ja eller nej.Tryk 14 igen..");
                    Console.WriteLine();
                }
                break;

            
                
            

                        
                
                        

                    case 15:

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

                    case 16:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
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

                    case 17:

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


                    case 18:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine();
                            Console.WriteLine("Her er vores blogs:");
                            Console.WriteLine();
                            GetAllBlogs();
                            Console.WriteLine("\nTryk på en tast for at fortsætte...");
                            Console.ReadKey();

                            MainMenu();
                        }
                        break;
                    

                    case 19:
                        if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                        {
                            Console.WriteLine("Her kan du oprette en blog\nIndtast blognummer: ");
                            int blogNr = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Hvad er blogs navnet?: ");
                            string blogName = Console.ReadLine();

                            Console.WriteLine("Skriv bloggen: ");
                            string blogContent = Console.ReadLine();

                            Blog blog = new Blog(blogNr, blogName, blogContent);

                            _blogRepository.AddBlog(blog);
                            Console.WriteLine("Bloggen er oprettet");
                            Console.WriteLine("\nTryk en tast for at fortsætte...");
                            Console.ReadKey();
                        }
                            break;
                        

                    case 20:

                    if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                    {
                        Console.WriteLine("Her kan du redigere indlæggene\nIndtast blogs nummeret: ");
                        int blogNr = Convert.ToInt32(Console.ReadLine());
                        Blog blogToUpdate = _blogRepository.GetById(blogNr);
                        Console.WriteLine("Hvad vil du gerne redigere? (1) Blogsnummer, (2) Blogsnavn, (3) Blogsindhold");
                        int updateChoice = Convert.ToInt32(Console.ReadLine());

                        switch (updateChoice)
                        {
                            case 1:
                                Console.WriteLine("Indtast det nye nummer: ");
                                int newId = Convert.ToInt32(Console.ReadLine());
                                blogToUpdate.BlogId = newId;
                                _blogRepository.UpdateBlog(blogToUpdate);
                                Console.WriteLine("Bloggen er redigeret");
                                Console.WriteLine("\nTryk en tast for fortsætte");
                                Console.ReadKey();
                                break;

                            case 2:
                                Console.WriteLine("Indtast det nye navn");
                                string newName = Console.ReadLine();
                                blogToUpdate.BlogName = newName;
                                _blogRepository.UpdateBlog(blogToUpdate);
                                Console.WriteLine("Bloggen er redigeret");
                                Console.WriteLine("\nTryk en tast for fortsætte");
                                Console.ReadKey();
                                break;

                            case 3:
                                Console.WriteLine("Skriv det nye indhold");
                                string newContent = Console.ReadLine();
                                blogToUpdate.Content = newContent;
                                _blogRepository.UpdateBlog(blogToUpdate);
                                Console.WriteLine("Bloggen er redigeret");
                                Console.WriteLine("\nTryk en tast for fortsætte");
                                Console.ReadKey();
                                break;

                        }
                    }
                        break;
                    

                    case 21:
                         if (loggedInMedlem.Type == Medlem.MemberType.Admin)
                            {
                                RunUI();
                            }
                            break;

                        case 22: // Afslut programmet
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
            Console.WriteLine("7.Redigere blog");
            Console.WriteLine("8.Log ud");
        }

        public void ShowAdminMenu()
        {
            Console.WriteLine("1.Book en båd");
            Console.WriteLine("2.Se forventet ankomst for bådene");
            Console.WriteLine("3.Ankommet");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Medlemmer                                                 ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Begivenheder                                               ");
            Console.ResetColor();
            Console.WriteLine("4.Vis alle medlemmer                                      14.Begivenheder");
            Console.WriteLine("5.Opret medlem                                            15.Opret en begivenhed ");  
            Console.WriteLine("6.Opdater medlem                                          16.Opdater en begivenhed ");
            Console.WriteLine("7.Slet medlem                                             17.Slet en begivenhed");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Bådene                                                    ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Blog");
            Console.ResetColor();
            Console.WriteLine("8.Vis alle bådene                                         18.Vis alle blogs");
            Console.WriteLine("9.Opret en båd                                            19.Opret blog");
            Console.WriteLine("10.Opdater en båd                                         20.Redigere blog");
            Console.WriteLine("11.Anmelde reparation/vedligeholdelse");                     
            Console.WriteLine("12.Vis bådene på værksted");
            Console.WriteLine("13.Slet en båd");
            Console.WriteLine();
           
            Console.WriteLine("21.Log ud - vælg ny profil                                22.Luk programmet");
        }


        public void GetAllMembers() // Admin menu 6
        {


            foreach (Medlem member in _memberRepository.GetAllMembers().Values)

                Console.WriteLine(member);

        }

        public void GetAllBoats()
        {
            foreach (Både boat in _bådeRepository.GetAllBoats())
            {
                // Printer bådens oplysninger
                Console.WriteLine($"Navn: {boat.BoatName}");
                Console.WriteLine($"ID: {boat.BoatId}");
                Console.WriteLine($"Type: {boat.Type}");
                Console.WriteLine($"Model: {boat.Model}");
                Console.WriteLine($"Længde: {boat.Length}");
                Console.WriteLine($"Byggeår: {boat.ByggeÅr}");

                // Printer Fejllog med rød farve
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Fejllog:");
               
                Console.ResetColor();

                // Printer bådens anmeldelser
                foreach (VedligeholdelsesLog report in boat.reports)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Dato: {report.ReportDate:dd-MM-yyyy}");
                    Console.WriteLine($"Type: {report.Type}");
                    Console.WriteLine($"Fejl: {report.Description}");
                    Console.WriteLine($"Løst: {(report.IsResolved ? "Ja" : "Nej")}");
                    Console.ResetColor();
                    Console.WriteLine();
                }

            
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

        public void GetAllBlogs()
        { 
        foreach (Blog blog in _blogRepository.GetAllBlogs().Values)
            {
            Console.WriteLine(blog);
            }   
}

        public void Getactiveboat()
    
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

        public void GetBoatsOnWorkshop()
        {
            foreach (Både boat in _bådeRepository.GetAllBoats())
            {
                foreach (VedligeholdelsesLog log in boat.reports)
                {
                    if (!log.IsResolved && (log.Type == VedligeholdelsesLog.LogType.Reparation || log.Type == VedligeholdelsesLog.LogType.Vedligeholdelse))
                    {
                        Console.WriteLine($"Båd: {boat.BoatName}");
                        Console.WriteLine($"Båd ID : {boat.BoatId}");
                        Console.WriteLine($"Type: {log.Type}");
                        Console.WriteLine($"Beskrivelse: {log.Description}");
                        Console.WriteLine($"Anmeldelsesdato: {log.ReportDate}");
                        Console.WriteLine($"-----------------------");
                    }
                }
            }
        }
    }
}



