using De.HsFlensburg.ClientApp002.Business.Model.BusinessObjects;
using PDFjet.NET;

namespace De.HsFlensburg.ClientApp002.Services.PdfExport {
    internal static class PdfFormater {

        private static readonly int breakSize = 20;
        // Starting coordinate for content
        private static readonly float y = 50;
        private static readonly float x = 50;

        internal static void FormatCharacterToParagraph(PDF pdf, Character character) {
            float yOffset = y;
            var page = new Page(pdf, A4.PORTRAIT);
            var font = new Font(pdf, CoreFont.HELVETICA);

            string[] textToDraw = {
                "Character Sheet of " + character.Name,
                "Folk: " + character.Folk.Name,
                "Class: " + character.Role.Name,
                "Level: " + character.Role.Level,
                "Speed " + character.Folk.Speed,
                "Health: " + character.Role.Health.Current + "/" + character.Role.Health.Max,
                "Skills: " + character.Skills.ToString(),
                "Abilities: " + character.GetUnlockedAbilities(),
                "Items: " + character.Items
            };

            yOffset = DrawParagraph(page, font, yOffset, x, 24, breakSize, textToDraw[0]);
            for (int i = 1; i < textToDraw.Length; i++) {
                yOffset = DrawParagraph(page, font, yOffset, x, 16, breakSize, textToDraw[i]);
            }
        }

        internal static void FormatGroupToParagraph(PDF pdf, Group group) {
            // Starting coordinate for content
            float yOffset = y;
            var page = new Page(pdf, A4.PORTRAIT);
            var font = new Font(pdf, CoreFont.HELVETICA);

            string[] textToDraw = {
                "Groupsheet of " + group.Name,
                "Note: " + group.Note,
                "Members: " + group.Members.ToString(),
            };

            yOffset = DrawParagraph(page, font, yOffset, x, 24, breakSize, textToDraw[0]);
            for (int i = 1; i < textToDraw.Length; i++) {
                yOffset = DrawParagraph(page, font, yOffset, x, 16, breakSize, textToDraw[i]);
            }
        }

        private static float DrawParagraph(Page page, Font font, float y, float x, 
                                        int fontSize, int breakSize, string text) {
            var line = new TextLine(font, text);
            line.SetPosition(x, y);
            line.SetFontSize(fontSize);
            line.DrawOn(page);
            y += breakSize + fontSize;
            return y;
        }
    }
}
