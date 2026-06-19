using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class AbilityCollectionViewModel : 
        ViewModelSyncCollection<
            AbilityViewModel,
            Ability,
            AbilityCollection> 
    {

        public AbilityCollectionViewModel() { }
        public AbilityCollectionViewModel(AbilityCollection m) {
            Model = m;
        }

        public override void NewModelAssigned() {
            foreach (var vm in this) {
                INotifyPropertyChanged modelPropChanged = vm.Model;
                if (modelPropChanged != null) {
                    modelPropChanged.PropertyChanged += vm.OnPropertyChangedInModel;
                }
            }
        }
    }
}
