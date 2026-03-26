using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP02.Classes
{
// 4. Create a static utility class called `BookingHelper` with the following static methods:
//a. ` double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)`
//That returns total price with a 10% discount if the group has 5 or more tickets, otherwise returns the full total.
//b. ` string GenerateBookingReference()`
//That returns a unique string each time it is called(e.g., "BK-1", "BK-2", "BK-3", ...).
//Use a private static counter internally.
    public static class BookingHelper
    {
        private static int bookingCounter = 0;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
            {
                total -= total * (0.1);
            }
            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }
}
