using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class HealthViewModel : ViewModelBase<Health> {

        public HealthViewModel() { }
        public HealthViewModel(Health m) : base(m) {
            Max = m.Max;
            MaxStarting = m.MaxStarting;
            MaxPerLevel = m.MaxPerLevel;
            Current = m.Current;
        }


        public int Max {
            get { return Model.Max; }
            set { Model.Max = value; }
        }
        public int MaxStarting {
            get { return Model.MaxStarting; }
            set { Model.MaxStarting = value; }
        }
        public int MaxPerLevel {
            get { return Model.MaxPerLevel; }
            set { Model.MaxPerLevel = value; }
        }
        public int Current {
            get { return Model.Current; }
            set { Model.Current = value; }
        }
        public string HealthString {
            get { return Current + "/" + Max; }
        }

        public override void NewModelAssigned() {
        }
    }
}
