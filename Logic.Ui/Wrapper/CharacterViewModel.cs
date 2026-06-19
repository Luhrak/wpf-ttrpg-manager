using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class CharacterViewModel : ViewModelBase<Character> {

        public CharacterViewModel() { }
        public CharacterViewModel(Character m) : base(m) {
            Name = m.Name;
            Folk = new FolkViewModel(m.Folk);
            Skills = new SkillsViewModel(m.Skills);
            Role = new RoleViewModel(m.Role);
            Items = new ItemCollectionViewModel(m.Items);
            Alive = m.Alive;
        }


        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public FolkViewModel Folk {
            get { return new FolkViewModel(Model.Folk); }
            set { Model.Folk = value.Model; }
        }
        public SkillsViewModel Skills {
            get { return new SkillsViewModel(Model.Skills); }
            set { Model.Skills = value.Model; }
        }
        public RoleViewModel Role {
            get { return new RoleViewModel(Model.Role); }
            set { Model.Role = value.Model; }
        }
        public ItemCollectionViewModel Items {
            get { return new ItemCollectionViewModel(Model.Items); }
            set { Model.Items = value.Model; }
        }
        public bool Alive {
            get { return Model.Alive; }
            set { Model.Alive = value; }
        }
        public string RollResult {
            get { return Model.RollResult; }
            set { Model.RollResult = value; }
        }
        public AbilityCollectionViewModel Abilites {
            get { return new AbilityCollectionViewModel(Model.GetUnlockedAbilities()); }
        }
        

        public override void NewModelAssigned() {
        }
    }
}
