using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace WinHub;

/// <summary>Безопасные и обратимые настройки Windows.</summary>
public static class WindowsSettings
{
    private const string PersonalizeKey =
        @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    // ---- Тёмная тема ----
    public static bool GetDarkMode()
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
        return (key?.GetValue("AppsUseLightTheme") as int?) == 0;
    }

    public static void SetDarkMode(bool on)
    {
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey, writable: true);
        if (key == null) return;
        int value = on ? 0 : 1;
        key.SetValue("AppsUseLightTheme", value, RegistryValueKind.DWord);
        key.SetValue("SystemUsesLightTheme", value, RegistryValueKind.DWord);
    }

    // ---- Анимации окон ----
    private const uint SPI_GETCLIENTAREAANIMATION = 0x1042;
    private const uint SPI_SETCLIENTAREAANIMATION = 0x1043;
    private const uint SPIF_UPDATE_AND_SEND = 0x01 | 0x02;

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true)]
    private static extern bool SpiGet(uint action, uint param, ref int value, uint winIni);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", ExactSpelling = true)]
    private static extern bool SpiSet(uint action, uint param, IntPtr value, uint winIni);

    public static bool GetAnimations()
    {
        int flag = 1;
        SpiGet(SPI_GETCLIENTAREAANIMATION, 0, ref flag, 0);
        return flag != 0;
    }

    public static void SetAnimations(bool on)
    {
        SpiSet(SPI_SETCLIENTAREAANIMATION, 0, new IntPtr(on ? 1 : 0), SPIF_UPDATE_AND_SEND);
    }
}
