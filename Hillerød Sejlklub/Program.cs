
//<<<<<<< HEAD
using Hillerød_Sejlklub;
using Hillerød_Sejlklub.Shared;


// DATA
//***********
IBookingRepository bookingRepository =
    new BookingRepositoryDict();
bookingRepository.addBooking(new Booking(80001, 1001, 101, "København", "12-12-2026 13:50", "12-12-2026 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80007, 1001, 101, "København", "14-12-2026 13:50", "14-12-2026 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80008, 1001, 101, "København", "16-12-2026 13:50", "16-12-2026 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80006, 1001, 101, "København", "13-12-2026 13:50", "13-12-2026 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80009, 1001, 101, "København", "19-01-2027 13:50", "12-02-2027 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80010, 9999, 101, "København", "15-12-2026 07:00", "15-01-2027 19:00", true, BookingType.Vedligeholdelse));
bookingRepository.addBooking(new Booking(80011, 9999, 101, "København", "18-12-2026 10:50", "18-01-2027 19:00", true, BookingType.Reparation));

bookingRepository.addBooking(new Booking(80002, 1001, 102, "København", "13-12-2026 10:50", "18-12-2026 19:00", true, BookingType.Booking));
bookingRepository.addBooking(new Booking(80003, 1001, 103, "København", "07-12-2026 10:50", "07-02-2027 19:00", false, BookingType.Booking));
bookingRepository.addBooking(new Booking(80004, 9999, 104, "København", "07-12-2026 10:50", "27-01-2027 19:00", true, BookingType.Vedligeholdelse));
bookingRepository.addBooking(new Booking(80005, 9999, 105, "København", "07-12-2026 10:50", "19-12-2026 19:00", true, BookingType.Reparation));

//booking1.Getactiveboat("Havfruen");
//booking1.Getactiveboat("Havdamen");
//booking1.Getactiveboat("Havpersonen");

//<<<<<<< HEAD
//=======

IBlogRepository blogRepository = new BlogRepository();
blogRepository.AddBlog(new Blog(1,"Sommerfest", "Vi holder sommerfest den 15. juni kl. 18:00. Kom og vær med til en aften fyldt med sjov og hygge!"));

IMedlemRepository medlemRepository = new MedlemRepositoryDict();
medlemRepository.AddMember(new Medlem(1001, "Jens Jensen", "23456272", Medlem.MemberType.Admin));
medlemRepository.AddMember(new Medlem(1002,"Stine Hansen", "23456272", Medlem.MemberType.Bestyrelse));
medlemRepository.AddMember(new Medlem(1003, "Torben Sørensen", "23563482", Medlem.MemberType.Medlem));
medlemRepository.AddMember(new Medlem(1004, "Lars Kjærgaard", "35634821", Medlem.MemberType.Medlem));



IBådeRepository bådRepository = new BådeRepositoryList();
bådRepository.AddBoat(new Både(101, "Havfruen", "5.5", "Motorbåd",2.00,2025));
bådRepository.AddBoat(new Både(102, "Havdamen", "6.0", "Sejlbåd",1.50,2025));
bådRepository.AddBoat(new Både(103, "Havpersonen", "5.5", "Sejlbåd", 1.50, 2025));
bådRepository.AddBoat(new Både(104, "Perle", "6.0", "Motorbåd", 1.50, 2025));
bådRepository.AddBoat(new Både(105, "Havstrygeren", "6.0", "Sejlbåd", 1.50, 2025));

IBegivenhederRepository begivenhederRepository = new BegivenhederRepository();
begivenhederRepository.AddEvent(new Begivenheder("Sommerfest", "Vi fejrer Sankt Hans", new DateTime(2026, 6, 15, 18, 00, 00), new DateTime(2026, 6, 15, 22, 00, 00), "Hillerød Sejlklub"));
begivenhederRepository.AddEvent(new Begivenheder("Påskefrokost","Vi hygger os", new DateTime(2026, 4, 5, 13, 00, 00), new DateTime(2026, 4, 5, 18, 00, 00), "Hillerød Sejlklub"));

VedligeholdelsesLog report1 = new VedligeholdelsesLog(1, 101, 1001, new DateTime(2026, 12, 13,18,00,00), "Motor skal skiftes", false, VedligeholdelsesLog.LogType.Reparation);
VedligeholdelsesLog report2 = new VedligeholdelsesLog(1, 104, 1001, new DateTime(2026, 10, 13, 18, 00, 00), "Båden skal males", false, VedligeholdelsesLog.LogType.Vedligeholdelse);
bådRepository.AddMaintenanceLog(101, report2);
bådRepository.AddMaintenanceLog(104, report2);

// MENU
//***********

SejlklubMenuUI menuUI = new SejlklubMenuUI(new BookingService(), bådRepository, begivenhederRepository,medlemRepository,bookingRepository,blogRepository);

menuUI.RunUI();
