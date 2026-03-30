using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public class Bag
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public bool IsInFavorites { get; set; }
    }
}