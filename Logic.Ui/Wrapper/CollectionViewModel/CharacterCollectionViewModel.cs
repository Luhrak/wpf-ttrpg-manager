using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class CharacterCollectionViewModel : 
        ViewModelSyncCollection<
            CharacterViewModel, 
            Character, 
            CharacterCollection> 
    {

        public CharacterCollectionViewModel() { }
        public CharacterCollectionViewModel(CharacterCollection m) {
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
