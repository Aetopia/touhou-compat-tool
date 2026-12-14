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
        internal async Task<List<Patch>> PatchesAsync()
        {
            var neopatch = Neopatch._.SupportsAsync(@this);
            var olip = OpenInputLagPatch._.SupportsAsync(@this);
            var thbp = TouhouBorderlessPatch._.SupportsAsync(@this);

            List<Patch> patches = [];
            await Task.WhenAll(neopatch, olip, thbp);

            if (await neopatch) patches.Add(Neopatch._);
            if (await olip) patches.Add(OpenInputLagPatch._);
            if (await thbp) patches.Add(TouhouBorderlessPatch._);

            return patches;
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