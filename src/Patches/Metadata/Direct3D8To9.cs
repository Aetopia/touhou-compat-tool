using System.IO;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Extensions;
using Touhou.Compat.Tool.Games;
using Windows.Win32.System.Diagnostics.Debug;
using Windows.Win32.System.SystemServices;
using static System.IO.Path;
using static System.StringComparison;
using static Windows.Win32.PInvoke;
using static Windows.Win32.System.Diagnostics.Debug.IMAGE_DIRECTORY_ENTRY;
using static Windows.Win32.System.LibraryLoader.LOAD_LIBRARY_FLAGS;

namespace Touhou.Compat.Tool.Patches.Metadata;

sealed class Direct3D8To9 : Patch<Direct3D8To9, Games.All>
{
    public override string ToString() => "Direct3D8to9";
    private protected override string Uri => "https://github.com/crosire/d3d8to9/releases/latest/download/d3d8.dll";

    private protected override Task OnInstallAsync(Game game)
    {
        var path = Combine(game.Folder, "d3d8.dll");
        return File.WriteAllBytesAsync(path, Bytes);
    }

    private protected unsafe override async Task<bool> OnSupportsAsync(Game game)
    {
        fixed (char* file = game.File)
        {
            if (LoadLibraryEx(file, new(), DONT_RESOLVE_DLL_REFERENCES) is not { IsNull: false } module)
                return false;

            try
            {
                var dos = (IMAGE_DOS_HEADER*)(void*)module;
                var nt = (IMAGE_NT_HEADERS32*)((nint)module + dos->e_lfanew);

                var directory = &nt->OptionalHeader.DataDirectory._0;
                var entry = directory[(int)IMAGE_DIRECTORY_ENTRY_IMPORT];

                if (entry.VirtualAddress == 0) return false;
                var import = (IMAGE_IMPORT_DESCRIPTOR*)((nint)module + entry.VirtualAddress);

                for (; import->Name != 0; import++)
                {
                    string name = new((sbyte*)(nint)module + import->Name);
                    if (name.Equals("d3d8.dll", OrdinalIgnoreCase)) return true;
                }
            }
            finally { FreeLibrary(module); }
        }
        return false;
    }
}