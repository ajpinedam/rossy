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
public sealed partial class KeyValueRow : UserControl
{
    public KeyValueRow()
    {
        this.InitializeComponent();
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register("Header", typeof(string), typeof(KeyValueRow), new PropertyMetadata(string.Empty));

    public string Header
    {
        get { return (string)GetValue(HeaderProperty); }
        set { SetValue(HeaderProperty, value); }
    }

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register("Value", typeof(string), typeof(KeyValueRow), new PropertyMetadata(string.Empty));

    public string Value
    {
        get { return (string)GetValue(ValueProperty); }
        set { SetValue(ValueProperty, value); }
    }

    public static readonly DependencyProperty ShowBottomBorderProperty =
    DependencyProperty.Register("ShowBottomBorder", typeof(bool), typeof(KeyValueRow), new PropertyMetadata(false));

    public bool ShowBottomBorder
    {
        get { return (bool)GetValue(ShowBottomBorderProperty); }
        set { SetValue(ShowBottomBorderProperty, value); }
    }

    public bool OneRowMode
    {
        get { return (bool)GetValue(OneRowModeProperty); }
        set { SetValue(OneRowModeProperty, value); }
    }

    public static readonly DependencyProperty OneRowModeProperty =
        DependencyProperty.Register("OneRowMode", typeof(bool), typeof(KeyValueRow), new PropertyMetadata(false));

}
