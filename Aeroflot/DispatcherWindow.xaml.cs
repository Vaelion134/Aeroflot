using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Aeroflot
{
    public partial class DispatcherWindow : Window
    {
        public DispatcherWindow()
        {
            InitializeComponent();
            FlightGrid.ItemsSource = Data.Flights;
            DateBox.SelectedDate = DateTime.Today;
        }

        private void Flight_Selected(object sender, SelectionChangedEventArgs e)
        {
            if (!(FlightGrid.SelectedItem is Flight f)) return;
            NumberBox.Text = f.Number;
            DirectionBox.Text = f.Direction;
            DateBox.SelectedDate = f.Date;
            TimeBox.Text = f.Time;
            PlaneBox.Text = f.Plane;
            PriceBox.Text = f.Price.ToString();
            StatusBox.SelectedIndex = f.Status == "в полёте" ? 1 : f.Status == "завершён" ? 2 : 0;
        }

        // переносит данные из формы в рейс, false если есть ошибка
        private bool Fill(Flight f)
        {
            if (new[] { NumberBox, DirectionBox, PlaneBox }.Any(b => string.IsNullOrWhiteSpace(b.Text))
                || DateBox.SelectedDate == null
                || !TimeSpan.TryParseExact(TimeBox.Text, @"hh\:mm", CultureInfo.InvariantCulture, out _)
                || !decimal.TryParse(PriceBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Проверьте поля: время в формате 09:30, цена больше нуля");
                return false;
            }
            if (Data.Flights.Any(x => x != f && x.Number == NumberBox.Text.Trim()
                && x.Date == DateBox.SelectedDate.Value))
            {
                MessageBox.Show("Рейс с таким номером на эту дату уже есть");
                return false;
            }
            f.Number = NumberBox.Text.Trim();
            f.Direction = DirectionBox.Text.Trim();
            f.Date = DateBox.SelectedDate.Value;
            f.Time = TimeBox.Text;
            f.Plane = PlaneBox.Text.Trim();
            f.Price = price;
            f.Status = StatusBox.Text;
            return true;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var flight = new Flight();
            if (Fill(flight)) Data.Flights.Add(flight);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!(FlightGrid.SelectedItem is Flight flight))
            {
                MessageBox.Show("Выберите рейс");
                return;
            }
            if (Fill(flight)) FlightGrid.Items.Refresh();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!(FlightGrid.SelectedItem is Flight flight))
            {
                MessageBox.Show("Выберите рейс");
                return;
            }
            if (Data.Tickets.Any(t => t.Flight == flight))
            {
                MessageBox.Show("На этот рейс проданы билеты, удалить нельзя");
                return;
            }
            if (MessageBox.Show($"Удалить рейс {flight.Number}?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                Data.Flights.Remove(flight);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
