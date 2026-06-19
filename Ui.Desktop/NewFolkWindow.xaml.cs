using System.Windows;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {

    public partial class NewFolkWindow : Window {
        public NewFolkWindow() {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key.Equals(Key.Escape)) {
                this.Close();
                e.Handled = true;
            }
        }
    }
}
