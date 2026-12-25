using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using XRL;
using XRL.Collections;
using XRL.Rules;
using XRL.UI.Framework;
using XRL.World;
using XRL.World.Anatomy;
using XRL.World.Parts;

using Event = XRL.World.Event;

using UD_ChooseYourBodyPlan.Mod.CharacterBuilds.UI;
using UD_ChooseYourBodyPlan.Mod.TextHelpers;
using UD_ChooseYourBodyPlan.Mod.Logging;

using static UD_ChooseYourBodyPlan.Mod.BodyPlanEntry;
using XRL.World.Text;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace UD_ChooseYourBodyPlan.Mod
{
    [HasVariableReplacer]
    public partial class BodyPlan : IDisposable
    {
        public string GetLimbTreeForReplacer(
            char RootMarker = Const.RTRNG,
            bool IncludeEmptyLines = true,
            bool ShowHasDefaultEquipment = false
            )
        {
            string empty = "";
            var tB = TextBuilder.Get();
            if (GetBodyLimbTreeLines(out bool hasDefaultEquipment, RootMarker) is IEnumerable<string> bodyLimbTree)
            {
                if (!bodyLimbTree.IsNullOrEmpty())
                {
                    foreach (var limbTreeBranch in bodyLimbTree)
                    {
                        if (!tB.IsNullOrEmpty())
                            tB.AppendLine();
                        tB.Append(limbTreeBranch.ToString());
                    }
                }
                else
                    tB.Append("{{R|" + RootMarker + "}} {{W|Something's gone wrong!}}");

                if (IncludeEmptyLines
                    && ShowHasDefaultEquipment)
                    tB.AppendLine().Append(empty);

                if (ShowHasDefaultEquipment
                    && hasDefaultEquipment)
                {
                    tB.AppendLine().Append("{{w|Has natural equipment}}");
                    if (IncludeEmptyLines)
                        tB.AppendLine().Append(empty); 
                }
            }
            return tB.ToString();
        }

        [VariableReplacer(new string[] { "limbTree" }, Capitalization = false)]
        public static void LimbTree(
            VariableContext Context,
            BodyPlan BodyPlan,
            char RootMarker = Const.RTRNG,
            bool IncludeEmptyLines = true,
            bool ShowHasDefaultEquipment = false
            )
            => Context.Value.Append(BodyPlan.GetLimbTreeForReplacer(RootMarker, IncludeEmptyLines, ShowHasDefaultEquipment))
            ;

        [VariableReplacer(new string[] { "limbTree" }, Capitalization = false)]
        public static void LimbTree(
            VariableContext Context,
            BodyPlanEntry BodyPlan,
            char RootMarker = Const.RTRNG,
            bool IncludeEmptyLines = true,
            bool ShowHasDefaultEquipment = false
            )
            => Context.Value.Append(BodyPlan.GetBodyPlan().GetLimbTreeForReplacer(RootMarker, IncludeEmptyLines, ShowHasDefaultEquipment))
            ;
    }
}
