using De.HsFlensburg.ClientApp002.Logic.Ui.MessageBusMessages;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.MessageBus;
using De.HsFlensburg.ClientApp002.Services.PdfExport;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class GroupWindowViewModel {

        private RootViewModel _root;
        public GroupViewModel SelectedGroup {
            get => _root.SelectedGroup;
        }
        public CharacterViewModel SelectedCharacter {
            get => _root.SelectedCharacter;
            set => _root.SelectedCharacter = value;
        }

        public ICommand GroupLevelUpCommand { get; }
        public ICommand OpenCharacterWindowCommand { get; }
        public ICommand ExportPDFCommand { get; }

        public GroupWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;

            GroupLevelUpCommand = new RelayCommand(GroupLevelUpMethod);
            OpenCharacterWindowCommand = new RelayCommand(OpenCharacterWindowMethod);
            ExportPDFCommand = new RelayCommand(ExportPDFMethod);
        }

        private void GroupLevelUpMethod() {
            SelectedGroup.Model.LevelUpMembers();
        }

        private void OpenCharacterWindowMethod() {
            ServiceBus.Instance.Send(new OpenCharacterWindowMessage());
        }

        private void ExportPDFMethod() {
            var pdfService = new PdfExportService();
            string pathForExport = "AwpAppData\\Groupsheet of " + 
                SelectedGroup.Name + ".pdf";
            pdfService.ExportGroupToPdf(SelectedGroup.Model, pathForExport);
        }
    }
}
