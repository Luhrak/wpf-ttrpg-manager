using System;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Health : INotifyPropertyChanged {

        private int max;
        private int maxStarting;
        private int maxPerLevel;
        private int current;

        public int Max {
            get { return max; }
            set {
                max = value;
                if (max < 1) max = 1;
                OnPropertyChanged("Max");
            }
        }
        public int MaxStarting {
            get { return maxStarting; }
            set {
                maxStarting = value;
                OnPropertyChanged("MaxStarting");
            }
        }
        public int MaxPerLevel {
            get { return maxPerLevel; }
            set {
                maxPerLevel = value;
                OnPropertyChanged("MaxPerLevel");
            }
        }
        public int Current {
            get { return current; }
            set {
                current = value;
                if (current < 0) current = 0;
                if (current > max) current = max;
                    OnPropertyChanged("Current");
            }
        }


        public Health () {
            UpdateMaxHealth(1);
        }


        override public string ToString() {
            return current + "/" + max;
        }

        public string ToStringLong() {
            return current + "/" + max + " (Started at " + maxStarting + 
                " and increases by " + maxPerLevel + " per Level)";
        }

        internal void UpdateMaxHealth(int newLevel) {
            int maxBefore = Max;
            Max = MaxStarting + (newLevel-1) * MaxPerLevel;
            int healthIncrease = Max - maxBefore;
            Current += healthIncrease;
        }

        internal void ChangeHealthByAmount(int amount) {
            Current += amount;
            if (Current < 0) Current = 0;
            if (Current > Max) Current = Max;
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
