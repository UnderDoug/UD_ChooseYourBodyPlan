using System.Linq;

using ConsoleLib.Console;

using XRL;
using XRL.CharacterBuilds.Qud;

namespace UD_ChooseYourBodyPlan.Mod
{
    public partial class BodyPlanRender : Renderable, ILoadFromDataBucket<BodyPlanRender>
    {
        public BodyPlanRender SetFromGenotype(GenotypeEntry Entry)
        {
            if (Entry != null)
                Copy(Entry.Icon);
            RenderString = "@";
            HFlip = true;
            return this;
        }

        public BodyPlanRender SetFromSubtype(SubtypeEntry Entry)
        {
            if (Entry != null)
                Copy(Entry.Icon);
            RenderString = "@";
            HFlip = true;
            return this;
        }

        public BodyPlanRender SetFromGenoSubtype(QudGenotypeModule GenotypeModule, QudSubtypeModule SubtypeModule)
        {
            if (SubtypeModule == null)
            {
                if (GenotypeModule?.data?.Entry is GenotypeEntry genotypeEntry)
                    Copy(genotypeEntry.Icon);
            }
            else
            if (SubtypeModule?.data?.Entry is SubtypeEntry subtypeEntry)
            {
                if (SubtypeModule.Overrides.GetValue(subtypeEntry) is SubtypeEntry subtypeOverride)
                    Copy(subtypeOverride.Icon);
                else
                    Copy(subtypeEntry.Icon);
            }
            else
            if (GenotypeModule?.data?.Entry is GenotypeEntry genotypeEntry)
                Copy(genotypeEntry.Icon);

            RenderString = "@";
            HFlip = true;
            return this;
        }
    }
}
