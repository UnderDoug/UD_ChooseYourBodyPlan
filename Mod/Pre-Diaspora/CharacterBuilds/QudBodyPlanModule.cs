using XRL;

using XRL.CharacterBuilds;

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
    }
}
