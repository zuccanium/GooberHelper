using System.Reflection;
using Celeste.Mod.GooberHelper.Attributes;
using Celeste.Mod.GooberHelper.Attributes.Hooks;
using Celeste.Mod.Helpers;
using MonoMod.Cil;

namespace Celeste.Mod.GooberHelper.Options.Physics.Jumping {
    [GooberHelperOption]
    public class KeepDashAttackOnJump : AbstractOption {
        private static readonly FieldInfo f_Player_dashAttackTimer = typeof(Player)
            .GetField("dashAttackTimer", BindingFlags.NonPublic | BindingFlags.Instance);
        
        [ILHook(typeof(Player), "Jump")]
        [ILHook(typeof(Player), "SuperJump")]
        [ILHook(typeof(Player), "WallJump")]
        [ILHook(typeof(Player), "SuperWallJump")]
        private static void keepDashAttack(ILContext il) {
            var cursor = new ILCursor(il);

            if(cursor.TryGotoNextBestFit(MoveType.Before,
                instr => instr.MatchLdarg0(),
                instr => instr.MatchLdcR4(0),
                instr => instr.MatchStfld(f_Player_dashAttackTimer))
            ) {
                cursor.TryGotoNext(MoveType.Before, instr => instr.MatchStfld(f_Player_dashAttackTimer));
                cursor.EmitLdarg0();
                cursor.EmitDelegate(overrideDashAttack);
            }
        }

        private static float overrideDashAttack(float orig, Player player)
            => GetOptionBool(Option.KeepDashAttackOnJump)
                ? player.dashAttackTimer
                : orig;
    }
}