using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using PDFjet.NET;
using System.IO;
using static De.HsFlensburg.ClientApp002.Services.PdfExport.SolutionDirectoryParent;

namespace De.HsFlensburg.ClientApp002.Services.PdfExport {
    public class PdfExportService {

        public void ExportCharacterToPdf(Character character, string pathInDir) {
            string path = System.IO.Path.Combine(TryGetSolutionDirectoryParentString(), pathInDir);
            using (FileStream stream = new FileStream(path, FileMode.Create)) {
                var pdf = new PDF(stream);
                PdfFormater.FormatCharacterToParagraph(pdf, character); 
                pdf.Complete();
            }
        }

        public void ExportGroupToPdf(Group group, string pathInDir) {
            string path = System.IO.Path.Combine(TryGetSolutionDirectoryParentString(), pathInDir);
            using (FileStream stream = new FileStream(path, FileMode.Create)) {
                var pdf = new PDF(stream);
                PdfFormater.FormatGroupToParagraph(pdf, group); 
                pdf.Complete();
            }
        }
    }
}
