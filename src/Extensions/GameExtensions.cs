using System.Collections.Generic;
using System.Threading.Tasks;
using Touhou.Compat.Tool.Games;
using Touhou.Compat.Tool.Patches;
using Touhou.Compat.Tool.Patches.Metadata;

namespace Touhou.Compat.Tool.Extensions;

static class GameExtensions
{
    extension(Game @this)
    {
        internal List<Patch> Patches
        {
            get
            {
                List<Patch> patches = [];

                if (Neopatch._.Supports(@this))
                    patches.Add(Neopatch._);

                if (OpenInputLagPatch._.Supports(@this))
                    patches.Add(OpenInputLagPatch._);

                if (TouhouBorderlessPatch._.Supports(@this))
                    patches.Add(TouhouBorderlessPatch._);

                return patches;
            }
        }

        internal async Task InstallAsync(Patch patch)
        {
            await @this.UninstallAsync();
            await patch.InstallAsync(@this);
        }

        internal Task UninstallAsync()
        {
            return Patch.UninstallAsync(@this);
        }
    }
}