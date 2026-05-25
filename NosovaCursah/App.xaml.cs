using NosovaCursah.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace NosovaCursah
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static LuxuryBagsDBEntities context = new LuxuryBagsDBEntities();
        public static Users CurrentUser { get; set; }
       
    }
}
    

