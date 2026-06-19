using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class FolkViewModel : ViewModelBase<Folk> {

        public FolkViewModel() { }
        public FolkViewModel(Folk m) : base(m) {
            Name = m.Name;
            Speed = m.Speed;
            Ability = m.Ability;
        }


        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public int Speed {
            get { return Model.Speed; }
            set { Model.Speed = value; }
        }
        public Ability Ability {
            get { return Model.Ability; }
            set { Model.Ability = value; }
        }

        public override void NewModelAssigned() {
        }
    }
}
