using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAORATORY_ACTIVITY14
{
    internal class Program
    {
        class Booking
        {
            public DateTime Start;
            public DateTime End;

            public Booking(DateTime start, DateTime end)
            {
                Start = start;
                End = end;
            }

            public List<DateTime> GetDates()
            {
                List<DateTime> dates = new List<DateTime>();
                DateTime current = Start;
                while (current <= End)
                {
                    dates.Add(current);
                    current = current.AddDays(1);
                }
                return dates;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine(" Date Range Aggregator (Bookings) ");

            Console.Write("Enter month (1-12): ");
            int month = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter year: ");
            int year = Convert.ToInt32(Console.ReadLine());

            int daysInMonth = DateTime.DaysInMonth(year, month);
            int[] dailyCounts = new int[daysInMonth + 1];

            Console.Write("Enter number of bookings: ");
            int n = Convert.ToInt32(Console.ReadLine());

            List<Booking> bookings = new List<Booking>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nBooking #{i + 1}:");
                Console.Write("Start date (yyyy-mm-dd): ");
                DateTime start = DateTime.Parse(Console.ReadLine());
                Console.Write("End date (yyyy-mm-dd): ");
                DateTime end = DateTime.Parse(Console.ReadLine());

                if (start > end)
                {
                    Console.WriteLine(" Invalid range: start date is after end date. Skipping.");
                    continue;
                }

                bookings.Add(new Booking(start, end));

                foreach (DateTime date in bookings[bookings.Count - 1].GetDates())
                {
                    if (date.Month == month && date.Year == year)
                    {
                        dailyCounts[date.Day]++;
                    }
                }
            }

            Console.WriteLine("\n Daily Booking Counts ");
            for (int day = 1; day <= daysInMonth; day++)
            {
                Console.WriteLine($"{year}-{month:D2}-{day:D2}: {dailyCounts[day]} bookings");
            }

            List<Booking> merged = MergeBookings(bookings);

            Console.WriteLine("\n Merged Booking Ranges ");
            foreach (var b in merged)
            {
                Console.WriteLine($"{b.Start:yyyy-MM-dd} to {b.End:yyyy-MM-dd}");
            }
        }

        static List<Booking> MergeBookings(List<Booking> bookings)
        {
            List<Booking> merged = new List<Booking>();
            if (bookings.Count == 0) return merged;

            bookings.Sort((a, b) => a.Start.CompareTo(b.Start));

            Booking current = bookings[0];
            for (int i = 1; i < bookings.Count; i++)
            {
                if (bookings[i].Start <= current.End.AddDays(1))
                {
                    if (bookings[i].End > current.End)
                        current.End = bookings[i].End;
                }
                else
                {
                    merged.Add(current);
                    current = bookings[i];
                }
            }
            merged.Add(current);

            return merged;
        }
    }
}

        