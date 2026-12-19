using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Application.Dtos;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class ReportsViewModel : ObservableObject
{
	private readonly IReportService _reports;

	private readonly IReceiptService _receipts;

	private readonly IReportPdfService _reportPdf;

	private SalesReport? _current;

	[ObservableProperty]
	private DateTime _selectedDay;

	[ObservableProperty]
	private DateTime _historyFrom;

	[ObservableProperty]
	private DateTime _historyTo;

	[ObservableProperty]
	private SaleRowViewModel? _selectedSale;

	[ObservableProperty]
	private string? _reportTitle;

	[ObservableProperty]
	private string _saleCountText = "0";

	[ObservableProperty]
	private string _grossText = "0,00 DZD";

	[ObservableProperty]
	private string _cashText = "0,00 DZD";

	[ObservableProperty]
	private bool _hasReport;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? generateXCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? generateZCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loadHistoryCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? openReceiptCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? exportReportCommand;

	public ObservableCollection<SaleRowViewModel> History { get; } = new ObservableCollection<SaleRowViewModel>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime SelectedDay
	{
		get
		{
			return _selectedDay;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(_selectedDay, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedDay);
				_selectedDay = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedDay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime HistoryFrom
	{
		get
		{
			return _historyFrom;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(_historyFrom, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HistoryFrom);
				_historyFrom = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HistoryFrom);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime HistoryTo
	{
		get
		{
			return _historyTo;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(_historyTo, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HistoryTo);
				_historyTo = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HistoryTo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SaleRowViewModel? SelectedSale
	{
		get
		{
			return _selectedSale;
		}
		set
		{
			if (!EqualityComparer<SaleRowViewModel>.Default.Equals(_selectedSale, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedSale);
				_selectedSale = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedSale);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ReportTitle
	{
		get
		{
			return _reportTitle;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_reportTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReportTitle);
				_reportTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReportTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SaleCountText
	{
		get
		{
			return _saleCountText;
		}
		[MemberNotNull("_saleCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_saleCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SaleCountText);
				_saleCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SaleCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GrossText
	{
		get
		{
			return _grossText;
		}
		[MemberNotNull("_grossText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_grossText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GrossText);
				_grossText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GrossText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CashText
	{
		get
		{
			return _cashText;
		}
		[MemberNotNull("_cashText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cashText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CashText);
				_cashText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CashText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasReport
	{
		get
		{
			return _hasReport;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasReport, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasReport);
				_hasReport = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasReport);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GenerateXCommand => generateXCommand ?? (generateXCommand = new AsyncRelayCommand(GenerateXAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GenerateZCommand => generateZCommand ?? (generateZCommand = new AsyncRelayCommand(GenerateZAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadHistoryCommand => loadHistoryCommand ?? (loadHistoryCommand = new AsyncRelayCommand(LoadHistoryAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand OpenReceiptCommand => openReceiptCommand ?? (openReceiptCommand = new AsyncRelayCommand(OpenReceiptAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ExportReportCommand => exportReportCommand ?? (exportReportCommand = new AsyncRelayCommand(ExportReportAsync));

	public ReportsViewModel(IReportService reports, IReceiptService receipts, IReportPdfService reportPdf)
	{
		_reports = reports;
		_receipts = receipts;
		_reportPdf = reportPdf;
		SelectedDay = DateTime.Today;
		HistoryFrom = DateTime.Today.AddDays(-7.0);
		HistoryTo = DateTime.Today;
	}

	[RelayCommand]
	private Task GenerateXAsync()
	{
		return GenerateAsync(isX: true);
	}

	[RelayCommand]
	private Task GenerateZAsync()
	{
		return GenerateAsync(isX: false);
	}

	private async Task GenerateAsync(bool isX)
	{
		SalesReport current = ((!isX) ? (await _reports.GetZReportAsync(SelectedDay)) : (await _reports.GetXReportAsync(SelectedDay)));
		_current = current;
		Show(_current);
	}

	private void Show(SalesReport r)
	{
		ReportTitle = r.Title;
		SaleCountText = r.SaleCount.ToString();
		GrossText = MoneyText.Format(r.GrossTotal);
		CashText = $"{MoneyText.Format(r.PaymentSplit.CashTotal)} ({r.PaymentSplit.CashCount})";
		HasReport = true;
	}

	[RelayCommand]
	private async Task LoadHistoryAsync()
	{
		IReadOnlyList<Sale> obj = await _reports.GetSalesAsync(HistoryFrom.Date, HistoryTo.Date.AddDays(1.0));
		History.Clear();
		foreach (Sale item in obj)
		{
			History.Add(new SaleRowViewModel(item));
		}
	}

	[RelayCommand]
	private async Task OpenReceiptAsync()
	{
		if (SelectedSale != null)
		{
			OpenPdf(await _receipts.RenderPdfAsync(SelectedSale.Sale), "Fis_" + SelectedSale.ReceiptNo + ".pdf");
		}
	}

	[RelayCommand]
	private async Task ExportReportAsync()
	{
		if ((object)_current != null)
		{
			SaveFileDialog dialog = new SaveFileDialog
			{
				FileName = $"{_current.Title}_{_current.FromInclusive:yyyyMMdd}.pdf",
				Filter = "PDF (*.pdf)|*.pdf"
			};
			if (dialog.ShowDialog() == true)
			{
				await _reportPdf.SavePdfAsync(_current, dialog.FileName);
				TryOpen(dialog.FileName);
			}
		}
	}

	private static void OpenPdf(byte[] bytes, string fileName)
	{
		string path = Path.Combine(Path.GetTempPath(), fileName);
		File.WriteAllBytes(path, bytes);
		TryOpen(path);
	}

	private static void TryOpen(string path)
	{
		try
		{
			Process.Start(new ProcessStartInfo(path)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}
}
