using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class NewFolkWindowViewModel {

        private RootViewModel _root;
        public string Name { get; set; }
        public int Speed { get; set; }
        public string AbilityName { get; set; }
        public string AbilityEffect { get; set; }

        private FolkCollectionViewModel FolkList { get => _root.Folks; }

        public ICommand AddFolkCommand { get; }


        public NewFolkWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;

            AddFolkCommand = new RelayCommand(AddFolkMethod);
        }


        private void AddFolkMethod() {
            if (ValidRole()) {
            AbilityViewModel newAbility = new AbilityViewModel {
                UnlockLvl = 1,
                Name = AbilityName,
                Effect = AbilityEffect
            };
            FolkViewModel newFolk = new FolkViewModel {
                Name = Name,
                Speed = Speed,
                Ability = newAbility.Model
            };
            FolkList.Add(newFolk);
            ServiceBus.Instance.Send(new CloseNewFolkWindowMessage());
            }
        }

        private bool ValidRole() {
            if (Name != null &&
                Name != "" &&
                Speed > 0 &&
                Speed > 0 &&
                AbilityName != null &&
                AbilityName != "" &&
                AbilityEffect != null &&
                AbilityEffect != "") {
                return true;
            }
            return false;
        }
    }
}
