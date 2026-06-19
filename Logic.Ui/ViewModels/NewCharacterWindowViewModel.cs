using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class NewCharacterWindowViewModel {

        private RootViewModel _root;
        public string Name { get; set; }
        public FolkViewModel Folk { get; set; }
        public RoleViewModel Role { get; set; }
        public bool RandomSkills { get; set; }
        public ObservableCollection<FolkViewModel> AvailableFolks { get => _root.Folks; }
        public ObservableCollection<RoleViewModel> AvailableRoles { get => _root.Roles; }
        private ObservableCollection<SkillType> _orderedSkills;
        public ObservableCollection<SkillType> OrderedSkills {
            get => _orderedSkills;
            private set => _orderedSkills = value;
        }

        private CharacterCollectionViewModel CharacterList { get => _root.Characters; }

        public ICommand AddCharacterCommand { get; }
        public ICommand OpenNewFolkWindowCommand { get; }
        public ICommand OpenNewRoleWindowCommand { get; }


        public NewCharacterWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;

            InitializeOrderedSkills();

            AddCharacterCommand = new RelayCommand(AddCharacterMethod);
            OpenNewFolkWindowCommand = new RelayCommand(OpenNewFolkWindowMethod);
            OpenNewRoleWindowCommand = new RelayCommand(OpenNewRoleWindowMethod);
        }

        private void InitializeOrderedSkills() {
            OrderedSkills = new ObservableCollection<SkillType> {
            SkillType.Strength,
            SkillType.Dexterity,
            SkillType.Constitution,
            SkillType.Intelligence,
            SkillType.Wisdom,
            SkillType.Charisma
            };
        }

        public void UpdateSkillOrder(ObservableCollection<SkillType> newOrder) {
            OrderedSkills.Clear();
            foreach (var skill in newOrder) {
                OrderedSkills.Add(skill);
            }
        }

        private void AddCharacterMethod() {
            if (ValidCharacter()) {
                CharacterViewModel cvm = new CharacterViewModel {
                    Name = Name,
                    Folk = Folk,
                    Role = Role,
                    Items = new ItemCollectionViewModel(), 
                    Skills = new SkillsViewModel(),
                    Alive = true,
                };
                if (RandomSkills) {
                    cvm.Skills.Model.InitiateSkillsRollRandom(ConvertOrderedSkillsToArray());
                } else {
                    cvm.Skills.Model.InitiateSkillsStandardArray(ConvertOrderedSkillsToArray());
                }
                CharacterList.Add(cvm);
                ServiceBus.Instance.Send(new CloseNewCharacterWindowMessage());
            }
        }

        private SkillType[] ConvertOrderedSkillsToArray() {
            SkillType[] skillsArray = new SkillType[6];
            for (int i = 0; i < 6; i++) {
                skillsArray[i] = OrderedSkills[i];
            }
            return skillsArray;
        }

        private bool ValidCharacter() {
            if (Name != null &&
                Name != "" &&
                Folk != null && 
                Role != null) {
                return true;
            }
            return false;
        }

        private void OpenNewFolkWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewFolkWindowMessage());
        }

        private void OpenNewRoleWindowMethod() {
            ServiceBus.Instance.Send(new OpenNewRoleWindowMessage());
        }
    }
}
