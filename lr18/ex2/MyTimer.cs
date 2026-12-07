using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace ex2
{
    public class MyTimer : INotifyPropertyChanged
    {
        private TimeSpan _ts;
        public event PropertyChangedEventHandler PropertyChanged;

        public TimeSpan TimeSpan
        {
            get
            {
                return _ts;
            }
            set
            {
                _ts = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TimeSpan"));
            }
        }

        private DateTime start;
        private TimeSpan accumulatedTime = TimeSpan.Zero;
        private bool isRunning = false;
        private DispatcherTimer timer;

        public MyTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1);
            timer.Tick += (s, e) =>
            {
                TimeSpan = accumulatedTime + (DateTime.Now - start);
            };
        }

        public void Start()
        {
            if (!isRunning)
            {
                start = DateTime.Now; 
                timer.Start();
                isRunning = true;
            }
            
        }

        public void Pause()
        {
            if (isRunning)
            {
                timer.Stop();
                isRunning = false;
                accumulatedTime = TimeSpan;
            }
        }

        public void Reset()
        {

            timer.Stop();
            isRunning = false;
            accumulatedTime = TimeSpan.Zero;
            TimeSpan = TimeSpan.Zero;

        }
    }
}
