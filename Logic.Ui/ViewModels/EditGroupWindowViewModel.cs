using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class EditGroupWindowViewModel {

        private RootViewModel _root;
        public GroupViewModel SelectedGroup {
            get => _root.SelectedGroup;
        }
        public string Name { get => SelectedGroup.Name; 
            set => SelectedGroup.Name = value; }
        public string Note { get => SelectedGroup.Note; 
            set => SelectedGroup.Note = value; }
        public CharacterCollectionViewModel Characters { get => _root.Characters; }
        public CharacterCollectionViewModel SelectedCharacters { get; set; }

        public ICommand ReplaceMemebersCommand { get; }
        public ICommand CloseWindowCommand { get; }


        public EditGroupWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;
            SelectedCharacters = new CharacterCollectionViewModel();

            ReplaceMemebersCommand = new RelayCommand(ReplaceMemebersMethod);
            CloseWindowCommand = new RelayCommand(CloseWindowMethod);
        }


        private void ReplaceMemebersMethod() {
            if (SelectedCharacters.Count > 0) {
                SelectedGroup.Members = SelectedCharacters;
            }
        }

        private void CloseWindowMethod() {
            ServiceBus.Instance.Send(new CloseEditGroupWindowMessage());
        }
    }
}
