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
public sealed partial class BreadcrumbView : UserControl
{
    public BreadcrumbView()
    {
        this.InitializeComponent();
    }

    public static readonly DependencyProperty BreadcrumbProperty =
        DependencyProperty.Register("Breadcrumb", typeof(object), typeof(BreadcrumbView), new PropertyMetadata(null));

    public object Breadcrumb
    {
        get { return (object)GetValue(BreadcrumbProperty); }
        set { SetValue(BreadcrumbProperty, value); }
    }
}
