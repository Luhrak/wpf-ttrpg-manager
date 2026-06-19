using System;
using System.ComponentModel;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Character : INotifyPropertyChanged {
        private string name;
        private Folk folk;
        private Skills skills;
        private Role role;
        private ItemCollection items;
        private bool alive = true; 
        private string rollResult;

        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public Folk Folk {
            get { return folk; }
            set {
                folk = value;
                OnPropertyChanged("Folk");
            }
        }
        public Skills Skills {
            get { return skills; }
            set {
                skills = value;
                OnPropertyChanged("Skills");
            }
        }
        public Role Role {
            get { return role; }
            set {
                role = value;
                OnPropertyChanged("Role");
            }
        }
        public ItemCollection Items {
            get { return items; }
            set {
                items = value;
                OnPropertyChanged("Items");
            }
        }
        public bool Alive {
            get { return alive; }
            set {
                alive = value;
                OnPropertyChanged("Alive");
            }
        }
        public string RollResult {
            get { return rollResult; }
            set {
                rollResult = value;
                OnPropertyChanged("RollResult");
            }
        }


        public override string ToString() {
            if (items == null || items.Count == 0)
                return name + " the " + folk.Name + " " + role.Name + " level " 
                    + role.Level + " has " + role.Health.Current + "/" + 
                    role.Health.Max + " health and these attributes: " +
                    skills.ToString() + ". And currently no items.";

            var names = items.Select(i => i.ToString());
            string itemList = string.Join(", ", names);
            return name + " the " + folk.Name + " " + role.Name + " level " 
                + role.Level + " has " + role.Health.Current + "/" + 
                role.Health.Max + " health and these attributes: " +
                skills.ToString() + ". And in their backpack are: " + itemList;
        }

        public string ToStringShort() {
            return name + " the " + folk.Name + " " + role.Name + " level " + 
                role.Level + " has " + role.Health.Current + "/" + 
                role.Health.Max + " health.";
        }

        public AbilityCollection GetUnlockedAbilities() {
            var classAbilities = Role.getUnlockedAbilities();
            classAbilities.Insert(0, Folk.Ability);
            return classAbilities;
        }

        public void AliveUpdate() {
            if (Role.Health.Current == 0) {
                Alive = false;
            } else {
                Alive = true;
            }
        }


        // Pass through methods 

        public void LevelUp() {
            Role.LevelUp();
        }

        public void ChangeHealthByAmount(int amount) {
            // Important to pass through so we can update alive 
            Role.Health.ChangeHealthByAmount(amount);
            AliveUpdate();
        }

        public void ChangeHealthTo(int amount) {
            // Important to pass through so we can update alive 
            Role.Health.Current = amount;
            AliveUpdate();
        }

        public void SkillCheck(SkillType skill) {
            RollResult = Skills.SkillCheck(skill);
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
