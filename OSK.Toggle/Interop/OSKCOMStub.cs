using System.Diagnostics;
using System.Runtime.InteropServices;
using OpenTabletDriver.Plugin;
using OSK.Toggle.Native.Windows;

namespace OSK.Toggle.Interop;

public class OSKCOMStub : IDisposable
{
    public const string GROUP = "OSKCOMStub";

    private Process? _oskProcess;
    private UIHostNoLaunch? _uiHost;
    private ITipInvocation? _tipInvocation;

    #region Initialization

    public OSKCOMStub()
    {
        InitializeCOMObjects();
    }

    private bool InitializeCOMObjects()
    {
        if (_oskProcess == null || _oskProcess.HasExited)
        {
            ReleaseCOMObjects();

            _oskProcess = StartCOMServer();
        }

        if (_oskProcess == null)
        {
            Log.Write(GROUP, "Failed to start or find an existing instance of a COM Server for the OSK (On Screen Keyboard).", LogLevel.Error);
            return false;
        }

        if (_uiHost == null || _tipInvocation == null)
        {
            try
            {
                _uiHost = new UIHostNoLaunch();
                _tipInvocation = (ITipInvocation)_uiHost;
            }
            catch (Exception ex)
            {
                Log.Write(GROUP, 
                    $"Failed to initialize COM objects for the OSK (On Screen Keyboard):\n\n"+
                    $"{ex.Message}", LogLevel.Error);

                return false;
            }
        }

        return true;
    }

    #endregion

    public void Toggle()
    {
        try
        {
            if (InitializeCOMObjects())
                _tipInvocation?.Toggle(NativeMethods.GetDesktopWindow());
        }
        catch (Exception ex)
        {
            Log.Write(
                GROUP, 
                "An exception occured while attempting to toggle the On Screen Keyboard :\n\n" +
                ex.Message
            );
        }
    }

    #region COM Stuff

    private static Process? StartCOMServer()
    {
        try
        {
            var processes = Process.GetProcessesByName("TabTip");

            if (processes.Length == 0)
                return Process.Start("TabTip.exe");
            else if (processes.Length == 1)
                return processes[0];
            else
            {
                Log.Write(GROUP, 
                    "Multiple COM Server detected for the OSK (On Screen Keyboard).\n" +
                    "Returning the first instance and hopefully nothing explodes.");
                return processes[0];
            }
        }
        catch (Exception)
        {
            return null;
        }
    }

    #endregion

    #region Disposal

    public void Dispose()
    {
        ReleaseCOMObjects();
        GC.SuppressFinalize(this);
    }

    private void ReleaseCOMObjects()
    {
        if (_uiHost != null && OperatingSystem.IsWindowsVersionAtLeast(10))
            Marshal.ReleaseComObject(_uiHost);

        _uiHost = null;
        _tipInvocation = null;
    }

    #endregion
}