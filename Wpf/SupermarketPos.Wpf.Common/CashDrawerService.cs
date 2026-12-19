using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace SupermarketPos.Wpf.Common;

public static class CashDrawerService
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DocInfo1
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string DocumentName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string? OutputFile;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DataType;
	}

	private static readonly byte[] DrawerPulse = new byte[5] { 27, 112, 0, 25, 250 };

	public static void OpenDefaultPrinterDrawer()
	{
		int size = 0;
		GetDefaultPrinter(null, ref size);
		if (size == 0)
		{
			throw new InvalidOperationException("No default printer is configured in Windows.");
		}
		StringBuilder stringBuilder = new StringBuilder(size);
		if (!GetDefaultPrinter(stringBuilder, ref size))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		if (!OpenPrinter(stringBuilder.ToString(), out var printer, IntPtr.Zero))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		try
		{
			DocInfo1 documentInfo = new DocInfo1
			{
				DocumentName = "Open cash drawer",
				DataType = "RAW"
			};
			if (StartDocPrinter(printer, 1, ref documentInfo) == 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			try
			{
				if (!StartPagePrinter(printer))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				try
				{
					if (!WritePrinter(printer, DrawerPulse, DrawerPulse.Length, out var written) || written != DrawerPulse.Length)
					{
						throw new Win32Exception(Marshal.GetLastWin32Error());
					}
				}
				finally
				{
					EndPagePrinter(printer);
				}
			}
			finally
			{
				EndDocPrinter(printer);
			}
		}
		finally
		{
			ClosePrinter(printer);
		}
	}

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool GetDefaultPrinter(StringBuilder? printerName, ref int size);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool OpenPrinter(string printerName, out nint printer, nint defaults);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool ClosePrinter(nint printer);

	[DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int StartDocPrinter(nint printer, int level, ref DocInfo1 documentInfo);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool EndDocPrinter(nint printer);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool StartPagePrinter(nint printer);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool EndPagePrinter(nint printer);

	[DllImport("winspool.drv", SetLastError = true)]
	private static extern bool WritePrinter(nint printer, byte[] buffer, int count, out int written);
}
