using System;
using System.ComponentModel;

namespace De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects {

    [Serializable] public class Skills : INotifyPropertyChanged {
        private static readonly Random rng = new Random();
        private int strength;
        private int dexterity;
        private int constitution;
        private int intelligence;
        private int wisdom;
        private int charisma;

        public int Strength {
            get { return strength; }
            set {
                if (strength == value) return;
                strength = value;
                OnPropertyChanged("Strength");
            }
        }
        public int Dexterity {
            get { return dexterity; }
            set {
                if (dexterity == value) return;
                dexterity = value;
                OnPropertyChanged("Dexterity");
            }
        }
        public int Constitution {
            get { return constitution; }
            set {
                if (constitution == value) return;
                constitution = value;
                OnPropertyChanged("Constitution");
            }
        }
        public int Intelligence {
            get { return intelligence; }
            set {
                if (intelligence == value) return;
                intelligence = value;
                OnPropertyChanged("Intelligence");
            }
        }
        public int Wisdom {
            get { return wisdom; }
            set {
                if (wisdom == value) return;
                wisdom = value;
                OnPropertyChanged("Wisdom");
            }
        }
        public int Charisma {
            get { return charisma; }
            set {
                if (charisma == value) return;
                charisma = value;
                OnPropertyChanged("Charisma");
            }
        }


        public void InitiateSkillsStandardArray(SkillType[] priorityOrder) {
            // Priority‐order constructor using standard Array 
            if (priorityOrder == null || priorityOrder.Length != 6)
                throw new ArgumentException(
                    "Must specify exactly six AbilityTypes in priority order."
                    );

            int[] standardArray = { 15, 14, 13, 12, 10, 8 };
            DistributePrioritizedSkills(priorityOrder, standardArray);
        }

        public void InitiateSkillsRollRandom(SkillType[] priorityOrder) {
            // Priority‐order constructor using standard Array 
            if (priorityOrder == null || priorityOrder.Length != 6)
                throw new ArgumentException(
                    "Must specify exactly six AbilityTypes in priority order."
                    );

            int[] randomArray = generateRandomSkillArray();
            DistributePrioritizedSkills(priorityOrder, randomArray);
        }

        private static int[] generateRandomSkillArray() {
            int[] randomArray = new int[6];
            for (int i = 0; i < 6; i++) {
                randomArray[i] = rng.Next(6, 19);
            }
            Array.Sort(randomArray);
            Array.Reverse(randomArray);
            return randomArray;
        }

        private void DistributePrioritizedSkills(SkillType[] priorityOrder, int[] skillpoints) {
            for (int i = 0; i < 6; i++) {
                int val = skillpoints[i];
                switch (priorityOrder[i]) {
                    case SkillType.Strength: Strength = val; break;
                    case SkillType.Dexterity: Dexterity = val; break;
                    case SkillType.Constitution: Constitution = val; break;
                    case SkillType.Intelligence: Intelligence = val; break;
                    case SkillType.Wisdom: Wisdom = val; break;
                    case SkillType.Charisma: Charisma = val; break;
                }
            }
        }

        override public string ToString() {
            return string.Format(
                "STR: {0}, DEX: {1}, CON: {2}, INT: {3}, WIS: {4}, CHA: {5}",
                strength, dexterity, constitution, intelligence, wisdom, charisma
            );
        }

        private static int GetModifier(int score) {
            // Converts Skill to Modifer ( 8 -> -1, 10 -> 0, 16 -> 3 )
            return (int)Math.Floor((score - 10) / 2.0);
        }

        public int GetSkillByType(SkillType skill) {
            int statValue;
            switch (skill) {
                case SkillType.Strength: statValue = Strength; break;
                case SkillType.Dexterity: statValue = Dexterity; break;
                case SkillType.Constitution: statValue = Constitution; break;
                case SkillType.Intelligence: statValue = Intelligence; break;
                case SkillType.Wisdom: statValue = Wisdom; break;
                case SkillType.Charisma: statValue = Charisma; break;
                default: throw new ArgumentOutOfRangeException(nameof(skill), skill, null);
            }
            return statValue;
        }

        public int GetModifierByType(SkillType skill) {
            int raw = GetSkillByType(skill);
            return GetModifier(raw);
        }

        public string SkillCheck(SkillType skill) {
            // D20 dice roll and add skill 
            int roll = rng.Next(1, 21);
            int modifier = GetModifierByType(skill); 

            return (roll + modifier) + " (" + roll + " + " + modifier + " " + skill + ")";
        }


        [field: NonSerialized] public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}