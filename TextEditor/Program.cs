using TextEditor.Models;
using TextEditor.Models.Commands;
using TextEditor.UI;

namespace TextEditor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Editor editor = new Editor();

            MoveCursorCommand cursorCommand1_1 = new MoveCursorCommand(editor, 1, 1);
            MoveCursorCommand cursorCommand1_4 = new MoveCursorCommand(editor, 1, 4);
            MoveCursorCommand cursorCommand1_15= new MoveCursorCommand(editor, 1, 15);
            InsertCharCommand insertACommand = new InsertCharCommand(editor, 'A');

            Button moveCursorBtn1_1 = new Button(editor,cursorCommand1_1);
            Button moveCursorBtn1_4 = new Button(editor, cursorCommand1_4);
            Button moveCursorBtn1_15 = new Button(editor, cursorCommand1_15);
            Button insertAButton = new Button(editor, insertACommand);  
          
            moveCursorBtn1_1.Click();
            moveCursorBtn1_4.Click();
            moveCursorBtn1_15.Click();
            insertAButton.Click();
         
            Console.WriteLine("Final editor content:");
            Console.WriteLine(editor.ShowContent());
        }
    }
}
