using System;
using System.Collections.Generic;

namespace Assignment05
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            /*
            An interface in C# is a contract. 
            It defines methods that a class must implement.

            We use interfaces instead of concrete classes because:

            1. Flexibility – Different classes can implement the same interface.
            2. Loose Coupling – Code depends on the interface, not the exact class.
            3. Polymorphism – We can treat different objects the same way using the interface.

            Example:
            If many classes implement IPrintable, we can call Print() on all of them.
            */
            #endregion



            #region Q2
            /*
            a) Problem:
            Both interfaces have the same method name (Greet).
            The Translator class currently implements one method for both.

            b) Fix:
            Use Explicit Interface Implementation.
            This lets us create different implementations for each interface.

            c) After the fix:
            We cannot call translator.Greet() directly.
            We must cast the object to the interface first.
            */

            IEnglishSpeaker eng = new Translator();
            eng.Greet(); // Hello

            IArabicSpeaker ar = new Translator();
            ar.Greet(); // Ahlan
            #endregion



            #region Q3
            /*
            Shallow Copy:
            Copies the object but keeps references to the same inner objects.

            Deep Copy:
            Copies the object AND creates new copies of all referenced objects.

            When to use:
            - Shallow copy: when objects inside are safe to share.
            - Deep copy: when we want a completely independent object.

            Risk of shallow copy:
            If the object has reference-type fields, changing the copy will
            also change the original.
            */
            #endregion



            #region Q4
            /*
            Output:

            Dev - Testing
            QA - Testing

            Explanation:
            Title is a value copy, so changing e2.Title does not affect e1.

            But Dept is a reference type.
            Both e1 and e2 point to the SAME Department object.

            So when we change e2.Dept.Name, it also changes e1.Dept.Name.
            */

            Department d = new Department { Name = "IT" };
            Employee e1 = new Employee { Title = "Dev", Dept = d };
            Employee e2 = e1.ShallowCopy();

            e2.Title = "QA";
            e2.Dept.Name = "Testing";

            Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
            Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");
            #endregion



            #region Q5
            Cinema cinema = new Cinema();
            cinema.Open();

            StandardTicket t1 = new StandardTicket(1, "Inception", "A5", 80);
            VIPTicket t2 = new VIPTicket(2, "Avengers", true, 50, 200);
            IMAXTicket t3 = new IMAXTicket(3, "Dune", true, 130);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            Console.WriteLine("\n--- All Tickets ---");
            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Clone Test ---");
            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.Id = 4;
            clone.MovieName = "Interstellar";

            Console.WriteLine("Original : ");
            t2.Print();

            Console.WriteLine("Clone : ");
            clone.Print();

            Console.WriteLine("\n--- After Cancellation ---");
            t1.Cancel();
            t1.Print();

            Console.WriteLine("\n--- BookingHelper.PrintAll ---");
            IPrintable[] arr = { t1, t2, t3 };
            BookingHelper.PrintAll(arr);

            cinema.Close();
            #endregion
        }
    }



    #region Interfaces
    interface IPrintable
    {
        void Print();
    }

    interface IBookable
    {
        bool Book();
        bool Cancel();
    }
    #endregion



    #region Q2 Classes
    interface IEnglishSpeaker
    {
        void Greet();
    }

    interface IArabicSpeaker
    {
        void Greet();
    }

    class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IEnglishSpeaker.Greet()
        {
            Console.WriteLine("Hello");
        }

        void IArabicSpeaker.Greet()
        {
            Console.WriteLine("Ahlan");
        }
    }
    #endregion



    #region Q4 Classes
    class Department
    {
        public string Name;
    }

    class Employee
    {
        public string Title;
        public Department Dept;

        public Employee ShallowCopy()
        {
            return (Employee)this.MemberwiseClone();
        }
    }
    #endregion



    #region Ticket System
    abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        public int Id;
        public string MovieName;
        public double Price;
        public bool IsBooked;

        public double AfterTax => Price * 1.14;

        public Ticket(int id, string movie, double price)
        {
            Id = id;
            MovieName = movie;
            Price = price;
        }

        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public abstract void Print();

        public abstract object Clone();
    }



    class StandardTicket : Ticket
    {
        public string Seat;

        public StandardTicket(int id, string movie, string seat, double price)
            : base(id, movie, price)
        {
            Seat = seat;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(Id, MovieName, Seat, Price);
        }
    }



    class VIPTicket : Ticket
    {
        public bool Lounge;
        public double Fee;

        public VIPTicket(int id, string movie, bool lounge, double fee, double price)
            : base(id, movie, price)
        {
            Lounge = lounge;
            Fee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {(Lounge ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(Id, MovieName, Lounge, Fee, Price);
        }
    }



    class IMAXTicket : Ticket
    {
        public bool Is3D;

        public IMAXTicket(int id, string movie, bool is3d, double price)
            : base(id, movie, price)
        {
            Is3D = is3d;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {AfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket(Id, MovieName, Is3D, Price);
        }
    }
    #endregion



    #region Cinema
    class Cinema
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void Close()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }

        public void PrintAllTickets()
        {
            foreach (var t in tickets)
            {
                t.Print();
            }
        }
    }
    #endregion



    #region Helper
    static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach (var i in items)
            {
                i.Print();
            }
        }
    }
    #endregion
}
