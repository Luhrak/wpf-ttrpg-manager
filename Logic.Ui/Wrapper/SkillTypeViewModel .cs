using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;

namespace De.HsFlensburg.ClientApp002.Logic.Ui.Wrapper {
    public class SkillTypeViewModel {
        private readonly SkillType skillType;

        public SkillTypeViewModel(SkillType skillType) {
            this.skillType = skillType;
        }

        public SkillType SkillType {
            get { return skillType; }
        }

        public override string ToString() {
            return skillType.ToString();
        }
    }
}
