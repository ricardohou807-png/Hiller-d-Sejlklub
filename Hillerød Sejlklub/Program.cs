
//<<<<<<< HEAD
using Hillerød_Sejlklub;

Booking booking1 = new Booking(80001, 1001, 101, "København", "07-12-2026 13:50", "07-12-2026 19:00", true, BookingType.Booking);
Booking booking2 = new Booking(80002, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", true, BookingType.Booking);
Booking booking3 = new Booking(80003, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", false, BookingType.Booking);
Booking booking4 = new Booking(80004, 1001, 101, "København", "07-12-2026 10:50", "07-01-2027 19:00", true, BookingType.Vedligeholdelse);
Booking booking5 = new Booking(80005, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", true, BookingType.Reparation);

//booking1.Getactiveboat("Havfruen");
//booking1.Getactiveboat("Havdamen");
//booking1.Getactiveboat("Havpersonen");

//<<<<<<< HEAD
//=======

//>>>>>>> 10937128053bf3f0c7d52378e053252eac0df16c


//IMedlemRepository medlemRepository = new MedlemRepositoryDict();
//medlemRepository.AddMember(new Medlem(1001, "Jens Jensen", "23456272"));
//medlemRepository.AddMember(new Medlem(1002,"Torben Sørensen", "23456272"));


IBådeRepository bådRepository = new BådeRepositoryList();
bådRepository.AddBoat(new Både(101, "Havfruen", "5.5", "Motorbåd",2.00,2025));
bådRepository.AddBoat(new Både(102, "Havdamen", "6.0", "Sejlbåd",1.50,2025));

SejlklubMenuUI menuUI = new SejlklubMenuUI(new BookingService());
menuUI.RunUI();