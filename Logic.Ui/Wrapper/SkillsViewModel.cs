using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using De.HsFlensburg.ClientApp002.Logic.Ui.Base;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {

    public class SkillsViewModel : ViewModelBase<Skills> {

        public SkillsViewModel() { }
        public SkillsViewModel(Skills m) : base(m) {
            Strength = m.Strength;
            Dexterity = m.Dexterity;
            Constitution = m.Constitution;
            Intelligence = m.Intelligence;
            Wisdom = m.Wisdom;
            Charisma = m.Charisma;
        }


        public int Strength {
            get { return Model.Strength; }
            set { Model.Strength = value; }
        }
        public int Dexterity {
            get { return Model.Dexterity; }
            set { Model.Dexterity = value; }
        }
        public int Constitution {
            get { return Model.Constitution; }
            set { Model.Constitution = value; }
        }
        public int Intelligence {
            get { return Model.Intelligence; }
            set { Model.Intelligence = value; }
        }
        public int Wisdom {
            get { return Model.Wisdom; }
            set { Model.Wisdom = value; }
        }
        public int Charisma {
            get { return Model.Charisma; }
            set { Model.Charisma = value; }
        }

        public int StrengthModifer {
            get { return Model.GetModifierByType(SkillType.Strength); }
        }
        public int DexterityModifer {
            get { return Model.GetModifierByType(SkillType.Dexterity); }
        }
        public int ConstitutionModifer {
            get { return Model.GetModifierByType(SkillType.Constitution); }
        }
        public int IntelligenceModifer {
            get { return Model.GetModifierByType(SkillType.Intelligence); }
        }
        public int WisdomModifer {
            get { return Model.GetModifierByType(SkillType.Wisdom); }
        }
        public int CharismaModifer {
            get { return Model.GetModifierByType(SkillType.Charisma); }
        }

        public override void NewModelAssigned() {
        }
    }
}
