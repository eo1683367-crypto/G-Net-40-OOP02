using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_OOP02.Classes
{
    // 3. Create a `Cinema` class that holds up to 20 tickets using a private array.Add the following:
    //Allow User To get and set tickets by index if the index is out of range,
    //the getter returns null and the setter does nothing.
    //Allow User To Get Movie By movieName that returns the first ticket found matching the given movie name,
    //or null if not found.
    //A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot.Returns true if added,
    //false if the cinema is full.
    internal class Cinema
    {
        #region Attribute
        private Ticket[] tickets = new Ticket[20];
        #endregion

        #region Indexers

        //first indexer...
        public Ticket? this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                   return tickets[index];

                   return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                {
                    tickets[index] = value;
                }
            }
        }

        //second indexer...
        public Ticket? this[string movieName]
        {
            get => tickets.FirstOrDefault(t => t != null &&
                   t.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region Methods
        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] is null)
                {
                    tickets[i] = ticket;
                    return true;
                }        
            }
            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine(" ======== All Tickets ======== \n");
            for (int i = 0; i < 3; i++)
            {
                Ticket? ticket = this[i]; // علشان استخدم ال indexer 
                
                    if (ticket is null) continue; // تجاهل الـ slots الفاضية
                    Console.WriteLine($"Ticket #{ticket.TicketId} | {ticket.MovieName} | {ticket.Type} | Seat: {ticket.SeatLocation.Row}-{ticket.SeatLocation.Number} | Price: {ticket.Price} EGP | After Tax: {ticket.PriceAfterTax} EGP");
                
            }
        }

        public void SearchByMovieName(string moviename)
        {
            Console.WriteLine(" ======== Search by Movie ======== \n");
           
            
                Ticket? ticket = this[moviename]; //  بيستخدم الـ string indexer

                if (ticket is not null)
                {
                    Console.WriteLine($"Found : Ticket #{ticket.TicketId} | {ticket.MovieName} | {ticket.Type} | Seat: {ticket.SeatLocation.Row}-{ticket.SeatLocation.Number} | Price: {ticket.Price} EGP \n");
                }
                else
                {
                    Console.WriteLine("Not Found!");
                }
           }
        
        #endregion
    }
}
