using System;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Ability : INotifyPropertyChanged {
        private int unlockLvl;
        private string name;
        private string effect;

        public int UnlockLvl {
            get { return unlockLvl; }
            set {
                unlockLvl = value;
                OnPropertyChanged("UnlockLvl");
            }
        }
        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public string Effect {
            get { return effect; }
            set {
                effect = value;
                OnPropertyChanged("Effect");
            }
        }


        override public string ToString() {
            return "(" + unlockLvl + ") " + name + ": " + effect;
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
