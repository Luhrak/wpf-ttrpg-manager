using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {

    public partial class EditGroupWindow : Window {
        public EditGroupWindow() {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key.Equals(Key.Escape)) {
                this.Close();
                e.Handled = true;
            }
        }

        private void MyGroupGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var viewModel = (EditGroupWindowViewModel)this.DataContext;

            // Clear existing selections
            viewModel.SelectedCharacters.Clear();

            // Add newly selected items
            foreach (var item in myGroupGrid.SelectedItems) {
                if (item is CharacterViewModel character) {
                    viewModel.SelectedCharacters.Add(character);
                }
            }
        }
    }
}
