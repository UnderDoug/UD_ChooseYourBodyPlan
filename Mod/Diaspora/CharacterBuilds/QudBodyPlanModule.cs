using System;
using System.Linq;

using XRL;
using XRL.CharacterBuilds;
using XRL.CharacterBuilds.Qud;
using XRL.Formatting;
using XRL.Reflection;
using XRL.Rules;
using XRL.World;

namespace UD_ChooseYourBodyPlan.Mod.CharacterBuilds
{
    public partial class QudBodyPlanModule : QudEmbarkBuilderModule<QudBodyPlanModuleData>
    {
        public QudGenotypeCategoryModuleData GenotypeModuleCategoryData => builder?.GetModule<QudGenotypeCategoryModule>()?.data;

        public bool CheckShouldBeEnabled()
            => (GenotypeModuleData?.Entry != null
                || GenotypeModuleCategoryData?.Entry != null)
            && SubtypeModuleData?.Entry != null
            && !BodyPlanChoices.IsNullOrEmpty()
            && BodyPlanChoices.Count > 1
            ;

        public string GetDefaultTile()
        {
            if (builder?.GetModule<QudGenotypeModule>() is not QudGenotypeModule GenotypeModule)
                return null;

            if (builder?.GetModule<QudSubtypeModule>() is not QudSubtypeModule SubtypeModule)
            {
                if (GenotypeModule?.data?.Entry is GenotypeEntry genotypeEntry)
                    return genotypeEntry.Icon?.Tile;
            }
            else
            if (SubtypeModule.data?.Entry is SubtypeEntry subtypeEntry)
                return SubtypeModule.Overrides?.GetValue(subtypeEntry)?.Icon?.Tile
                    ?? subtypeEntry.Icon?.Tile
                    ;

            return GenotypeModule.data?.Entry?.Icon?.Tile;
        }

        public void SetStaticEmbarkFields()
        {
            Utils.EmbarkingGenoSubtypeRender.SetFromGenoSubtype(builder?.GetModule<QudGenotypeModule>(), builder?.GetModule<QudSubtypeModule>());

            if (GenotypeModuleData?.Entry is GenotypeEntry genotypeEntry)
                Utils.EmbarkingGenotypeBody = genotypeEntry.BodyObject;

            if (SubtypeModuleData?.Entry is SubtypeEntry subtypeEntry)
                Utils.EmbarkingSubtypeBody = subtypeEntry.BodyObject;
        }

        public static void ProcessGamePartBlueprint(GameObject Player, GamePartBlueprint PartBlueprint)
        {
            if (PartBlueprint.T == null)
            {
                Utils.Error($"Unknown part {PartBlueprint.Name}!");
                return;
            }
            if (PartBlueprint.ChanceOneIn == 1
                || Stat.Random(1, PartBlueprint.ChanceOneIn) == 1)
            {
                var partInstance = GamePartBlueprint.PartReflectionCache.CacheByType.GetValue(PartBlueprint.T)?.GetInstance()
                    ?? (Activator.CreateInstance(PartBlueprint.T) as IPart);

                partInstance.ParentObject = Player;
                PartBlueprint.InitializePartInstance(partInstance);
                Player.AddPart(partInstance, Creation: true);
            }
        }
    }
}
