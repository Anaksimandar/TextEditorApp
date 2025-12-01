using System;
using System.Collections.Generic;
using System.Text;
using TextEditor.Interfaces;
using TextEditor.Models;

namespace TextEditor.UI
{
    public class Button
    {
        private Editor editor;
        private ICommand command;

        public Button(Editor editor, ICommand command)
        {
            this.editor = editor;
            this.command = command;
        }

        public void Click()
        {
            if (!editor.TryExecuteCommand(command, out Exception error))
            {
                if (error is ArgumentOutOfRangeException)
                {
                    Console.WriteLine($"Command {command.GetType().Name} validation failed: {error.Message}");
                }
                else
                {
                    Console.WriteLine($"Command {command.GetType().Name} failed: {error.GetType().Name}: {error.Message}");
                }
            }
            
        }
    }
}
