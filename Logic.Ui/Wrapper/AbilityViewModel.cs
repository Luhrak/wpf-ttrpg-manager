using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class AbilityViewModel : ViewModelBase<Ability> {

        public int UnlockLvl {
            get { return Model.UnlockLvl; }
            set { Model.UnlockLvl = value; }
        }
        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public string Effect {
            get { return Model.Effect; }
            set { Model.Effect = value; }
        }

        public override void NewModelAssigned() {
        }
    }
}
