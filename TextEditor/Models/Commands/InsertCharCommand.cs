using TextEditor.Interfaces;

namespace TextEditor.Models.Commands
{
    public class InsertCharCommand : ICommand
    {
        private Editor editor;
        private char character;
        public InsertCharCommand(Editor editor, char character)
        {
            this.editor = editor;
            this.character = character;
        }
        public void Execute()
        {
            editor.InsertChar(character);
            Console.WriteLine($"Inserted character '{character}'" + editor.ShowContent());
        }
        public void Unexecute()
        {
            // Logic to remove character from editor
        }
    }
}
