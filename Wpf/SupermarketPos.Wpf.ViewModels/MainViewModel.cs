using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class MainViewModel : ObservableObject
{
	private readonly IServiceProvider _provider;

	private readonly IAuthService _auth;

	private DashboardViewModel? _dashboard;

	private PosViewModel? _pos;

	private ProductsViewModel? _products;

	private ReportsViewModel? _reports;

	private SettingsViewModel? _settings;

	[ObservableProperty]
	private object _currentViewModel;

	[ObservableProperty]
	private bool _isLoggedIn;

	[ObservableProperty]
	private bool _isAdmin;

	[ObservableProperty]
	private string _userDisplay = string.Empty;

	[ObservableProperty]
	private string _activeScreen = "pos";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? showDashboardCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? showPosCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? showProductsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? showReportsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? showSettingsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? logoutCommand;

	public LoginViewModel Login { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public object CurrentViewModel
	{
		get
		{
			return _currentViewModel;
		}
		[MemberNotNull("_currentViewModel")]
		set
		{
			if (!EqualityComparer<object>.Default.Equals(_currentViewModel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentViewModel);
				_currentViewModel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentViewModel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoggedIn
	{
		get
		{
			return _isLoggedIn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoggedIn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoggedIn);
				_isLoggedIn = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoggedIn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAdmin
	{
		get
		{
			return _isAdmin;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAdmin, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAdmin);
				_isAdmin = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAdmin);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UserDisplay
	{
		get
		{
			return _userDisplay;
		}
		[MemberNotNull("_userDisplay")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_userDisplay, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UserDisplay);
				_userDisplay = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UserDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ActiveScreen
	{
		get
		{
			return _activeScreen;
		}
		[MemberNotNull("_activeScreen")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_activeScreen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ActiveScreen);
				_activeScreen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ActiveScreen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShowDashboardCommand => showDashboardCommand ?? (showDashboardCommand = new AsyncRelayCommand(ShowDashboardAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShowPosCommand => showPosCommand ?? (showPosCommand = new AsyncRelayCommand(ShowPosAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShowProductsCommand => showProductsCommand ?? (showProductsCommand = new AsyncRelayCommand(ShowProductsAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowReportsCommand => showReportsCommand ?? (showReportsCommand = new RelayCommand(ShowReports));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ShowSettingsCommand => showSettingsCommand ?? (showSettingsCommand = new AsyncRelayCommand(ShowSettingsAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand LogoutCommand => logoutCommand ?? (logoutCommand = new RelayCommand(Logout));

	public MainViewModel(IServiceProvider provider, IAuthService auth, LoginViewModel login)
	{
		_provider = provider;
		_auth = auth;
		Login = login;
		Login.LoggedIn += OnLoggedIn;
		CurrentViewModel = login;
	}

	private async void OnLoggedIn(User user)
	{
		IsLoggedIn = true;
		IsAdmin = user.IsAdmin;
		UserDisplay = $"{user.DisplayName} ({user.Role})";
		if (user.IsAdmin)
		{
			await ShowDashboardAsync();
		}
		else
		{
			await ShowPosAsync();
		}
	}

	[RelayCommand]
	private async Task ShowDashboardAsync()
	{
		User? currentUser = _auth.CurrentUser;
		if (currentUser != null && currentUser.IsAdmin)
		{
			if (_dashboard == null)
			{
				_dashboard = _provider.GetRequiredService<DashboardViewModel>();
			}
			await _dashboard.RefreshAsync();
			CurrentViewModel = _dashboard;
			ActiveScreen = "dashboard";
		}
	}

	[RelayCommand]
	private async Task ShowPosAsync()
	{
		if (_pos == null)
		{
			_pos = _provider.GetRequiredService<PosViewModel>();
		}
		await _pos.InitializeAsync();
		CurrentViewModel = _pos;
		ActiveScreen = "pos";
	}

	[RelayCommand]
	private async Task ShowProductsAsync()
	{
		User? currentUser = _auth.CurrentUser;
		if (currentUser != null && currentUser.IsAdmin)
		{
			if (_products == null)
			{
				_products = _provider.GetRequiredService<ProductsViewModel>();
			}
			await _products.RefreshAsync();
			CurrentViewModel = _products;
			ActiveScreen = "products";
		}
	}

	[RelayCommand]
	private void ShowReports()
	{
		User? currentUser = _auth.CurrentUser;
		if (currentUser != null && currentUser.IsAdmin)
		{
			if (_reports == null)
			{
				_reports = _provider.GetRequiredService<ReportsViewModel>();
			}
			CurrentViewModel = _reports;
			ActiveScreen = "reports";
		}
	}

	[RelayCommand]
	private async Task ShowSettingsAsync()
	{
		User? currentUser = _auth.CurrentUser;
		if (currentUser != null && currentUser.IsAdmin)
		{
			if (_settings == null)
			{
				_settings = _provider.GetRequiredService<SettingsViewModel>();
			}
			await _settings.LoadAsync();
			CurrentViewModel = _settings;
			ActiveScreen = "settings";
		}
	}

	[RelayCommand]
	private void Logout()
	{
		_auth.Logout();
		IsLoggedIn = false;
		IsAdmin = false;
		UserDisplay = string.Empty;
		_dashboard = null;
		_pos = null;
		_products = null;
		_reports = null;
		_settings = null;
		CurrentViewModel = Login;
	}
}
