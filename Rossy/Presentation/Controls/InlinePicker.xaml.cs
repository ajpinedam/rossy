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
public sealed partial class InlinePicker : UserControl
{
    public InlinePicker()
    {
        this.InitializeComponent();
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register("Header", typeof(string), typeof(InlinePicker), new PropertyMetadata(null));

    public string Header
    {
        get { return (string)GetValue(HeaderProperty); }
        set { SetValue(HeaderProperty, value); }
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register("Value", typeof(string), typeof(InlinePicker), new PropertyMetadata(null));

    public string Value
    {
        get { return (string)GetValue(ValueProperty); }
        set { SetValue(ValueProperty, value); }
    }

    public bool IsLocked
    {
        get { return (bool)GetValue(IsLockedProperty); }
        set { SetValue(IsLockedProperty, value); }
    }

    public static readonly DependencyProperty IsLockedProperty =
        DependencyProperty.Register("IsLocked", typeof(bool), typeof(InlinePicker), new PropertyMetadata(false));

    public string Symbol
        {
        get { return (string)GetValue(SymbolProperty); }
        set { SetValue(SymbolProperty, value); }
    }

    public static readonly DependencyProperty SymbolProperty =
        DependencyProperty.Register("Symbol", typeof(string), typeof(InlinePicker), new PropertyMetadata(string.Empty));

}
