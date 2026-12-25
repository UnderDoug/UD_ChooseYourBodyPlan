using System;
using System.Collections.Generic;
using System.Text;

using ConsoleLib.Console;

using XRL.World;
using XRL.World.Parts;
using XRL.World.Text;

namespace UD_ChooseYourBodyPlan.Mod
{
    public static partial class Extensions
    {
        public static GameObject MakeOrganic(this GameObject player)
        {
            player.RemovePart(nameof(Robot));
            player.RemovePart<MentalShield>();

            player.RemovePart<Metal>();

            player.RemovePart<MaintenanceSystems>();
            player.RequirePart<Springy>();
            player.RequirePart<Stomach>();

            player.GetStat("ElectricResistance").BaseValue = 0;
            player.GetStat("HeatResistance").BaseValue = 0;
            player.GetStat("ColdResistance").BaseValue = 0;

            player.IsOrganic = true;
            player.SetStringProperty("SeveredLimbBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredHeadBlueprint", "GenericHead");
            player.SetStringProperty("SeveredFaceBlueprint", "GenericFace");
            player.SetStringProperty("SeveredArmBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredHandBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredLegBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredFootBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredFeetBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredTailBlueprint", "GenericLimb");
            player.SetStringProperty("SeveredRootsBlueprint", "PlantLimb");
            player.SetStringProperty("SeveredFinBlueprint", "GenericLimb");

            player.SetIntProperty("Bleeds", 1);
            player.SetStringProperty("BleedLiquid", "blood-1000");
            player.SetStringProperty("BleedColor", "&r");
            player.SetStringProperty("BleedPrefix", "&Kbloody");

            var render = player.Render;
            render.ColorString = "&w";
            render.TileColor = "&w";
            if (render.DetailColor == "w")
            {
                render.ColorString = ColorUtility.FindLastForeground(render.TileColor.IsNullOrEmpty() ? render.ColorString : render.TileColor)?.ToString()
                    ?? Crayons.GetRandomColor();
            }

            var displayNameAdjectives = player.RequirePart<DisplayNameAdjectives>();
            displayNameAdjectives.RemoveAdjective(XRL.World.ObjectBuilders.Roboticized.PREFIX_NAME);
            displayNameAdjectives.AddAdjective("{{w|organic}}");

            if (player.TryGetPart(out Description description))
            {
                string roboticPostfixDesc = XRL.World.ObjectBuilders.Roboticized.POSTFIX_DESC;
                string organicPostfixDesc = "There is a soft, persistent gurgling emanating outward.";
                if (description.Short.Contains(roboticPostfixDesc))
                    description._Short = description._Short.Replace(roboticPostfixDesc, organicPostfixDesc);
                else
                    description._Short += $" {organicPostfixDesc}";
            }
            return player;
        }

        public static TextBuilder AppendColored(this TextBuilder TB, string color, string text)
            => TB.Append("{{").Append(color).Append("|")
                .Append(text)
                .Append("}}")
            ;
    }
}
