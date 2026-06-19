using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class EditCharacterWindowViewModel {

        private RootViewModel _root;
        public CharacterViewModel SelectedCharacter {
            get => _root.SelectedCharacter;
        }
        public string Name { get => SelectedCharacter.Name; 
            set => SelectedCharacter.Name = value; }
        public FolkViewModel Folk { get => SelectedCharacter.Folk;
            set => SelectedCharacter.Folk = value; }
        public RoleViewModel Role { get => SelectedCharacter.Role; 
            set => SelectedCharacter.Role = value; }
        public ItemCollectionViewModel Inventory { get => SelectedCharacter.Items; 
            set => SelectedCharacter.Items = value; }

        public ObservableCollection<FolkViewModel> AvailableFolks { get => _root.Folks; }
        public ObservableCollection<RoleViewModel> AvailableRoles { get => _root.Roles; }

        public ICommand OpenNewFolkWindowCommand { get; }
        public ICommand OpenNewRoleWindowCommand { get; }
        public ICommand CloseWindowCommand { get; }


        public EditCharacterWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;

            OpenNewFolkWindowCommand = new RelayCommand(OpenNewFolkWindowMethod);
            OpenNewRoleWindowCommand = new RelayCommand(OpenNewRoleWindowMethod);
            CloseWindowCommand = new RelayCommand(CloseWindowMethod);
        }


        private void OpenNewFolkWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewFolkWindowMessage());
        }

        private void OpenNewRoleWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewRoleWindowMessage());
        }

        private void CloseWindowMethod() {
            ServiceBus.Instance.Send(new CloseEditCharacterWindowMessage());
        }
    }
}
