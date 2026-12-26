using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using UD_ChooseYourBodyPlan.Mod;

using XRL.Collections;
using XRL.World.Anatomy;

namespace XRL.World.Parts
{
    public class UD_CYBP_Extradimensional_Derived_Ext : IPartExtension<Extradimensional>
    {
        public UD_CYBP_Extradimensional_Derived_Ext()
            : base()
        { }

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
