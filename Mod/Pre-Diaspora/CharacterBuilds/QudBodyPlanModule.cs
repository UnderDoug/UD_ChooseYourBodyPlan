using System;

using XRL;

using XRL.CharacterBuilds;
using XRL.Rules;
using XRL.World;

namespace UD_ChooseYourBodyPlan.Mod.CharacterBuilds
{
    public partial class QudBodyPlanModule : QudEmbarkBuilderModule<QudBodyPlanModuleData>
    {
        public bool CheckShouldBeEnabled()
            => GenotypeModuleData?.Entry != null
            && SubtypeModuleData?.Entry != null
            && !BodyPlanChoices.IsNullOrEmpty()
            && BodyPlanChoices.Count > 1
            ;

        public string GetDefaultTile()
            => SubtypeModuleData?.Entry?.Tile
            ?? GenotypeModuleData?.Entry?.Tile
            ;

        public void SetStaticEmbarkFields()
        {
            if (GenotypeModuleData?.Entry is GenotypeEntry genotypeEntry)
            {
                Utils.EmbarkingGenoSubtypeRender.SetFromGenotype(genotypeEntry);
                Utils.EmbarkingGenotypeBody = genotypeEntry.BodyObject;
            }

            if (SubtypeModuleData?.Entry is SubtypeEntry subtypeEntry)
            {
                Utils.EmbarkingGenoSubtypeRender.SetFromSubtype(subtypeEntry);
                Utils.EmbarkingSubtypeBody = subtypeEntry.BodyObject;
            }
        }

        public static void ProcessGamePartBlueprint(GameObject Player, GamePartBlueprint PartBlueprint)
        {
            if (PartBlueprint?.T == null)
            {
                Utils.Error($"Unknown part {PartBlueprint?.Name ?? "MISSING_GAME_PART_BLUEPRINT"}!");
                return;
            }
            if (PartBlueprint.ChanceOneIn == 1
                || Stat.Random(1, PartBlueprint.ChanceOneIn) == 1)
            {
                var partInstance = PartBlueprint.Reflector?.GetInstance()
                    ?? (Activator.CreateInstance(PartBlueprint.T) as IPart);

                partInstance.ParentObject = Player;

                PartBlueprint.InitializePartInstance(partInstance);
                Player.AddPart(partInstance, Creation: true);

                if (PartBlueprint.TryGetParameter("Builder", out string builderName)
                    && ModManager.ResolveType("XRL.World.PartBuilders", builderName) is Type builderType
                    && Activator.CreateInstance(builderType) is IPartBuilder builder)
                    builder.BuildPart(partInstance);
            }
        }
    }
}
