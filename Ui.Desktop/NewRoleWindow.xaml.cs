using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {

    public partial class NewRoleWindow : Window {
        public NewRoleWindow() {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key.Equals(Key.Escape)) {
                this.Close();
                e.Handled = true;
            }
        }

        private void MyAbilityGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var viewModel = (NewRoleWindowViewModel)this.DataContext;

            if (MyAbilityGrid.SelectedItem is AbilityViewModel selectedAbility) {
                viewModel.SelectedAbility = selectedAbility;
            } else {
                viewModel.SelectedAbility = null;
            }
        }
    }
}
