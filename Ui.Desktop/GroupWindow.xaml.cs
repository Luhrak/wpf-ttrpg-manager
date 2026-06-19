using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {

    public partial class GroupWindow : Window {
        public GroupWindow() {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key.Equals(Key.Escape)) {
                this.Close();
                e.Handled = true;
            }
        }

        private void MyCharacterGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var viewModel = (GroupWindowViewModel)this.DataContext;

            if (MyCharacterGrid.SelectedItem is CharacterViewModel selectedCharacter) {
                viewModel.SelectedCharacter = selectedCharacter;
            } else {
                viewModel.SelectedCharacter = null;
            }
        }
    }
}
