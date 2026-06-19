using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;

namespace De.HsFlensburg.ClientApp002.Logic.Ui {
    public class ViewModelLocator {

        public MainWindowViewModel TheMainWindowViewModel { get; set; }
        public CharacterWindowViewModel TheCharacterWindowViewModel { get; set; }
        public GroupWindowViewModel TheGroupWindowViewModel { get; set; }
        public NewCharacterWindowViewModel TheNewCharacterWindowViewModel { get; set; }
        public NewFolkWindowViewModel TheNewFolkWindowViewModel { get; set; }
        public NewRoleWindowViewModel TheNewRoleWindowViewModel { get; set; }
        public NewGroupWindowViewModel TheNewGroupWindowViewModel { get; set; }
        public EditCharacterWindowViewModel TheEditCharacterWindowViewModel { get; set; }
        public EditGroupWindowViewModel TheEditGroupWindowViewModel { get; set; }

        public ViewModelLocator() {
            RootViewModel theRootViewModel = new RootViewModel();

            TheMainWindowViewModel = new MainWindowViewModel(theRootViewModel);
            TheCharacterWindowViewModel = new CharacterWindowViewModel(theRootViewModel);
            TheGroupWindowViewModel = new GroupWindowViewModel(theRootViewModel);
            TheNewCharacterWindowViewModel = new NewCharacterWindowViewModel(theRootViewModel);
            TheNewFolkWindowViewModel = new NewFolkWindowViewModel(theRootViewModel);
            TheNewRoleWindowViewModel = new NewRoleWindowViewModel(theRootViewModel);
            TheNewGroupWindowViewModel = new NewGroupWindowViewModel(theRootViewModel);
            TheEditCharacterWindowViewModel = new EditCharacterWindowViewModel(theRootViewModel);
            TheEditGroupWindowViewModel = new EditGroupWindowViewModel(theRootViewModel);
        }
    }
}
