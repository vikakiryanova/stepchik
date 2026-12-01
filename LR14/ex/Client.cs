using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace ex
{
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ShortInfo { get; set; }
        public Color PreferredColor { get; set; }
        public ObservableCollection<string> ActiveTariffs { get; set; }

        public Client(int id, string firstName, string lastName, string shortInfo, 
            Color preferredColor, ObservableCollection<string> activeTariffs) { 
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            ShortInfo = shortInfo;
            PreferredColor = preferredColor;
            ActiveTariffs = activeTariffs;
        
        }
    }
}
