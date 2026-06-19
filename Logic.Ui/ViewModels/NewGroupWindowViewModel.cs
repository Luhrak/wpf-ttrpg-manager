using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class NewGroupWindowViewModel {

        private RootViewModel _root;
        public string Name { get; set; }
        public string Note { get; set; }
        public CharacterCollectionViewModel Characters { get => _root.Characters; }
        public CharacterCollectionViewModel SelectedCharacters { get; set; }
        
        private GroupCollectionViewModel GroupList { get => _root.Groups; }

        public ICommand AddGroupCommand { get; }


        public NewGroupWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;
            SelectedCharacters = new CharacterCollectionViewModel();
            AddGroupCommand = new RelayCommand(AddGroupMethod);
        }


        private void AddGroupMethod() {
            if (ValidGroup()) {
                GroupViewModel cvm = new GroupViewModel {
                    Name = Name,
                    Note = Note,
                    Members = new CharacterCollectionViewModel()
                };
                foreach (CharacterViewModel member in SelectedCharacters) {
                    cvm.Members.Add(member);
                }
                GroupList.Add(cvm);
                ServiceBus.Instance.Send(new CloseNewGroupWindowMessage());
            }
        }

        private bool ValidGroup() {
            if (Name != null &&
                Name != "" &&
                SelectedCharacters.Count >= 1) {
                return true;
            }
            return false;
        }
    }
}
