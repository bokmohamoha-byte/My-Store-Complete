using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Threading;
using System.Windows;

namespace SupermarketPos.Wpf.Localization;

public sealed class LocalizationManager : INotifyPropertyChanged
{
	private readonly ResourceManager _resources = new ResourceManager("SupermarketPos.Wpf.Localization.Strings", typeof(LocalizationManager).Assembly);

	private CultureInfo _culture = CultureInfo.GetCultureInfo("ar-DZ");

	public static LocalizationManager Instance { get; } = new LocalizationManager();

	public string CurrentLanguage => _culture.TwoLetterISOLanguageName;

	public FlowDirection FlowDirection
	{
		get
		{
			if (!(_culture.TwoLetterISOLanguageName == "ar"))
			{
				return FlowDirection.LeftToRight;
			}
			return FlowDirection.RightToLeft;
		}
	}

	public string this[string key] => _resources.GetString(key, _culture) ?? key;

	public event PropertyChangedEventHandler? PropertyChanged;

	private LocalizationManager()
	{
	}

	public string Format(string key, params object[] args)
	{
		return string.Format(this[key], args);
	}

	public void SetLanguage(string code)
	{
		if (string.IsNullOrWhiteSpace(code))
		{
			code = "ar";
		}
		_culture = code switch
		{
			"ar" => CultureInfo.GetCultureInfo("ar-DZ"), 
			"fr" => CultureInfo.GetCultureInfo("fr-DZ"), 
			"en" => CultureInfo.GetCultureInfo("en-DZ"), 
			_ => CultureInfo.GetCultureInfo("ar-DZ"), 
		};
		Thread.CurrentThread.CurrentUICulture = _culture;
		Thread.CurrentThread.CurrentCulture = _culture;
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentLanguage"));
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("FlowDirection"));
	}
}
