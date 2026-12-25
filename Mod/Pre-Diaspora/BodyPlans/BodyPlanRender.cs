using ConsoleLib.Console;

using XRL;

namespace UD_ChooseYourBodyPlan.Mod
{
    public partial class BodyPlanRender : Renderable, ILoadFromDataBucket<BodyPlanRender>
    {
        public BodyPlanRender SetFromGenotype(GenotypeEntry Entry)
        {
            Tile = Entry.Tile;
            RenderString = "@";
            ColorString = $"&Y^{Entry.DetailColor}";
            TileColor = "&Y";
            DetailColor = Entry?.DetailColor?[0] ?? 'y';
            HFlip = true;
            return this;
        }

        public BodyPlanRender SetFromSubtype(SubtypeEntry Entry)
        {
            Tile = Entry.Tile;
            RenderString = "@";
            ColorString = $"&Y^{Entry.DetailColor}";
            TileColor = "&Y";
            DetailColor = Entry?.DetailColor?[0] ?? 'y';
            HFlip = true;
            return this;
        }
    }
}
