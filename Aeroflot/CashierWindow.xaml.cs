using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace Aeroflot
{
    public partial class CashierWindow : Window
    {
        public CashierWindow()
        {
            InitializeComponent();
            TicketGrid.ItemsSource = Data.Tickets;
            FlightBox.ItemsSource = Data.Flights.Where(f => f.Status == "запланирован").ToList();
            FlightBox.SelectedIndex = 0;
            Update();
        }

        private void Selection_Changed(object sender, SelectionChangedEventArgs e) => Update();

        private decimal GetCost(Flight flight)
        {
            decimal factor = ClassBox.SelectedIndex == 1 ? 2.5m : ClassBox.SelectedIndex == 2 ? 4m : 1m;
            return flight.Price * factor;
        }

        private void Update()
        {
            if (SeatBox == null || CostText == null || SeatPanel == null) return;
            if (!(FlightBox.SelectedItem is Flight flight))
            {
                SeatBox.ItemsSource = null;
                SeatPanel.Children.Clear();
                CostText.Text = "Нет доступных рейсов";
                return;
            }
            // ряды: первый класс 1-2, бизнес 3-5, эконом 6-20
            int from = ClassBox.SelectedIndex == 2 ? 1 : ClassBox.SelectedIndex == 1 ? 3 : 6;
            int to = ClassBox.SelectedIndex == 2 ? 2 : ClassBox.SelectedIndex == 1 ? 5 : 20;
            var seats = new List<string>();
            for (int row = from; row <= to; row++)
                foreach (char letter in "ABCDEF")
                {
                    string seat = $"{row}{letter}";
                    if (!Data.Tickets.Any(t => t.Flight == flight && t.Seat == seat)) seats.Add(seat);
                }
            SeatBox.ItemsSource = seats;
            SeatBox.SelectedIndex = 0;
            CostText.Text = $"Стоимость: {GetCost(flight):N0} руб.";
            DrawSeats();
        }

        private void Seat_Changed(object sender, SelectionChangedEventArgs e) => DrawSeats();

        // рисует схему салона для выбранного класса
        private void DrawSeats()
        {
            if (SeatPanel == null || !(FlightBox.SelectedItem is Flight flight)) return;
            SeatPanel.Children.Clear();

            int from = ClassBox.SelectedIndex == 2 ? 1 : ClassBox.SelectedIndex == 1 ? 3 : 6;
            int to = ClassBox.SelectedIndex == 2 ? 2 : ClassBox.SelectedIndex == 1 ? 5 : 20;

            for (int row = from; row <= to; row++)
            {
                var line = new StackPanel { Orientation = Orientation.Horizontal };
                foreach (char letter in "ABCDEF")
                {
                    string seat = $"{row}{letter}";
                    bool busy = Data.Tickets.Any(t => t.Flight == flight && t.Seat == seat);
                    var button = new Button
                    {
                        Content = seat, Width = 44, Height = 32, Margin = new Thickness(2),
                        Padding = new Thickness(0), FontSize = 12, IsEnabled = !busy
                    };
                    if (busy)
                        button.Background = Brushes.Gray;
                    else if (seat != SeatBox.SelectedItem as string)
                        button.Background = (Brush)FindResource("Primary");
                    button.Click += (s, e) => SeatBox.SelectedItem = seat;
                    line.Children.Add(button);

                    // проход между креслами C и D
                    if (letter == 'C') line.Children.Add(new Border { Width = 24 });
                }
                SeatPanel.Children.Add(line);
            }
        }

        private void Sell_Click(object sender, RoutedEventArgs e)
        {
            var boxes = new[] { NameBox, PassportBox, PhoneBox, EmailBox };
            if (!(FlightBox.SelectedItem is Flight flight) || !(SeatBox.SelectedItem is string seat)
                || boxes.Any(b => string.IsNullOrWhiteSpace(b.Text)))
            {
                MessageBox.Show("Заполните все поля, выберите рейс и место");
                return;
            }
            if (!EmailBox.Text.Contains('@'))
            {
                MessageBox.Show("Проверьте email");
                return;
            }
            Data.Tickets.Add(new Ticket
            {
                Flight = flight, FullName = NameBox.Text.Trim(), Passport = PassportBox.Text.Trim(),
                Phone = PhoneBox.Text.Trim(), Email = EmailBox.Text.Trim(), Class = ClassBox.Text,
                Seat = seat, Cost = GetCost(flight)
            });
            foreach (var box in boxes) box.Clear();
            Update();
            MessageBox.Show("Билет продан");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
