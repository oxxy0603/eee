using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TourWebAPI.Entities;

namespace TourWebAPI.Models
{
    public class ResponseHotel
    {
        public ResponseHotel(Hotel hotel)
        {
            Id = hotel.Id;
            Name = hotel.Name;
            CountOfStars = hotel.CountOfStars;
            CountryCode = hotel.CountryCode;
            HotelImage = hotel.HotelImages.ToList().FirstOrDefault()?.ImageSource;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int CountOfStars { get; set; }
        public string CountryCode { get; set; }
        public byte[] HotelImage { get; set; }

    }
}