using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using UD_ChooseYourBodyPlan.Mod;

using XRL.Collections;
using XRL.Rules;
using XRL.World.Anatomy;
using XRL.World.Encounters;

namespace XRL.World.Parts
{
    public class UD_CYBP_Extradimensional_Derived_Ext : IPartExtension<Extradimensional>
    {
        public UD_CYBP_Extradimensional_Derived_Ext()
            : base()
        { }

        public override void Initialize()
        {
            base.Initialize();
            if (ParentPart == null)
                return;

            if (!ParentPart.DimensionName.IsNullOrEmpty()
                && ParentPart.DimensionName != "The Dead Square")
                return;

            if (The.Game?.GetObjectGameState("DimensionManager") is not DimensionManager dimMan)
            {
                ParentPart.WeaponModIndex = 0;
                ParentPart.MissileWeaponModIndex = 0;
                ParentPart.ArmorModIndex = 0;
                ParentPart.ShieldModIndex = 0;
                ParentPart.MiscModIndex = 0;
                ParentPart.Training = null;
                ParentPart.DimensionName = "The Dead Square";
                return;
            }
            int dimIndex = Stat.Random(0, dimMan.ExtraDimensions.Count + dimMan.PsychicFactions.Count - 1);
            if (dimIndex < dimMan.ExtraDimensions.Count)
            {
                var dim = dimMan.ExtraDimensions[dimIndex];
                ParentPart.WeaponModIndex = dim.WeaponIndex;
                ParentPart.MissileWeaponModIndex = dim.MissileWeaponIndex;
                ParentPart.ArmorModIndex = dim.ArmorIndex;
                ParentPart.ShieldModIndex = dim.ShieldIndex;
                ParentPart.MiscModIndex = dim.MiscIndex;
                ParentPart.Training = dim.Training;
                ParentPart.DimensionName = dim.Name.Replace("*DimensionSymbol*", ((char)dim.Symbol).ToString());
                ParentPart.SecretID = dim.SecretID;
            }
            else
            {
                dimIndex -= dimMan.ExtraDimensions.Count;
                var psyFaction = dimMan.PsychicFactions[dimIndex];
                ParentPart.WeaponModIndex = psyFaction.dimensionalWeaponIndex;
                ParentPart.MissileWeaponModIndex = psyFaction.dimensionalMissileWeaponIndex;
                ParentPart.ArmorModIndex = psyFaction.dimensionalArmorIndex;
                ParentPart.ShieldModIndex = psyFaction.dimensionalShieldIndex;
                ParentPart.MiscModIndex = psyFaction.dimensionalMiscIndex;
                ParentPart.Training = psyFaction.dimensionalTraining;
                ParentPart.DimensionName = psyFaction.dimensionName.Replace("*DimensionSymbol*", ((char)psyFaction.dimensionSymbol).ToString());
                ParentPart.SecretID = psyFaction.dimensionSecretID;
            }
        }

        public static ModExtradimensional FromPart(Extradimensional Part)
            => Part != null
            ? new(
                WeaponModIndex: Part.WeaponModIndex,
                MissileWeaponModIndex: Part.MissileWeaponModIndex,
                ArmorModIndex: Part.ArmorModIndex,
                ShieldModIndex: Part.ShieldModIndex,
                MiscModIndex: Part.MiscModIndex,
                Training: Part.Training,
                DimensionName: Part.DimensionName,
                SecretID: Part.SecretID)
            : null
            ;

        public static Extradimensional FromPart(ModExtradimensional Mod)
            => Mod != null
            ? new(
                DimensionName: Mod.DimensionName,
                WeaponModIndex: Mod.WeaponModIndex,
                MissileWeaponModIndex: Mod.MissileWeaponModIndex,
                ArmorModIndex: Mod.ArmorModIndex,
                ShieldModIndex: Mod.ShieldModIndex,
                MiscModIndex: Mod.MiscModIndex,
                Training: Mod.Training,
                SecretID: Mod.SecretID)
            : null
            ;

        public override bool WantEvent(int ID, int cascade)
            => base.WantEvent(ID, cascade)
            || ID == WasDerivedFromEvent.ID
            ;

        public override bool HandleEvent(WasDerivedFromEvent E)
        {
            E.ApplyToEach(delegate (GameObject go)
            {
                go.AddPart(FromPart(ParentPart));
            });
            return base.HandleEvent(E);
        }
    }
}
