using TextEditor.Interfaces;

namespace TextEditor.Models.Commands
{
    public class DeleteCharCommand : ICommand
    {
        private Editor editor;
        public DeleteCharCommand(Editor editor)
        {
            this.editor = editor;
        }
        public void Execute()
        {
            editor.DeleteChar();
        }

        public void Unexecute()
        {
            throw new NotImplementedException();
        }
    }
}
