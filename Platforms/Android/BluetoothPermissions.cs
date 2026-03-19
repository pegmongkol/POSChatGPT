#if ANDROID
using Microsoft.Maui.ApplicationModel;
using Android;
using Android.OS;

namespace POSChatGPT.Platforms.Android
{
    public class BluetoothConnectPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            Build.VERSION.SdkInt >= BuildVersionCodes.S
                ? new[] { (Manifest.Permission.BluetoothConnect, true) }
                : Array.Empty<(string, bool)>();
    }

    public class BluetoothScanPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            Build.VERSION.SdkInt >= BuildVersionCodes.S
                ? new[] { (Manifest.Permission.BluetoothScan, true) }
                : Array.Empty<(string, bool)>();
    }

}
#endif