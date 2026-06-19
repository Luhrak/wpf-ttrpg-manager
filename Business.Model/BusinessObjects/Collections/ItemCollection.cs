using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class ItemCollection : ObservableCollection<Item> {

        public override string ToString() {
            if (Count == 0) return string.Empty;
            return string.Join(", ", this.Select(item => item.ToString()));
        }

        // The methods here were added for the Konsoleapp and I noticed 
        // later that datagrids make these uncessary 

        public void AddItem(Item item) {
            // Try to find an existing same item
            var existing = this.FirstOrDefault(i => i.Equals(item)); 
            if (existing != null) {
                // Merge 
                existing.Count += item.Count;
            } else {
                Add(item);
            }
        }

        public void RemoveItem(string name, int count) {
            // Try to find an existing same item
            var existing = this.FirstOrDefault(i => i.Name == name);
            if (existing != null && existing.Count >= count) {
                existing.Count -= count;
                if (existing.Count == 0) {
                    this.Remove(existing);
                }
            }
        }
    }
}
