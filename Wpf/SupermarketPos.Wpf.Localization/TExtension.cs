using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace SupermarketPos.Wpf.Localization;

public sealed class TExtension : MarkupExtension
{
	public string Key { get; set; }

	public TExtension()
	{
		Key = string.Empty;
	}

	public TExtension(string key)
	{
		Key = key;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return new Binding("[" + Key + "]")
		{
			Source = LocalizationManager.Instance,
			Mode = BindingMode.OneWay
		}.ProvideValue(serviceProvider);
	}
}
