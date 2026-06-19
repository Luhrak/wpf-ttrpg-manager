using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using static De.HsFlensburg.ClientApp002.Services.SerializationService.SolutionDirectoryParent;

namespace De.HsFlensburg.ClientApp002.Services.SerializationService {
    public class ModelFileHandler {

        public Root ReadModelFromFile(string pathInDir) {
            IFormatter formatter = new BinaryFormatter();
            string path = Path.Combine(TryGetSolutionDirectoryParentString(), pathInDir);
            Stream streamLoad = new FileStream(
                path, 
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);
            Root loadedCollection = (Root)formatter.Deserialize(
                streamLoad);
            streamLoad.Close();

            return loadedCollection;
        }
       
        public void WriteModelToFile(string pathInDir, Root model) {
            IFormatter formatter = new BinaryFormatter();
            string path = Path.Combine(TryGetSolutionDirectoryParentString(), pathInDir);
            Stream stream = new FileStream(
                path,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None);
            formatter.Serialize(stream, model);
            stream.Close(); 
        }
    }
}
