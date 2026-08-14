using System.Runtime.InteropServices;

namespace Flow.Launcher.Plugin.ChineseConverter;

internal static partial class ClipboardWriter
{
    private const uint ClipboardFormatUnicodeText = 13;
    private const uint GlobalMemoryMoveable = 0x0002;
    private const int RetryCount = 8;
    private const int RetryDelayMilliseconds = 40;

    public static string? TryGetText()
    {
        if (!IsClipboardFormatAvailable(ClipboardFormatUnicodeText))
        {
            return null;
        }

        for (var attempt = 0; attempt < RetryCount; attempt++)
        {
            if (OpenClipboard(0))
            {
                try
                {
                    var memory = GetClipboardData(ClipboardFormatUnicodeText);
                    if (memory == 0)
                    {
                        return null;
                    }

                    var buffer = GlobalLock(memory);
                    if (buffer == 0)
                    {
                        return null;
                    }

                    try
                    {
                        return Marshal.PtrToStringUni(buffer);
                    }
                    finally
                    {
                        GlobalUnlock(memory);
                    }
                }
                finally
                {
                    CloseClipboard();
                }
            }

            if (attempt < RetryCount - 1)
            {
                Thread.Sleep(RetryDelayMilliseconds);
            }
        }

        return null;
    }

    public static bool TrySetText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }

        for (var attempt = 0; attempt < RetryCount; attempt++)
        {
            if (OpenClipboard(0))
            {
                try
                {
                    return TryWriteOpenedClipboard(text);
                }
                finally
                {
                    CloseClipboard();
                }
            }

            if (attempt < RetryCount - 1)
            {
                Thread.Sleep(RetryDelayMilliseconds);
            }
        }

        return false;
    }

    private static bool TryWriteOpenedClipboard(string text)
    {
        var byteCount = checked((nuint)((text.Length + 1) * sizeof(char)));
        var memory = GlobalAlloc(GlobalMemoryMoveable, byteCount);
        if (memory == 0)
        {
            return false;
        }

        try
        {
            var buffer = GlobalLock(memory);
            if (buffer == 0)
            {
                return false;
            }

            try
            {
                var characters = text.ToCharArray();
                Marshal.Copy(characters, 0, buffer, characters.Length);
                Marshal.WriteInt16(buffer, characters.Length * sizeof(char), 0);
            }
            finally
            {
                GlobalUnlock(memory);
            }

            if (!EmptyClipboard() || SetClipboardData(ClipboardFormatUnicodeText, memory) == 0)
            {
                return false;
            }

            memory = 0;
            return true;
        }
        finally
        {
            if (memory != 0)
            {
                GlobalFree(memory);
            }
        }
    }

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool OpenClipboard(nint windowHandle);

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool CloseClipboard();

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool EmptyClipboard();

    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool IsClipboardFormatAvailable(uint format);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial nint GetClipboardData(uint format);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial nint SetClipboardData(uint format, nint memoryHandle);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalAlloc(uint flags, nuint bytes);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalLock(nint memoryHandle);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GlobalUnlock(nint memoryHandle);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GlobalFree(nint memoryHandle);
}
