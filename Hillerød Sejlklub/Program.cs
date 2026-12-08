
//<<<<<<< HEAD
using Hillerød_Sejlklub;

Booking booking1 = new Booking(80001, 1001, 101, "København", "07-12-2026 13:50", "07-12-2026 19:00", true, BookingType.Booking);
Booking booking2 = new Booking(80002, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", true, BookingType.Booking);
Booking booking3 = new Booking(80003, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", false, BookingType.Booking);
Booking booking4 = new Booking(80004, 9999, 101, "København", "07-12-2026 10:50", "27-01-2027 19:00", true, BookingType.Vedligeholdelse);
Booking booking5 = new Booking(80005, 9999, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", true, BookingType.Reparation);

//booking1.Getactiveboat("Havfruen");
//booking1.Getactiveboat("Havdamen");
//booking1.Getactiveboat("Havpersonen");

//<<<<<<< HEAD
//=======

//>>>>>>> 10937128053bf3f0c7d52378e053252eac0df16c
Blog blog1 = new Blog("Sommerfest", "Vi holder sommerfest den 15. juni kl. 18:00. Kom og vær med til en aften fyldt med sjov og hygge!", "sommerfest.jpg");

IMedlemRepository medlemRepository = new MedlemRepositoryDict();
medlemRepository.AddMember(new Medlem(1001, "Jens Jensen", "23456272", Medlem.MemberType.Admin));
medlemRepository.AddMember(new Medlem(1002,"Torben Sørensen", "23456272", Medlem.MemberType.Bestyrelse));
medlemRepository.AddMember(new Medlem(1003, "Stine Hansen", "23563482", Medlem.MemberType.Medlem));
medlemRepository.AddMember(new Medlem(9999, "Vedligehold og rep", "35634821", Medlem.MemberType.Medlem));



IBådeRepository bådRepository = new BådeRepositoryList();
bådRepository.AddBoat(new Både(101, "Havfruen", "5.5", "Motorbåd",2.00,2025));
bådRepository.AddBoat(new Både(102, "Havdamen", "6.0", "Sejlbåd",1.50,2025));

IBegivenhederRepository begivenhederRepository = new BegivenhederRepository();
begivenhederRepository.AddEvent(new Begivenheder("Sommerfest", "Vi fejrer Sankt Hans", new DateTime(2026, 6, 15, 18, 00, 00), new DateTime(2026, 6, 15, 22, 00, 00), "Hillerød Sejlklub"));
begivenhederRepository.AddEvent(new Begivenheder("Påskefrokost","Vi hygger os", new DateTime(2026, 4, 5, 13, 00, 00), new DateTime(2026, 4, 5, 18, 00, 00), "Hillerød Sejlklub"));
SejlklubMenuUI menuUI = new SejlklubMenuUI(new BookingService(), bådRepository, begivenhederRepository,medlemRepository);
menuUI.RunUI();