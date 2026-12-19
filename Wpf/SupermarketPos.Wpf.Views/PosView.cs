using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SupermarketPos.Wpf.Views;

public partial class PosView : UserControl
{

	public PosView()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			SearchBox.Focus();
		};
	}
}
