using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// The User Control item template is documented at https://go.microsoft.com/fwlink/?LinkId=234236

namespace Contenido.Presentation.Controls;
public sealed partial class ValuePickerButton : UserControl
{
    public ValuePickerButton()
    {
        this.InitializeComponent();
    }

    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register("PlaceholderText", typeof(string), typeof(ValuePickerButton), new PropertyMetadata(string.Empty));

    public string PlaceholderText
        {
        get { return (string)GetValue(PlaceholderTextProperty); }
        set { SetValue(PlaceholderTextProperty, value); }
    }

    public static readonly DependencyProperty SelectTextProperty =
        DependencyProperty.Register("SelectText", typeof(string), typeof(ValuePickerButton), new PropertyMetadata(string.Empty));

    public string SelectText
        {
        get { return (string)GetValue(SelectTextProperty); }
        set { SetValue(SelectTextProperty, value); }
    }

    public ICommand ActiveCommand
        {
        get { return (ICommand)GetValue(ActiveCommandProperty); }
        set { SetValue(ActiveCommandProperty, value); }
    }

    public static readonly DependencyProperty ActiveCommandProperty =
        DependencyProperty.Register("ActiveCommand", typeof(ICommand), typeof(ValuePickerButton), new PropertyMetadata(null));
}
