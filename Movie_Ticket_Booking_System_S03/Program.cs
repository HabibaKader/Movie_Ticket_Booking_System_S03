using Movie_Ticket_Booking_System.Enum;
using Movie_Ticket_Booking_System_S03;

namespace Movie_Ticket_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("IMAX Cinema");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120m, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 150m, true);
            Ticket t3 = new IMAXTicket("Dune", 180m, true);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========= Statistics =========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

            cinema.CloseCinema();
        }
    }
}
