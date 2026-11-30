using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ex2
{
    internal class Clicker : INotifyPropertyChanged
    {
        private int coins;
        private int coinsPerSec;
        private int coinsPerClick;
        private int pricePerSec;
        private int pricePerClick;

        public int Coins
        {
            get { return coins; }
            set
            {
                coins = value;
                OnPropertyChanged();
            }
        }

        public int CoinsPerSec
        {
            get { return coinsPerSec; }
            set
            {
                coinsPerSec = value;
                OnPropertyChanged();
            }
        }

        public int CoinsPerClick
        {
            get { return coinsPerClick; }
            set
            {
                coinsPerClick = value;
                OnPropertyChanged();
            }
        }

        public int PricePerSec
        {
            get { return pricePerSec; }
            set
            {
                pricePerSec = value;
                OnPropertyChanged();
            }
        }

        public int PricePerClick
        {
            get { return pricePerClick; }
            set
            {
                pricePerClick = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public Clicker()
        {
            Coins = 0;
            CoinsPerSec = 0;
            CoinsPerClick = 1;
            PricePerSec = 20;
            PricePerClick = 10;
        }

        public void BuyUpgradeClick()
        {
            if (Coins >= PricePerClick)
            {
                Coins -= PricePerClick;
                CoinsPerClick *= 2;
                PricePerClick *= 2;
            }
        }

        public void BuyUpgradeAutoClick()
        {
            if (Coins >= PricePerSec)
            {
                Coins -= PricePerSec;
                CoinsPerSec = (CoinsPerSec == 0) ? 1 : CoinsPerSec * 2;
                PricePerSec *= 2;
            }
        }
    }
}