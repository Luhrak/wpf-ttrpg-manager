using System;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Folk : INotifyPropertyChanged {
        private string name;
        private int speed;
        private Ability ability;

        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public int Speed {
            get { return speed; }
            set {
                speed = value;
                OnPropertyChanged("Speed");
            }
        }
        public Ability Ability {
            get { return ability; }
            set {
                ability = value;
                OnPropertyChanged("Ability");
            }
        }

        override public string ToString() {
            return name + " has a speed of " + speed + " and has " + 
                ability.Name + "as racial ability.";
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
