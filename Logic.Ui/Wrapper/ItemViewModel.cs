using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class ItemViewModel : ViewModelBase<Item> {

        public ItemViewModel() { }
        public ItemViewModel(Item m) : base(m) {
            Name = m.Name;
            Count = m.Count;
        }


        public string Name {
            get { return Model.Name; }
            set { Model.Name = value; }
        }
        public int Count {
            get { return Model.Count; }
            set { Model.Count = value; }
        }

        public override void NewModelAssigned() {
        }
    }
}
