using OpenTabletDriver.Plugin;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OSK.Toggle.Interop;

namespace OSK.Toggle;

[PluginName("On Screen Keyboard Toggle"), SupportedPlatform(PluginPlatform.Windows)]
public class OSKToggleBinding : IStateBinding, IDisposable
{
    private static readonly OSKCOMStub _stub = new();

    public void Press(TabletReference tablet, IDeviceReport report)
        => _stub.Toggle();

    public void Release(TabletReference tablet, IDeviceReport report) { }

    public void Dispose()
    {
        _stub.Dispose();
        GC.SuppressFinalize(this);
    }   
}
