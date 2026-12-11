using System;
using System.Runtime.InteropServices;

namespace FLiNGTrainerGUI_WPF;

internal class TrMemoryMappedFile
{
	[Flags]
	public enum FileMapProtection : uint
	{
		PageReadonly = 2u,
		PageReadWrite = 4u,
		PageWriteCopy = 8u,
		PageExecuteRead = 0x20u,
		PageExecuteReadWrite = 0x40u,
		SectionCommit = 0x8000000u,
		SectionImage = 0x1000000u,
		SectionNoCache = 0x10000000u,
		SectionReserve = 0x4000000u
	}

	[Flags]
	public enum FileMapAccess : uint
	{
		FileMapCopy = 1u,
		FileMapWrite = 2u,
		FileMapRead = 4u,
		FileMapAllAccess = 8u
	}

	public static IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr CreateFileMapping(IntPtr hFile, IntPtr lpAttributes, FileMapProtection flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string lpName);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr OpenFileMapping(FileMapAccess dwDesiredAccess, bool bInheritHandle, string lpName);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr MapViewOfFile(IntPtr hFileMappingObject, FileMapAccess dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, uint dwNumberOfBytesToMap);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool CloseHandle(IntPtr hObject);
}
