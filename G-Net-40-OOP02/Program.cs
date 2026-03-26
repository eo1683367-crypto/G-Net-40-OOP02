using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Principal;
using System.Threading.Channels;
using System.Xml.Linq;
using G_Net_40_OOP02.Classes;
using G_Net_40_OOP02.Enums;
using G_Net_40_OOP02.Structs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01.Question01 : Theoretical Questions

            //Q1 : Consider the following class:


            // public class BankAccount
            // {
            // public string Owner;
            // public double Balance;

            // public void Withdraw(double amount)
            // {
            //     Balance -= amount;
            // } 
            // }

            // a) Identify at least two problems with this design from an encapsulation perspective.
            // b) Describe how you would fix this class to follow proper encapsulation principles.
            //    You do not need to write the full code.
            // c) Explain why exposing fields directly(as public) is considered a bad practice in OOP.

            //----------------------------------------------------------------------------------------------

            //  Answers:

            //  a) first problem : fields is public is expose missuse from user 
            //                     Public fields expose internal data
            //                     The fields Owner and Balance are declared as public,
            //                     which allows direct access and modification from outside the class.
            //                     This breaks data hiding and makes the object’s state vulnerable to invalid changes.
            //----------------------------------------------------------------------------------------------
            //  second problem : you should use public property to
            //                   1) Hide internal fields
            //                   2)Validate input if you need to protect app
            //                   3)Control read/write
            //                   4)Object integrity
            //                     Lack of validation in methods
            //                     The Withdraw method does not perform any validation.
            //                     It allows withdrawing negative amounts or amounts greater than the current balance,
            //                     which can lead to an inconsistent or invalid state(e.g., negative balance).

            //-----------------------------------------------------------------------------------------------

            // b)  public class BankAccount
            //{
            //    private string owner;
            //    private double balance;

            //    public string Owner { get => owner; set => owner = value; }
            //    public double Balance
            //    { 
            //       get => balance;
            //       private set
            //       {
            //           if (value < 0)
            //               throw new Exception("Invalid Balance!");

            //           balance = value;
            //       }
            //    }

            //    public void Withdraw(double amount)
            //    {
            //       if (amount <= 0 || amount > Balance)
            //    { 
            //        Console.WriteLine("Invalid Amount to WithDraw !!!");
            //        return;
            //    }          

            //        Balance -= amount;
            //    }
            //}
            //-------------------------------------------------------------------------------
            //make all attribute private and make public property with my validation 
            //out side world interact with property only no access on attribute 
            //any invalide input do not crash my application 

            //-------------------------------------------------------------------------------

            // c) Explain why exposing fields directly(as public) is considered a bad practice in OOP.

            // 1) No validation or control
            // 2) No data protection (loss of encapsulation)
            // 3) Tight coupling
            // 4) Reduced maintainability and flexibility

            //simple example: 

            // ❌ Bad (public field)

            //    public class BankAccount
            //    {
            //    public double Balance;
            //    }

            //// Usage
            //var acc = new BankAccount();
            //acc.Balance = -5000; // ❌ Invalid but allowed

            //------------------------------------------------------------------------------------

            // ✅ Good (encapsulation)

            //    public class BankAccount
            //  {
            //    private double balance;

            //    public double Balance
            //    {
            //        get => balance;
            //        private set
            //        {
            //            if (value < 0)
            //                throw new Exception("Invalid balance");

            //            balance = value;
            //        }
            //     }
            //  }

            #endregion


            #region Part01.Question02

            // Q02: What is the difference between a field and a property in C#?
            // Can a property contain logic?
            // Give an example of a read-only property that returns a calculated value.


            // Field                   Property
            // Direct data storage     Controlled access
            // No validation           Can validate
            // Breaks encapsulation    Enforces encapsulation

            //----------------------------------------------------------------------------

            //yes , property can contain logic 

            //---------------------------------------------------------------------------

            //example of a read-only property that returns a calculated value:

            // private int quantity;
            // private decimal unitPrice;
            // public decimal TotalPrice           
            // {
            //     get { return quantity * unitPrice; }  // calculated on the fly
            // }

            // var total = order.TotalPrice;  

            #endregion


            #region Part01.Question03
            // Q3: Look at the following code and answer the questions below:

            //    public class StudentRegister
            //    {
            //    private string[] names = new string[5];
            //    public string this[int index]
            //    {
            //        get { return names[index]; }
            //        set { names[index] = value; }
            //    }


            // a) What is `this[int index]` called? Explain its purpose.
            // b) What happens if someone writes `register[10] = "Ali";` ? How would you make the indexer safer?
            // c) Can a class have more than one indexer? If yes, give an example of when that would be useful.

            //-----------------------------------------------------------------------------------------------------

            // Answer:

            // a) `this[int index]` : this called Indexer
            // It is used to allow an object of a class to be accessed like an array using an index
            // The purpose of an indexer is to:
            // Provide controlled access to internal collections or arrays
            // Enable using object instances with array-like syntax
            // Support encapsulation while accessing elements

            //------------------------------------------------------------------------------------------------------

            // b) `register[10] = "Ali";` : this is error because array have fixed size [5] this is out of range 
            //     It throws IndexOutOfRangeException because the index is out of size arr
            //     we can make the indexer safe by write a logic and apply some validation in set {block} of indexer 
            //     and check  if (index >= 0 && index < names.Length)  this is protect mis input user

            //------------------------------------------------------------------------------------------------------

            // c) yes , Can a class have more than one indexer This is called overloading indexers
            //    Indexer overloading is useful when a class needs different ways to access its data.
            //    Instead of writing multiple methods,
            //    you can use multiple indexers with different parameter types or numbers to make access simpler

            //    example: 


            // public class Book
            // {
            //    public string Title { get; set; }
            //    public string ISBN { get; set; }
            // }

            // public class Library
            // {
            //    private List<Book> books = new List<Book>();

            //    // Add book to library
            //    public void AddBook(Book book)
            //    {
            //        books.Add(book);
            //    }

            //    // Indexer 1: access by position (like an array)
            //    public Book this[int index]
            //    {
            //        get { return books[index]; }
            //    }

            //    // Indexer 2: access by ISBN
            //    public Book this[string isbn]
            //    {
            //        get
            //        {
            //            foreach (var book in books)
            //            {
            //                if (book.ISBN == isbn)
            //                    return book;
            //            }
            //            return null; // not found
            //        }
            //    }
            // }
            //----------------------------------------------------------------------------------
            // usage:

            // Library lib = new Library();

            // Add some books
            // lib.AddBook(new Book { Title = "C# Basics", ISBN = "101" });
            // lib.AddBook(new Book { Title = "Data Structures", ISBN = "102" });

            // Access by index
            // Console.WriteLine(lib[0].Title); // Output: C# Basics

            // Access by ISBN
            // Console.WriteLine(lib["102"].Title); // Output: Data Structures

            //------------------------------------------------------------------------------------
            #endregion


            #region Part01.Question04

            //  Q4: Consider the following code and answer the questions below:

            // public class Order
            // {
            // public static int TotalOrders = 0;
            // public string Item;

            // public Order(string item)
            // {
            //     Item = item;
            //     TotalOrders++;
            // }
            // }


            // a) What does the `static` keyword mean on `TotalOrders`? How is it different from the `Item` field?
            // b) Can a static method inside `Order` access the `Item` field directly? Why or why not?

            //-------------------------------------------------------------------------------------------------------

            //Answer:

            // a) `static` keyword mean on `TotalOrders` : is class member.
            //                                             can only access by class name. 
            //                                             Shared across all usages.
            //                                             can not depend on object member

            //                                             Console.WriteLine(Order.TotalOrders);

            //    `Item` field : is object member can only access after create new object
            //                   This is an instance (object) field.
            //                   Each Order object has its own Item.
            //                   You must create an object to access it:

            //                   Order o = new Order("Book");
            //                   Console.WriteLine(o.Item);

            //------------------------------------------------------------------------------------------------------

            // b) no , Can't a static method inside `Order` access the `Item` field directly

            //    example:  
            //    public class Order
            // {
            //    public static int TotalOrders = 0;
            //    public string Item;

            //    public Order(string item)
            //    {
            //        Item = item;
            //        TotalOrders++;
            //    }

            //    public static void ShowItem()
            //    {
            //        // Console.WriteLine(Item); //  Error: Cannot access instance field 'Item' in static method
            //    }
            // }

            // 1) Item is an instance (object) field, which means it exists only when an object of Order is created.
            // 2) static methods belong to the class itself, not to any specific object.
            // 3) Since the static method has no reference to a particular object,
            //    it cannot directly access instance fields like Item.

            #endregion


            #region Part02
          //     Console.WriteLine(" ======== Ticket Booking ======== \n");

          //   //  a.Ask the user to enter data for 3 tickets(movie name, ticket type, seat row, seat number, price).
          //   //  Create each Ticket and add it to the Cinema.

          //    //create object from Cinema
          //     Cinema cinema = new();
          //  //-----------------------------------------------------------------------------------

          //     //Movie Name 
          //     string MovieName;
          //     //Seat Location
          //     char seatRow;
          //     int seatNumber;
          //     //Price 
          //     decimal price;


          //  for (int i = 1; i < 4; i++)
          //  {
          //      Console.WriteLine($"Enter data Of Ticket {i}:");

          //      //Movie Name
          //      Console.Write($"Movie Name : ");
          //      MovieName = Console.ReadLine();

          //      //-----------------------------------------------------------------------------------

          //      //Movie Type
          //      Console.Write("Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ) : ");
          //      if (!Enum.TryParse(Console.ReadLine(), out TicketType ticketType) || (ticketType < 0 || (int)ticketType > 2))
          //      {
          //          Console.WriteLine("Invalid Ticket Type");
          //          return;
          //      }
          //      //-----------------------------------------------------------------------------------

          //      //Seat Location
          //      Console.Write("Seat Row (A-Z): ");
          //      seatRow = char.Parse(Console.ReadLine());

          //      Console.Write("Seat Number: ");
          //      seatNumber = int.Parse(Console.ReadLine());

          //      //create instance from SeatLocation
          //      SeatLocation seatLocation = new SeatLocation(seatRow, seatNumber);
          //      //-----------------------------------------------------------------------------------

          //      //Price 
          //      Console.Write("Enter Price : ");
          //      price = decimal.Parse(Console.ReadLine());

          //      Console.WriteLine();
          //      //-----------------------------------------------------------------------------------

          //      //Create object from Ticket
          //      Ticket ticket = new Ticket(MovieName, ticketType, seatLocation, price);

          //      //-----------------------------------------------------------------------------------
          //      //Add ticket to cinema
          //      cinema.AddTicket(ticket);
             
                
          //  }
          // // b.Print all 3 tickets(access by index 0, 1, 2)
          // // showing: TicketId, MovieName, Type, Seat, Price, and PriceAfterTax.

          //  cinema.PrintAllTickets();
          //  Console.WriteLine();

          ////  c.Ask the user for a movie name and search for it.Print the result or a "not found" message.

          //  Console.Write("Enter Movie Name To Search : ");
          //  string SearchMovteName = Console.ReadLine();
          //  Console.WriteLine();
          //  cinema.SearchByMovieName(SearchMovteName);

          //  //d.Print the total tickets sold using the method.
          //  Console.WriteLine(" ======== Statistics ========");
          //  Console.WriteLine($"Total Ticket Sold: {Ticket.GetTotalTicketsSold()}\n");


          //  //e.Generate and print 2 booking references.
          //  Console.WriteLine($"Booking Reference 1: {BookingHelper.GenerateBookingReference()}");
          //  Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}\n");

          //  //f.Calculate and print the group discount for a group of 5 tickets at 80 EGP each of them.
          //  Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {BookingHelper.CalcGroupDiscount(5,80)} EGP (10% Off applied)");


            #endregion
        }
    }
}
