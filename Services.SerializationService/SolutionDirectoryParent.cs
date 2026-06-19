using System;
using System.IO;
using System.Linq;

namespace De.HsFlensburg.ClientApp002.Services.SerializationService {
    public static class SolutionDirectoryParent {

        public static String TryGetSolutionDirectoryParentString(string currentPath = null) {
            // https://stackoverflow.com/questions/19001423/
            // getting=path-to-the-parent-folder-of-the-solution-file-using-c-sharp
            var directory = new DirectoryInfo(
                currentPath ?? Directory.GetCurrentDirectory());
            while (directory != null && !directory.GetFiles("*.sln").Any()) {
                directory = directory.Parent;
            }
            String path = directory.FullName;
            return path;
        }
    }
}
