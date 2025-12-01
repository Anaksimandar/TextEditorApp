using TextEditor.Models;

namespace TextEditorTesting
{
    [TestClass]
    public sealed class TextEditorTest
    {
        [TestMethod]
        public void AddsCharAtBeginingOfText()
        {
            // Arrange
            var editor = new Editor();
            // Act
            editor.InsertChar('X');
            // Assert
            string expected = "XHello world\nThis is text\n";
            string actual = string.Join("\n", editor.ShowContent());

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void MovesCursorToSpecifiedPositionCaseDefault1_1()
        {
            // Arrange
            var editor = new Editor();
            // Act
            // Assert
            int expectedRow = 1;
            int expectedColumn = 5;
            Assert.AreEqual(expectedRow, editor.CursorRow);
            Assert.AreEqual(expectedColumn, editor.CursorColumn);
        }
    }
}
