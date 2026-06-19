using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper;
using De.HsFlensburg.ClientApp002.Services.PdfExport;
using System.Windows.Input;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.ViewModels {
    public class CharacterWindowViewModel {

        private RootViewModel _root;
        public CharacterViewModel SelectedCharacter {
            get => _root.SelectedCharacter;
        }

        public int HealhIncrement {  get; set; }

        public int StrengthModifer { 
            get => SelectedCharacter.Skills.StrengthModifer; }
        public int DexterityModifer { 
            get => SelectedCharacter.Skills.Model.GetModifierByType(SkillType.Dexterity); }
        public int ConstitutionModifer { 
            get => SelectedCharacter.Skills.Model.GetModifierByType(SkillType.Constitution); }
        public int IntelligenceModifer { 
            get => SelectedCharacter.Skills.Model.GetModifierByType(SkillType.Intelligence); }
        public int WisdomModifer { 
            get => SelectedCharacter.Skills.Model.GetModifierByType(SkillType.Wisdom); }
        public int CharismaModifer { 
            get => SelectedCharacter.Skills.Model.GetModifierByType(SkillType.Charisma); }

        public ICommand IncrementHealthCommand { get; }
        public ICommand LevelUpCommand { get; }
        public ICommand ExportPDFCommand { get; }

        public ICommand RollStrengthCommand { get; }
        public ICommand RollDexterityCommand { get; }
        public ICommand RollConstitutionCommand { get; }
        public ICommand RollIntelligenceCommand { get; }
        public ICommand RollWisdomCommand { get; }
        public ICommand RollCharismaCommand { get; }


        public CharacterWindowViewModel(RootViewModel rootViewModel) {
            _root = rootViewModel;

            IncrementHealthCommand = new RelayCommand(IncrementHealthMethod);
            LevelUpCommand = new RelayCommand(LevelUpMethod);
            ExportPDFCommand = new RelayCommand(ExportPDFMethod);

            RollStrengthCommand = new RelayCommand(RollStrengthMethod);
            RollDexterityCommand = new RelayCommand(RollDexterityMethod);
            RollConstitutionCommand = new RelayCommand(RollConstitutionMethod);
            RollIntelligenceCommand = new RelayCommand(RollIntelligenceMethod);
            RollWisdomCommand = new RelayCommand(RollWisdomMethod);
            RollCharismaCommand = new RelayCommand(RollCharismaMethod);
        }


        private void RollStrengthMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Strength);
        }
        private void RollDexterityMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Dexterity);
        }
        private void RollConstitutionMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Constitution);
        }
        private void RollIntelligenceMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Intelligence);
        }
        private void RollWisdomMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Wisdom);
        }
        private void RollCharismaMethod() {
            SelectedCharacter.Model.SkillCheck(SkillType.Charisma);
        }


        private void IncrementHealthMethod() {
            SelectedCharacter.Model.ChangeHealthByAmount(HealhIncrement);
        }

        private void LevelUpMethod() {
            SelectedCharacter.Model.LevelUp();
        }
        private void ExportPDFMethod() {
            var pdfService = new PdfExportService();
            string pathForExport = "AwpAppData\\Charactersheet of " + 
                SelectedCharacter.Name + ".pdf";
            pdfService.ExportCharacterToPdf(SelectedCharacter.Model, pathForExport);
        }
    }
}
