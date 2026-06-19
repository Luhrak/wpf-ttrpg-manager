using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class RootViewModel : ViewModelBase<Root> {

        public RootViewModel() : base() {
            Characters = new CharacterCollectionViewModel();
            Roles = new RoleCollectionViewModel();
            Folks = new FolkCollectionViewModel();
            Groups = new GroupCollectionViewModel();
        }
 

        public CharacterCollectionViewModel Characters {
            get { return new CharacterCollectionViewModel(Model.Characters); }
            set { Model.Characters = value.Model; }
        }
        public RoleCollectionViewModel Roles {
            get { return new RoleCollectionViewModel(Model.Roles); }
            set { Model.Roles = value.Model; }
        }
        public FolkCollectionViewModel Folks {
            get { return new FolkCollectionViewModel(Model.Folks); }
            set { Model.Folks = value.Model; }
        }
        public GroupCollectionViewModel Groups {
            get { return new GroupCollectionViewModel(Model.Groups); }
            set { Model.Groups = value.Model; }
        }

        // For selecting and opening detailviews of specific characters / groups 
        public CharacterViewModel SelectedCharacter {
            get; set; 
        }
        public GroupViewModel SelectedGroup {
            get; set;
        }


        public override void NewModelAssigned() {
            OnPropertyChanged(nameof(Characters));
            OnPropertyChanged(nameof(Roles));
            OnPropertyChanged(nameof(Folks));
            OnPropertyChanged(nameof(Groups));
        }
    }
}
