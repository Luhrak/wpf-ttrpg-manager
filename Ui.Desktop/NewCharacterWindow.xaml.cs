using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace De.HsFlensburg.ClientApp002.Ui.Desktop {
    public partial class NewCharacterWindow : Window {
        public NewCharacterWindow() {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key.Equals(Key.Escape)) {
                this.Close();
                e.Handled = true;
            }
        }


        private ListBoxItem _draggedItem;

        private void AbilityScoreListBox_PreviewMouseLeftButtonDown(
            object sender, MouseButtonEventArgs e
            ) {
            var listBox = sender as ListBox;
            _draggedItem = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);
            if (_draggedItem != null) {
                // Begin drag-and-drop operation
                DragDrop.DoDragDrop(listBox, _draggedItem, DragDropEffects.Move);
            }
        }

        private void AbilityScoreListBox_DragEnter(object sender, DragEventArgs e) {
            if (!e.Data.GetDataPresent(typeof(ListBoxItem)))
                e.Effects = DragDropEffects.None;
        }

        // Enum SkillType is the only direct reference from the UI code behind
        // to the business model. I did not find a way to avoid this, otherwise
        // the references to the model could be remved

        private void AbilityScoreListBox_Drop(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(typeof(ListBoxItem))) {
                var listBox = sender as ListBox;
                var targetItem = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);

                if (targetItem != null && targetItem != _draggedItem) {
                    int targetIndex = listBox.Items.IndexOf(targetItem);
                    int draggedIndex = listBox.Items.IndexOf(_draggedItem);

                    ReorderItemsInList(listBox, targetIndex, draggedIndex);
                    ObservableCollection<SkillType> newOrder = GetNewOrder(listBox);

                    // Update the view model with the new order
                    var viewModel = DataContext as NewCharacterWindowViewModel;
                    viewModel.UpdateSkillOrder(newOrder);
                }
            }
        }

        private static ObservableCollection<SkillType> GetNewOrder(ListBox listBox) {
            var newOrder = new ObservableCollection<SkillType>();
            foreach (var item in listBox.Items) {
                if (item is ListBoxItem lbItem) {
                    SkillType skill = (SkillType)Enum.Parse(
                        typeof(SkillType), 
                        lbItem.Content.ToString());
                    newOrder.Add(skill);
                }
            }
            return newOrder;
        }

        private void ReorderItemsInList(ListBox listBox, int targetIndex, int draggedIndex) {
            listBox.Items.RemoveAt(draggedIndex);
            listBox.Items.Insert(targetIndex, _draggedItem);
            listBox.SelectedItem = _draggedItem;
        }

        private T FindAncestor<T>(DependencyObject current) where T : DependencyObject {
            while (current != null) {
                if (current is T) {
                    return (T)current;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }
}