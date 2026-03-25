using System.Collections.Generic;
using System.Security.Principal;
using System.Threading.Channels;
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



        }
    }
}
