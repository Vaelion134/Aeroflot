using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Aeroflot
{
    public class Flight
    {
        public string Number { get; set; }
        public string Direction { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public string Plane { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public string Title => $"{Number} {Direction}, {Date:dd.MM.yyyy} {Time}";
    }
    public class Worker
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
    }
    public class Ticket
    {
        public Flight Flight { get; set; }
        public string FullName { get; set; }
        public string Passport { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Class { get; set; }
        public string Seat { get; set; }
        public decimal Cost { get; set; }
    }
    public static class Data
    {
        public static ObservableCollection<Flight> Flights = new ObservableCollection<Flight>
        {
            new Flight { Number="SU100", Direction="Москва - Сочи", Date=DateTime.Today.AddDays(1), Time="09:30", Plane="Airbus A320", Price=6500, Status="запланирован" },
            new Flight { Number="SU200", Direction="Санкт-Петербург - Казань", Date=DateTime.Today.AddDays(2), Time="14:15", Plane="Boeing 737", Price=5200, Status="запланирован" }
        };
        public static List<Worker> Workers = new List<Worker>
        {
            new Worker { FullName="Андреев Илья Романович", Position="Пилот", Phone="+7 900 000-10-01" },
            new Worker { FullName="Белова Ксения Андреевна", Position="Бортпроводник", Phone="+7 900 000-10-02" },
            new Worker { FullName="Гусев Максим Павлович", Position="Диспетчер", Phone="+7 900 000-10-03" }
        };
        public static ObservableCollection<Ticket> Tickets = new ObservableCollection<Ticket>();
    }
}
