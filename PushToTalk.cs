using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Media;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("PushToTalk")]
[assembly: AssemblyDescription("Minimal hold-to-talk microphone controller for Windows")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new PushToTalkContext());
    }
}

internal sealed class PushToTalkContext : ApplicationContext
{
    private readonly NotifyIcon tray;
    private readonly Timer keyTimer;
    private readonly string iniPath;
    private int talkKey;
    private string talkKeyName;
    private bool pressed;
    private bool muteOnExit;
    private ERole role;

    public PushToTalkContext()
    {
        iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PushToTalk.ini");

        var menu = new ContextMenuStrip();
        menu.Items.Add("Reload configuration", null, delegate { LoadConfiguration(true); });
        menu.Items.Add("Open configuration", null, delegate { OpenConfiguration(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, delegate { ExitThread(); });

        tray = new NotifyIcon
        {
            ContextMenuStrip = menu,
            Icon = SystemIcons.Application,
            Text = "Push to Talk",
            Visible = true
        };

        LoadConfiguration(false);
        keyTimer = new Timer { Interval = 10 };
        keyTimer.Tick += delegate { PollKey(); };
        keyTimer.Start();
    }

    private void LoadConfiguration(bool notify)
    {
        if (!File.Exists(iniPath))
            CreateDefaultIni();

        string keyName = Ini.Read("PushToTalk", "Key", "F13", iniPath).Trim();
        int parsed;
        if (!VirtualKeys.TryParse(keyName, out parsed))
        {
            ShowError("Unknown key '" + keyName + "'. Keeping the previous key.\n\nUse a name such as F13, CAPSLOCK, SPACE, or a virtual-key number such as 0x7C.");
            return;
        }

        talkKey = parsed;
        talkKeyName = keyName;
        role = ParseRole(Ini.Read("PushToTalk", "DeviceRole", "Communications", iniPath));
        muteOnExit = ParseBool(Ini.Read("PushToTalk", "MuteOnExit", "true", iniPath), true);
        pressed = false;
        SetMuted(true);
        UpdateTray(false);

        if (notify)
            tray.ShowBalloonTip(1500, "Push to Talk", "Configuration reloaded. Hold " + keyName + " to speak.", ToolTipIcon.Info);
    }

    private void OpenConfiguration()
    {
        try { Process.Start(iniPath); }
        catch (Exception ex) { ShowError("Could not open the configuration file.\n\n" + ex.Message); }
    }

    private void CreateDefaultIni()
    {
        File.WriteAllText(iniPath,
            "; PushToTalk configuration\r\n" +
            "; Key may be a key name (F13, CAPSLOCK, SPACE, etc.) or a virtual-key code (0x7C).\r\n" +
            "; F13 is a good default because most keyboards do not otherwise use it; map a spare button to F13.\r\n" +
            "[PushToTalk]\r\n" +
            "Key=F13\r\n" +
            "; Communications targets the default communications microphone. Console targets the normal default mic.\r\n" +
            "DeviceRole=Communications\r\n" +
            "MuteOnExit=true\r\n",
            new UTF8Encoding(false));
    }

    private void PollKey()
    {
        bool isDown = IsDown(talkKey);

        // Some keyboard drivers also report a generic modifier state. Ensure a
        // side-specific binding can never be activated by the opposite side.
        if (talkKey == 0xA2) isDown = isDown && !IsDown(0xA3); // LCTRL, not RCTRL
        if (talkKey == 0xA3) isDown = isDown && !IsDown(0xA2); // RCTRL, not LCTRL
        if (talkKey == 0xA0) isDown = isDown && !IsDown(0xA1); // LSHIFT, not RSHIFT
        if (talkKey == 0xA1) isDown = isDown && !IsDown(0xA0); // RSHIFT, not LSHIFT
        if (talkKey == 0xA4) isDown = isDown && !IsDown(0xA5); // LALT, not RALT
        if (talkKey == 0xA5) isDown = isDown && !IsDown(0xA4); // RALT, not LALT

        if (isDown && !pressed)
        {
            pressed = true;
            SetMuted(false);
            SoundCue.Play("down.wav");
            UpdateTray(true);
        }
        else if (!isDown && pressed)
        {
            pressed = false;
            SetMuted(true);
            SoundCue.Play("up.wav");
            UpdateTray(false);
        }
    }

    private static bool IsDown(int virtualKey)
    {
        return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    private void UpdateTray(bool live)
    {
        tray.Icon = live ? SystemIcons.Information : SystemIcons.Application;
        tray.Text = live
            ? "Push to Talk — live (" + talkKeyName + ")"
            : "Push to Talk — muted (" + talkKeyName + ")";
    }

    private void SetMuted(bool muted)
    {
        try { Audio.SetDefaultCaptureMute(muted, role); }
        catch (Exception ex)
        {
            tray.ShowBalloonTip(3000, "Push to Talk", "Could not " + (muted ? "mute" : "unmute") + " the microphone: " + ex.Message, ToolTipIcon.Error);
        }
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Push to Talk", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    protected override void ExitThreadCore()
    {
        keyTimer.Stop();
        keyTimer.Dispose();
        if (muteOnExit)
            SetMuted(true);
        tray.Visible = false;
        tray.Dispose();
        base.ExitThreadCore();
    }

    private static bool ParseBool(string value, bool fallback)
    {
        bool result;
        return bool.TryParse(value, out result) ? result : fallback;
    }

    private static ERole ParseRole(string value)
    {
        return value.Trim().Equals("Console", StringComparison.OrdinalIgnoreCase) ? ERole.eConsole : ERole.eCommunications;
    }
}

internal static class SoundCue
{
    private static readonly Dictionary<string, SoundPlayer> Players = new Dictionary<string, SoundPlayer>(StringComparer.OrdinalIgnoreCase);

    public static void Play(string fileName)
    {
        try
        {
            string path = Path.Combine(Environment.CurrentDirectory, fileName);
            if (!File.Exists(path)) path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            if (!File.Exists(path)) return;
            SoundPlayer player;
            if (!Players.TryGetValue(path, out player))
            {
                player = new SoundPlayer(path);
                player.Load();
                Players[path] = player;
            }
            player.Play();
        }
        catch { }
    }
}

internal static class VirtualKeys
{
    private static readonly Dictionary<string, int> Aliases = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        { "CAPSLOCK", 0x14 }, { "SPACE", 0x20 }, { "TAB", 0x09 }, { "ENTER", 0x0D },
        { "ESC", 0x1B }, { "ESCAPE", 0x1B }, { "PAUSE", 0x13 }, { "SCROLLLOCK", 0x91 },
        { "INSERT", 0x2D }, { "DELETE", 0x2E }, { "HOME", 0x24 }, { "END", 0x23 },
        { "PAGEUP", 0x21 }, { "PAGEDOWN", 0x22 },
        { "SHIFT", 0x10 }, { "CTRL", 0x11 }, { "CONTROL", 0x11 }, { "ALT", 0x12 },
        { "LSHIFT", 0xA0 }, { "RSHIFT", 0xA1 }, { "LCTRL", 0xA2 }, { "RCTRL", 0xA3 },
        { "LCONTROL", 0xA2 }, { "RCONTROL", 0xA3 }, { "LALT", 0xA4 }, { "RALT", 0xA5 }
    };

    public static bool TryParse(string text, out int value)
    {
        if (Aliases.TryGetValue(text, out value)) return true;
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value) && value >= 0 && value <= 255;
        if (text.Length == 1)
        {
            char c = char.ToUpperInvariant(text[0]);
            if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')) { value = c; return true; }
        }
        if (text.StartsWith("F", StringComparison.OrdinalIgnoreCase))
        {
            int f;
            if (int.TryParse(text.Substring(1), out f) && f >= 1 && f <= 24) { value = 0x6F + f; return true; }
        }
        value = 0;
        return false;
    }
}

internal static class Ini
{
    public static string Read(string section, string key, string fallback, string path)
    {
        var buffer = new StringBuilder(512);
        GetPrivateProfileString(section, key, fallback, buffer, buffer.Capacity, path);
        return buffer.ToString();
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder result, int size, string filePath);
}

internal static class Audio
{
    public static void SetDefaultCaptureMute(bool muted, ERole role)
    {
        IMMDeviceEnumerator enumerator = null;
        IMMDevice device = null;
        IAudioEndpointVolume volume = null;
        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            Marshal.ThrowExceptionForHR(enumerator.GetDefaultAudioEndpoint(EDataFlow.eCapture, role, out device));
            Guid iid = typeof(IAudioEndpointVolume).GUID;
            object obj;
            Marshal.ThrowExceptionForHR(device.Activate(ref iid, 23, IntPtr.Zero, out obj));
            volume = (IAudioEndpointVolume)obj;
            Guid context = Guid.Empty;
            Marshal.ThrowExceptionForHR(volume.SetMute(muted, ref context));
        }
        finally
        {
            if (volume != null) Marshal.ReleaseComObject(volume);
            if (device != null) Marshal.ReleaseComObject(device);
            if (enumerator != null) Marshal.ReleaseComObject(enumerator);
        }
    }
}

internal enum EDataFlow { eRender, eCapture, eAll }
internal enum ERole { eConsole, eMultimedia, eCommunications }

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
internal class MMDeviceEnumeratorComObject { }

[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
internal interface IMMDeviceEnumerator
{
    int EnumAudioEndpoints(EDataFlow dataFlow, int stateMask, out IntPtr devices);
    int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice device);
}

[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("D666063F-1587-4E43-81F1-B948E807363F")]
internal interface IMMDevice
{
    int Activate(ref Guid iid, int context, IntPtr activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object instance);
}

[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
internal interface IAudioEndpointVolume
{
    int RegisterControlChangeNotify(IntPtr notify);
    int UnregisterControlChangeNotify(IntPtr notify);
    int GetChannelCount(out uint count);
    int SetMasterVolumeLevel(float level, ref Guid context);
    int SetMasterVolumeLevelScalar(float level, ref Guid context);
    int GetMasterVolumeLevel(out float level);
    int GetMasterVolumeLevelScalar(out float level);
    int SetChannelVolumeLevel(uint channel, float level, ref Guid context);
    int SetChannelVolumeLevelScalar(uint channel, float level, ref Guid context);
    int GetChannelVolumeLevel(uint channel, out float level);
    int GetChannelVolumeLevelScalar(uint channel, out float level);
    int SetMute([MarshalAs(UnmanagedType.Bool)] bool muted, ref Guid context);
}
