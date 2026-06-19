using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class CharacterCollection : ObservableCollection<Character> {

        public override string ToString() {
            if (Count == 0) return string.Empty;
            return string.Join(", ", this.Select(character => character.Name));
        }
    }
}
