using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace CodexUsageCard {
    public static class PackageActivation {
        [ComImport, Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C")]
        private class ActivationManager { }

        [ComImport, Guid("2E941141-7F97-4756-BA1D-9DECDE894A3D"),
         InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IApplicationActivationManager {
            [PreserveSig]
            int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)] string appId,
                                    [MarshalAs(UnmanagedType.LPWStr)] string arguments,
                                    uint options, out uint processId);
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int GetPackageFamilyName(IntPtr process, ref uint length, StringBuilder name);

        public static string Family(int processId) {
            using (var process = Process.GetProcessById(processId)) {
                uint length = 0;
                int result = GetPackageFamilyName(process.Handle, ref length, null);
                if (result != 122) throw new Win32Exception(result);
                var name = new StringBuilder((int)length);
                result = GetPackageFamilyName(process.Handle, ref length, name);
                if (result != 0) throw new Win32Exception(result);
                return name.ToString();
            }
        }

        public static uint Launch(string appId, string arguments) {
            var manager = (IApplicationActivationManager)new ActivationManager();
            try {
                uint processId;
                Marshal.ThrowExceptionForHR(manager.ActivateApplication(appId, arguments, 0, out processId));
                return processId;
            } finally {
                Marshal.ReleaseComObject(manager);
            }
        }
    }
}
