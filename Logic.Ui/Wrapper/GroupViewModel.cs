using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class GroupViewModel : ViewModelBase<Group> {

        public GroupViewModel() { }
        public GroupViewModel(Group m) : base(m) {
            Name = m.Name;
            Note = m.Note;
            Members = new CharacterCollectionViewModel(m.Members);
        }

        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public string Note {
            get { return Model.Note; }
            set { Model.Note = value; }
        }
        public CharacterCollectionViewModel Members {
            get { return new CharacterCollectionViewModel(Model.Members); }
            set { Model.Members = value.Model; }
        }
        public string MembersString {
            get { return Model.Members.ToString(); }
        }

        public override void NewModelAssigned() {
        }
    }
}
