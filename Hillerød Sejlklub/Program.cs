



using Hillerød_Sejlklub;


Booking booking1 = new Booking(80001, 1001, 101, "København", "03-12-2026 13:50", "03-12-2026 19:00");
Booking booking2 = new Booking(80001, 1001, 101, "København", "04-12-2026 10:50", "04-12-2026 19:00");
Booking booking3 = new Booking(80001, 1001, 101, "København", "04-12-2026 10:50", "04-12-2026 19:00");

booking1.Getactiveboat("Havfruen");
booking1.Getactiveboat("Havdamen");
booking1.Getactiveboat("Havpersonen");

