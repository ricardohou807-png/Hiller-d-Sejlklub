



Forening forening = new Forening(
    "Hillerød Sejlklub",
    "Hillerød",
    "info@eksempel.dk",
    "www.eksempel.dk"
);



Booking booking1 = new Booking(80001, 1001, 101, "København", "07-12-2026 13:50", "07-12-2026 19:00", true);
Booking booking2 = new Booking(80002, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", true);
Booking booking3 = new Booking(80003, 1001, 101, "København", "07-12-2026 10:50", "07-12-2026 19:00", false);


booking1.Getactiveboat("Havfruen");
booking1.Getactiveboat("Havdamen");
booking1.Getactiveboat("Havpersonen");


