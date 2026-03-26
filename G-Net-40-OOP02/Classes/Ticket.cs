using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using G_Net_40_OOP02.Enums;
using G_Net_40_OOP02.Structs;

namespace G_Net_40_OOP02.Classes
{
    //1. Refactor the Ticket class to use proper encapsulation:
    //a.Create public properties for each field with the following validation rules:
    //• MovieName : cannot be null or empty.If an invalid value is set, keep the previous value.
    //• Type : use the TicketType enum from Assignment 01 (no special validation needed).
    //• Seat : use the SeatLocation struct from Assignment 01 (no special validation needed).
    //• Price : must be greater than 0. If an invalid value is set, keep the previous value.
    //b.Add property `PriceAfterTax` that returns the price with 14% tax included (calculated, not stored).

    // 2. Add a static field and a static method to the Ticket class:
    //a.Add a ’ticketCounter’ field that starts at 0.
    //b.Add a ‘TicketId’ property.Each ticket gets a unique ID automatically
    //when created (increment `ticketCounter` in the constructor and assign it to the ID).
    //c.Add a ‘GetTotalTicketsSold()’  method that returns the current value of `ticketCounter`.

    internal class Ticket
    {
        #region Attributess       
        private string movieName;
        private TicketType type;
        private SeatLocation seatLocation;
        private decimal price;

        private static int ticketCounter = 0;
        #endregion

        #region Properties

        public  int TicketId { get;private set; }
        public string MovieName
        {
            get { return movieName; }
            set
            {
                // Validation: cannot be null or empty
                if (!string.IsNullOrWhiteSpace(value))
                {
                    movieName = value;
                }
                // If invalid, keep the previous value (do nothing)
            }
        }
        public TicketType Type { get => type; set => type = value; }
        public SeatLocation SeatLocation { get => seatLocation; set => seatLocation = value; }

        public decimal Price
        {
            get { return price; }
            set
            {
                // Validation: must be greater than 0
                if (value > 0)
                {
                    price = value;
                }
                // If invalid, keep the previous value (do nothing)
            }
        }
        public decimal PriceAfterTax => Price * 1.14m;

        #endregion


        #region Constructor
          public Ticket(string movieName, TicketType ticketType, SeatLocation seatLocation, decimal price)
          {
              MovieName = movieName;
              Type = ticketType;
              SeatLocation = seatLocation;
              Price = price;
              ticketCounter++;
              TicketId = ticketCounter;
          }
      
        #endregion

        #region Methods
        public static int GetTotalTicketsSold() => ticketCounter;
  
        #endregion
    }
}
