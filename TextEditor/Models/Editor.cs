using System;
using System.Collections.Generic;
using System.Text;
using TextEditor.Interfaces;

namespace TextEditor.Models
{
    public class Editor
    {
        private List<string> text;
        public int CursorColumn { get; private set; } // this will be each character in string
        public int CursorRow { get; private set; } // this will be each string in list of strings

        private Stack<ICommand> _executedCommands;
        private Stack<ICommand> _undoneCommands;
        public Editor()
        {
            text = new List<string>()
            {
                "Hello world",
                "This is text"
            };
            _undoneCommands = new Stack<ICommand>();
            _executedCommands = new Stack<ICommand>();
            CursorRow = 0;
            CursorColumn = 0;
        }

        public void ExecuteCommand(ICommand command)
        {
            try
            {
                command.Execute();               
                _executedCommands.Push(command); 
                _undoneCommands.Clear();         
            }
            catch (ArgumentOutOfRangeException)
            {
                // Known validation failure: do not push to history; propagate so caller can react.
                throw;
            }
            catch (Exception)
            {
                // Unexpected failure: attempt to roll back if possible, then rethrow.
                try
                {
                    command.Unexecute();
                }
                catch
                {

                }

                throw;
            }
        }

        // Non-throwing helper for callers (e.g. UI) that prefer an error result
        public bool TryExecuteCommand(ICommand command, out Exception error)
        {
            try
            {
                ExecuteCommand(command);
                error = null!;
                return true;
            }
            catch (Exception ex)
            {
                error = ex;
                return false;
            }
        }

        public void InsertChar(char character)
        {
            var line = text[CursorRow];

            text[CursorRow] = line.Substring(0, CursorColumn) + character + line.Substring(CursorColumn);
            CursorColumn++;
        }

        public void DeleteChar()
        {
            var line = text[CursorRow];
            if (CursorColumn == 0) return; // nothing to delete
            text[CursorRow] = line.Substring(0, CursorColumn - 1) + line.Substring(CursorColumn);
            CursorColumn--;
        }

        public string ShowContent()
        {
            string result = "";

            foreach (var line in text)
            {
                result += line + "\n";
            }

            return result;
        }

        public void MoveCursorTo(int row, int column)
        {
            if (!IsValidPosition(row, column))
            {
                throw new ArgumentOutOfRangeException("Invalid cursor position");
            }
            this.CursorRow = row;
            this.CursorColumn = column;
            Console.WriteLine($"Cursor moved to row {row}, column {column}.");
        }

        public bool IsValidPosition(int row, int column)
        {
            if (row < 0 || row >= text.Count)
                return false;
            if (column < 0 || column > text[row].Length)
                return false;
            return true;
        }
        public void Undo()
        {
            if (_executedCommands.Count == 0)
            {
                Console.WriteLine("No commands to undo.");
                return;
            }
            var command = _executedCommands.Pop();
            command.Unexecute();
            _undoneCommands.Push(command);
        }

        public void Redo()
        {
            if (_undoneCommands.Count == 0)
            {
                Console.WriteLine("No commands to redo.");
                return;
            }
            var command = _undoneCommands.Pop();
            command.Execute();
            _executedCommands.Push(command);
        }
    }
}
