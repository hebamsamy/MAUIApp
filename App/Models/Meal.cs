using System;
using System.Collections.Generic;
using System.Text;

namespace App.Models
{
    public class Meal
    {
        private static int _idCounter = 1;
        public Meal()
        {
            Id = _idCounter++;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = "https://tse3.mm.bing.net/th/id/OIP.iWIEidVomFA1iDjwsqxv6wHaHa?rs=1&pid=ImgDetMain&o=7&rm=3";
    }
}
