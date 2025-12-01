using System;
using System.Collections.Generic;
using System.Text;

namespace TextEditor.Interfaces
{
    public interface ICommand
    {
        void Execute();
        void Unexecute();
    }
}
