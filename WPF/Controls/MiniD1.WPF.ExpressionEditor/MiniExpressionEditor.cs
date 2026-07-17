using MiniD1.WPF.Core;
using System.Text;
using System.Windows;

namespace MiniD1.WPF.ExpressionEditor;

public class MiniExpressionEditor : MiniControl
{
    static MiniExpressionEditor()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(MiniExpressionEditor),
            new FrameworkPropertyMetadata(typeof(MiniExpressionEditor)));
    }

    private readonly StringBuilder _text = new();

    public string Text => _text.ToString();

    public void InsertText(string text)
    {
        _text.Append(text);
    }
}