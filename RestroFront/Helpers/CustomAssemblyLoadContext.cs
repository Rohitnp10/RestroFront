using System.Reflection;
using System.Runtime.Loader;

namespace RestroFront.Helpers
{
    /// <summary>
    /// Loads the native libwkhtmltox.dll/.so that DinkToPdf needs at runtime.
    /// This is boilerplate straight from the DinkToPdf docs - required because
    /// .NET Core doesn't auto-resolve native (non-managed) libraries the way
    /// .NET Framework did.
    /// </summary>
    public class CustomAssemblyLoadContext : AssemblyLoadContext
    {
        public IntPtr LoadUnmanagedLibrary(string absolutePath)
        {
            return LoadUnmanagedDll(absolutePath);
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            return LoadUnmanagedDllFromPath(unmanagedDllName);
        }

        protected override Assembly? Load(AssemblyName assemblyName) => null;
    }
}
