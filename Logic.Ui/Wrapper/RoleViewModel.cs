using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class RoleViewModel : ViewModelBase<Role> {

        public RoleViewModel() { }
        public RoleViewModel(Role m) : base(m) {
            Name = m.Name;
            Health = new HealthViewModel(m.Health);
            Level = m.Level;
            Abilities = new AbilityCollectionViewModel(m.Abilities);
        }


        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public HealthViewModel Health {
            get { return new HealthViewModel(Model.Health); }
            set { Model.Health = value.Model; }
        }
        public int Level {
            get { return Model.Level; }
            set { Model.Level = value; }
        }
        public AbilityCollectionViewModel Abilities {
            get { return new AbilityCollectionViewModel(Model.Abilities); }
            set { Model.Abilities = value.Model; }
        }
        public string AbilitiesString {
            get { return Model.Abilities.ToString(); }
        }

        public override void NewModelAssigned() {
        }
    }
}
