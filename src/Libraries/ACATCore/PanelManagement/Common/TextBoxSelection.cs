using System;
using System.Windows.Forms;

namespace ACAT.Core.PanelManagement.Common
{
    public sealed class TextBoxSelection
    {
        private readonly TextBox _target;

        public TextBoxSelection(TextBox target)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            Text = target.Text;
            Start = target.SelectionStart;
            Length = target.SelectionLength;
        }

        public string Text { get; }
        public int Start { get; }
        public int Length { get; }
        public int End => Start + Length;

        public bool Matches(TextBox target)
        {
            return target == _target && !target.IsDisposed && target.SelectionStart == Start &&
                target.SelectionLength == Length && target.Text == Text;
        }
    }
}
