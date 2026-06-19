using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class GroupCollection : ObservableCollection<Group> {

        public GroupCollection GetCharactersGroups(Character character) {
            GroupCollection joinedGroups = new GroupCollection();

            foreach (var group in this.Where(g => g.Members.Contains(character))) {
                joinedGroups.Add(group);
            }
            return joinedGroups;
        }
    }
}