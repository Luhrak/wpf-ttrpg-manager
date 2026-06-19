using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using De.HsFlensburg.ClientApp002.Services.SerializationService;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class MainWindowViewModel {

        private RootViewModel _root;
        public RootViewModel Root { get => _root; set => _root = value; }
        public CharacterViewModel SelectedCharacter {
            get => _root.SelectedCharacter;
            set => _root.SelectedCharacter = value;
        }
        public GroupViewModel SelectedGroup {
            get => _root.SelectedGroup;
            set => _root.SelectedGroup = value;
        }

        private ModelFileHandler modelFileHandler;
        private string pathForSerialization;

        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }

        public ICommand OpenNewCharacterWindowCommand { get; }
        public ICommand OpenCharacterWindowCommand { get; }
        public ICommand OpenEditCharacterWindowCommand { get; }
        public ICommand DeleteCharacterCommand { get; }

        public ICommand OpenNewGroupWindowCommand { get; }
        public ICommand OpenGroupWindowCommand { get; }
        public ICommand OpenEditGroupWindowCommand { get; }
        public ICommand DeleteGroupCommand { get; }


        public MainWindowViewModel(RootViewModel rootViewModel) {
            Root = rootViewModel;

            SaveCommand = new RelayCommand(SaveModel);
            LoadCommand = new RelayCommand(LoadModel);
            OpenNewCharacterWindowCommand = new RelayCommand(OpenNewCharacterWindowMethod);
            OpenCharacterWindowCommand = new RelayCommand(OpenCharacterWindowMethod);
            OpenEditCharacterWindowCommand = new RelayCommand(OpenEditCharacterWindowMethod);
            DeleteCharacterCommand = new RelayCommand(DeleteCharacterMethod);

            OpenNewGroupWindowCommand = new RelayCommand(OpenNewGroupWindowMethod);
            OpenGroupWindowCommand = new RelayCommand(OpenGroupWindowMethod);
            OpenEditGroupWindowCommand = new RelayCommand(OpenEditGroupWindowMethod);
            DeleteGroupCommand = new RelayCommand(DeleteGroupMethod);

            modelFileHandler = new ModelFileHandler();
            pathForSerialization = "AwpAppData\\MyCharacterManagerData.cc";
        }


        private void SaveModel() {
            modelFileHandler.WriteModelToFile(pathForSerialization, Root.Model);
        }
        private void LoadModel() {
            Root.Model = modelFileHandler.ReadModelFromFile(pathForSerialization);
        }


        private void OpenNewCharacterWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewCharacterWindowMessage());
        }
        private void OpenCharacterWindowMethod() {
            if (SelectedCharacter != null) { 
                ServiceBus.Instance.Send(new OpenCharacterWindowMessage());
            }
        }
        private void OpenEditCharacterWindowMethod() {
            if (SelectedCharacter != null) { 
                ServiceBus.Instance.Send(new OpenEditCharacterWindowMessage());
            }
        }
        private void DeleteCharacterMethod() {
            if (SelectedCharacter != null) {
                Root.Model.Characters.Remove(SelectedCharacter.Model);
            }
        }


        private void OpenNewGroupWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewGroupWindowMessage());
        }
        private void OpenGroupWindowMethod() {
            if (SelectedGroup != null) {
                ServiceBus.Instance.Send(new OpenGroupWindowMessage());
            }
        }
        private void OpenEditGroupWindowMethod() {
            if (SelectedGroup != null) {
                ServiceBus.Instance.Send(new OpenEditGroupWindowMessage());
            }
        }
        private void DeleteGroupMethod() {
            if (SelectedGroup != null) {
                Root.Model.Groups.Remove(SelectedGroup.Model);
            }
        }
    }
}
