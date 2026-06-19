using System;
using System.ComponentModel;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Role : INotifyPropertyChanged {
        private string name;
        private Health health;
        private int level;
        private AbilityCollection abilities;

        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public Health Health {
            get { return health; }
            set {
                health = value;
                OnPropertyChanged("Health");
            }
        }
        public int Level {
            get { return level; }
            set {
                level = value;
                health.UpdateMaxHealth(level);
                OnPropertyChanged("Level");
            }
        }
        public AbilityCollection Abilities {
            get { return abilities; }
            set {
                abilities = value;
                OnPropertyChanged("Abilities");
            }
        }


        override public string ToString() {
            if (abilities == null || abilities.Count == 0)
                return "This " + name + " level " + level + " has " + 
                    health.Current + "/" + health.Max + "and no Abilities.";

            var names = abilities.Select(i => i.Name);
            string list = string.Join(", ", names);
            return "This " + name + " level " + level + " has " + 
                health.Current + "/" + health.Max + "and these Abilities: " + list;
        }

        internal void LevelUp() {
            Level++;
            Health.UpdateMaxHealth(Level);
        }

        public AbilityCollection getUnlockedAbilities() {
            AbilityCollection unlockedAbilities = new AbilityCollection();
            foreach (Ability ability in Abilities) {
                if (ability.UnlockLvl <= Level) {
                    unlockedAbilities.Add(ability);
                }
            }
            return unlockedAbilities;
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
