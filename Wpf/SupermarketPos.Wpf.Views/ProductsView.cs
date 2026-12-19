using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;

namespace SupermarketPos.Wpf.Views;

public partial class ProductsView : UserControl
{
	public ProductsView()
	{
		InitializeComponent();
	}

	private void EditorOverlay_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue is true)
		{
			Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
			{
				BarcodeInput.Focus();
				BarcodeInput.SelectAll();
			}));
		}
	}
}
