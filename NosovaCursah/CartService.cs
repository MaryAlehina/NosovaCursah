using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public static class CartService
    {
        private static ObservableCollection<Bag> _cart = new ObservableCollection<Bag>();

        public static ObservableCollection<Bag> GetCart()
        {
            return _cart;
        }

        public static void AddToCart(Bag bag)
        {
            if (!_cart.Any(c => c.Id == bag.Id))
            {
                _cart.Add(bag);
            }
        }

        public static void RemoveFromCart(Bag bag)
        {
            var item = _cart.FirstOrDefault(c => c.Id == bag.Id);
            if (item != null)
            {
                _cart.Remove(item);
            }
        }

        public static void ClearCart()
        {
            _cart.Clear();
        }

        public static decimal GetTotal()
        {
            return _cart.Sum(c => c.Price);
        }

        public static int GetCount()
        {
            return _cart.Count;
        }
    }
}