using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using System.Windows;
using System.Windows.Controls;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {

    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        private void MyCharacterGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var viewModel = (MainWindowViewModel)this.DataContext;

            if (MyCharacterGrid.SelectedItem is CharacterViewModel selectedCharacter) {
                viewModel.SelectedCharacter = selectedCharacter; 
            } else {
                viewModel.SelectedCharacter = null; 
            }
        }

        private void MyGroupGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var viewModel = (MainWindowViewModel)this.DataContext;

            if (MyGroupGrid.SelectedItem is GroupViewModel selectedGroup) {
                viewModel.SelectedGroup = selectedGroup;
            } else {
                viewModel.SelectedGroup = null;
            }
        }
    }
}
