using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class LoginViewModel : ObservableObject
{
	private readonly IAuthService _auth;

	[ObservableProperty]
	private string _username = string.Empty;

	[ObservableProperty]
	private string _password = string.Empty;

	[ObservableProperty]
	private string? _error;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loginCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Username
	{
		get
		{
			return _username;
		}
		[MemberNotNull("_username")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_username, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Username);
				_username = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Username);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Password
	{
		get
		{
			return _password;
		}
		[MemberNotNull("_password")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_password, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Password);
				_password = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Password);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Error
	{
		get
		{
			return _error;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_error, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Error);
				_error = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Error);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoginCommand => loginCommand ?? (loginCommand = new AsyncRelayCommand(LoginAsync));

	public event Action<User>? LoggedIn;

	public LoginViewModel(IAuthService auth)
	{
		_auth = auth;
	}

	[RelayCommand]
	private async Task LoginAsync()
	{
		Error = null;
		try
		{
			User obj = await _auth.LoginAsync(Username, Password);
			Password = string.Empty;
			this.LoggedIn?.Invoke(obj);
		}
		catch (Exception ex)
		{
			Error = ex.Message;
		}
	}
}
