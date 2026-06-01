using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Hostel_IS.Models
{
    public class DataBase
    {
        public static readonly string FileExtension = ".HotelDB";

        private List<Booking> _bookings;
        private List<Room> _rooms;
        private List<Guest> _guests;

        public DataBase()
        {
            _bookings = new List<Booking>();
            _rooms = new List<Room>();
            _guests = new List<Guest>();
        }

        public List<Booking> GetBookings() { return _bookings; }
        public List<Room> GetRooms() { return _rooms; }
        public List<Guest> GetGuests() { return _guests; }

        public void Load(string path)
        {
            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<DataContainer>(json, options);
            if (data != null)
            {
                _bookings = data.Bookings ?? new List<Booking>();
                _rooms = data.Rooms ?? new List<Room>();
                _guests = data.Guests ?? new List<Guest>();
            }
        }

        public void Save(string path)
        {
            var data = new DataContainer
            {
                Bookings = _bookings,
                Rooms = _rooms,
                Guests = _guests
            };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        private class DataContainer
        {
            public List<Booking> Bookings { get; set; } = new List<Booking>();
            public List<Room> Rooms { get; set; } = new List<Room>();
            public List<Guest> Guests { get; set; } = new List<Guest>();
        }
    }
}