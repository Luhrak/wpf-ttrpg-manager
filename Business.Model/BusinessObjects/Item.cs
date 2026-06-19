using System;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Item : INotifyPropertyChanged {
        private string name;
        private int count;

        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public int Count {
            get { return count; }
            set {
                count = value;
                OnPropertyChanged("Count");
            }
        }


        override public string ToString() {
            return count + "x " + name;
        }

        internal bool Equals(Item other) {
            return this.Name == other.Name;
        }

        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
