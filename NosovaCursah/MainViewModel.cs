using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Bag> Bags { get; set; }
        public ObservableCollection<Bag> Cart { get; set; }
        public ObservableCollection<Bag> Favorites { get; set; }

        public MainViewModel()
        {
            Bags = new ObservableCollection<Bag>();
            Cart = new ObservableCollection<Bag>();
            Favorites = new ObservableCollection<Bag>();
            InitializeBags();
        }

        private void InitializeBags()
        {
            var bagsList = new List<Bag>
            {
                new Bag { Id = 1, Brand = "Gucci", Model = "GG Marmont", Price = 1890, ImagePath = "/Images/gucci_marmont.jpg",
                          Description = "Сумка на плечо из стеганой кожи с цепочкой", Rating = 4.8, Reviews = 124 },
                new Bag { Id = 2, Brand = "Louis Vuitton", Model = "Neverfull MM", Price = 1560, ImagePath = "/Images/lv_neverfull.jpg",
                          Description = "Классическая сумка-тоут с боковыми завязками", Rating = 4.9, Reviews = 342 },
                new Bag { Id = 3, Brand = "Chanel", Model = "Classic Flap", Price = 6800, ImagePath = "/Images/chanel_flap.jpg",
                          Description = "Легендарная сумка Chanel из стеганой кожи", Rating = 5.0, Reviews = 89 },
                new Bag { Id = 4, Brand = "Hermès", Model = "Birkin 30", Price = 10500, ImagePath = "/Images/hermes_birkin.jpg",
                          Description = "Икона стиля. Ручная работа из кожи Togo", Rating = 5.0, Reviews = 56 },
                new Bag { Id = 5, Brand = "Prada", Model = "Re-Edition 2005", Price = 1250, ImagePath = "/Images/prada_re.jpg",
                          Description = "Мини-сумка из нейлона с деталями из кожи Saffiano", Rating = 4.7, Reviews = 203 },
                new Bag { Id = 6, Brand = "Dior", Model = "Lady Dior", Price = 4500, ImagePath = "/Images/dior_lady.jpg",
                          Description = "Сумка с каннажной стежкой и подвесками 'D.I.O.R.'", Rating = 4.9, Reviews = 167 },
                new Bag { Id = 7, Brand = "Saint Laurent", Model = "Loulou", Price = 2150, ImagePath = "/Images/ysl_loulou.jpg",
                          Description = "Сумка на плечо из стеганой кожи с шевроном", Rating = 4.8, Reviews = 145 },
                new Bag { Id = 8, Brand = "Bottega Veneta", Model = "Cassette", Price = 2600, ImagePath = "/Images/bottega_cassette.jpg",
                          Description = "Сумка-кассета из кожи с фирменным плетением", Rating = 4.8, Reviews = 98 }
            };

            foreach (var bag in bagsList)
                Bags.Add(bag);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}