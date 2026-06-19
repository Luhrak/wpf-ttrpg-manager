using System;
using System.ComponentModel;
using System.Xml.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Root : INotifyPropertyChanged {
        private CharacterCollection characters;
        private RoleCollection roles;
        private FolkCollection folks;
        private GroupCollection groups;

        public CharacterCollection Characters {
            get { return characters; }
            set {
                characters = value;
                OnPropertyChanged("Characters");
            }
        }
        public RoleCollection Roles {
            get { return roles; }
            set {
                roles = value;
                OnPropertyChanged("Roles");
            }
        }
        public FolkCollection Folks {
            get { return folks; }
            set {
                folks = value;
                OnPropertyChanged("Folks");
            }
        }
        public GroupCollection Groups {
            get { return groups; }
            set {
                groups = value;
                OnPropertyChanged("Groups");
            }
        }

        public Root() {
            Characters = new CharacterCollection();
            Roles = new RoleCollection();
            Folks = new FolkCollection();
            Groups = new GroupCollection();
        }

        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}