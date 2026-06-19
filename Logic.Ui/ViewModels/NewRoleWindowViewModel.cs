using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class NewRoleWindowViewModel {

        private RootViewModel _root;
        public string Name { get; set; }
        public int StartingHealth { get; set; }
        public int HealthPerLevel { get; set; }
        public AbilityCollectionViewModel Abilities { get; set; }
        public AbilityViewModel SelectedAbility { get; set; }
        
        private RoleCollectionViewModel RoleList { get => _root.Roles; }

        public ICommand AddRoleCommand { get; }
        public ICommand DeleteAbilityCommand { get; }


        public NewRoleWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;
            Abilities = new AbilityCollectionViewModel();

            AddRoleCommand = new RelayCommand(AddRoleMethod);
            DeleteAbilityCommand = new RelayCommand(DeleteAbilityMethod);
        }


        private void AddRoleMethod() {
            if (ValidRole()) {
            RoleViewModel newRole = new RoleViewModel {
                Name = Name,
                Health = new HealthViewModel() { 
                    MaxStarting = this.StartingHealth,
                    MaxPerLevel = this.HealthPerLevel
                },
                Level = 1,
                Abilities = Abilities 
            };
            RoleList.Add(newRole);
            ServiceBus.Instance.Send(new CloseNewRoleWindowMessage());
            }
        }

        private bool ValidRole() {
            if (Name != null &&
                Name != "" &&
                StartingHealth > 0 &&
                HealthPerLevel > 0 && 
                Abilities.Count >= 1) {
                return true;
            }
            return false;
        }

        private void DeleteAbilityMethod() {
            if (SelectedAbility != null) {
                Abilities.Remove(SelectedAbility);
            }
        }
    }
}
