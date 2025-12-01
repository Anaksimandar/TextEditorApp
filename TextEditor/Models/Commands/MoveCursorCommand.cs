using TextEditor.Interfaces;

namespace TextEditor.Models.Commands
{
    public class MoveCursorCommand : ICommand
    {
        private Editor editor;
        private int newRow, newColumn;
        private int oldRow, oldColumn;
        public MoveCursorCommand(Editor editor, int row, int column)
        {
            this.editor = editor;
            this.newRow = row;
            this.newColumn = column;
        }
        public void Execute()
        {
            if (!editor.IsValidPosition(this.newRow, this.newColumn))
            {
                throw new ArgumentOutOfRangeException("Invalid cursor position");
            }

            oldRow = editor.CursorRow;
            oldColumn = editor.CursorColumn;
            editor.MoveCursorTo(newRow, newColumn);
        }
        public void Unexecute()
        {
            editor.MoveCursorTo(oldRow, oldColumn);
        }
    }
}
