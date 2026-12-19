using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SupermarketPos.Wpf.ViewModels;

namespace SupermarketPos.Wpf.Views;

public partial class LoginView : UserControl
{

	public LoginView()
	{
		InitializeComponent();
		PasswordBox.PasswordChanged += delegate
		{
			if (base.DataContext is LoginViewModel loginViewModel)
			{
				loginViewModel.Password = PasswordBox.Password;
			}
		};
	}
}
