using System;
using System.ComponentModel;
using System.Data;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Group : INotifyPropertyChanged {
        private string name;
        private string note;
        private CharacterCollection members;

        public string Name {
            get { return name; }
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }
        public string Note {
            get { return note; }
            set {
                note = value;
                OnPropertyChanged("Note");
            }
        }
        public CharacterCollection Members {
            get { return members; }
            set {
                members = value;
                OnPropertyChanged("Members");
            }
        }


        override public string ToString() {
            if (members == null || members.Count == 0)
            return name + " - " + note + " This group currently doesnt have any members";

            var names = members.Select(i => i.Name);
            string nameList = string.Join(", ", names);
            return name + " - " + note + " This group has these members: " + nameList;
        }

        public void LevelUpMembers() {
            foreach (Character member in Members) {
                member.LevelUp();
            }
        }

        public CharacterCollection GetAliveMembers() {
            CharacterCollection survivors = new CharacterCollection();
            foreach (Character member in Members) {
                if (member.Alive) survivors.Add(member);
            }
            return survivors;
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
