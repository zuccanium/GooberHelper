using System.Reflection;
using Celeste.Mod.GooberHelper.Attributes;
using Celeste.Mod.GooberHelper.Attributes.Hooks;
using Celeste.Mod.GooberHelper.Helpers;
using Celeste.Mod.Helpers;
using MonoMod.Cil;

namespace Celeste.Mod.GooberHelper.Options.Physics.Moving {
    [GooberHelperOption]
    public class SwapMovementOrder : AbstractOption {
        private static readonly FieldInfo f_Player_Speed = typeof(Player)
            .GetField("Speed");
        
        private static MethodInfo f_Actor_MoveH = typeof(Actor)
            .GetMethod("MoveH");
        
        private static MethodInfo f_Actor_MoveV = typeof(Actor)
            .GetMethod("MoveV");

        private static bool cachedShouldBranch;
        
        [ILHook]
        private static void patch_Player_Update(ILContext il) {
            var cursor = new ILCursor(il);
            var afterMoveHLabel = cursor.DefineLabel();
            var beforeMoveHLabel = cursor.DefineLabel();
            var afterMoveVLabel = cursor.DefineLabel();
            var beforeMoveVLabel = cursor.DefineLabel();
            
            HookHelper.Begin(cursor, "allowing swapped movement order");
            
            HookHelper.Move($"going after {nameof(Actor.MoveH)}", () => {
                cursor.GotoNextBestFit(MoveType.After,
                    instr => instr.MatchCallOrCallvirt(f_Actor_MoveH),
                    instr => instr.MatchPop()
                );
            });

            HookHelper.Do(() => {
                cursor.MarkLabel(afterMoveHLabel);
            });

            HookHelper.Move($"going before {nameof(Actor.MoveH)}", () => {
                cursor.GotoPrevBestFit(MoveType.AfterLabel,
                    instr => instr.MatchLdarg0(),
                    instr => instr.MatchLdarg0(),
                    instr => instr.MatchLdflda(f_Player_Speed)
                );
            });

            HookHelper.Do(() => {
                cursor.MarkLabel(beforeMoveHLabel);
            });
            
            HookHelper.Move($"going after {nameof(Actor.MoveV)}", () => {
                cursor.GotoNextBestFit(MoveType.After,
                    instr => instr.MatchCallOrCallvirt(f_Actor_MoveV),
                    instr => instr.MatchPop()
                );
            });

            HookHelper.Do(() => {
                cursor.MarkLabel(afterMoveVLabel);
            });

            HookHelper.Move($"going before {nameof(Actor.MoveV)}", () => {
                cursor.GotoPrevBestFit(MoveType.AfterLabel,
                    instr => instr.MatchLdarg0(),
                    instr => instr.MatchLdarg0(),
                    instr => instr.MatchLdflda(f_Player_Speed)
                );
            });

            HookHelper.Do(() => {
                cursor.MarkLabel(beforeMoveVLabel);
            });
            
            HookHelper.End();

            // actually create the hooks
            // process is shown below:
            // + [load condition]
            // + br.true beforeMoveVLabel
            // beforeMoveHLabel:
            // ...
            // MoveH:
            // afterMoveHLabel: <-- this one only exists so the il cursor can jump to it; there is no br.true to it
            // + [load condition]
            // + br.true afterMoveVLabel
            // ...
            // beforeMoveVLabel:
            // ...
            // MoveV
            // + [load condition]
            // + br.true beforeMoveHLabel
            // afterMoveVLabel:
            
            cursor.GotoLabel(beforeMoveHLabel, MoveType.Before);
            cursor.EmitDelegate(shouldBranchAndCache);
            cursor.EmitBrtrue(beforeMoveVLabel);
            
            cursor.GotoLabel(afterMoveVLabel, MoveType.Before);
            cursor.EmitDelegate(shouldBranch);
            cursor.EmitBrtrue(beforeMoveHLabel);
            
            cursor.GotoLabel(afterMoveHLabel, MoveType.Before);
            cursor.EmitDelegate(shouldBranch);
            cursor.EmitBrtrue(afterMoveVLabel);
        }

        private static bool shouldBranchAndCache()
            => cachedShouldBranch = GetOptionBool(Option.SwapMovementOrder);

        private static bool shouldBranch()
            => cachedShouldBranch;
    }
}