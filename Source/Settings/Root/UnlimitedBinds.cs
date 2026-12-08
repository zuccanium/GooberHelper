using System;
using System.Collections.Generic;
using System.Reflection;
using Celeste.Mod.GooberHelper.Attributes;
using Celeste.Mod.GooberHelper.Attributes.Hooks;
using MonoMod.Cil;

namespace Celeste.Mod.GooberHelper.Settings.Root {
    /// <summary>
    /// uncaps the default bind limit of 8.
    /// </summary>
    [GooberHelperSetting]
    public class UnlimitedBinds : AbstractToggle {
        public const int ArbitrarilyLargeAmount = int.MaxValue;
        
        // i hate hardcoding this but ¯\_(ツ)_/¯
        // only used for resetting the max back to 
        public const int DefaultMaxBindings = 8;

        public const float MaxWidth = 900f;

        // local to Render
        private static float cachedWidth;
        private static int currentLine;
        
        // local to RightWidth
        private static float currentRowWidth;
        private static float wrappedWidth;
        
        // used by both
        private static List<float> lineWidths;
        
        // only used to be changed by goober
        // see the comment on updateBindCount
        private static readonly FieldInfo f_Input_MaxBindings
            = typeof(Input)
                .GetField(nameof(Input.MaxBindings))!;
        
        public override void OnValueChange(bool value) {
            base.OnValueChange(value);
            
            updateBindCount();
        }

        // i know this sucks
        // but
        // something something jit optimization that explodes
        // i think it could be removed in everest in favor of just overriding the value with int.MaxValue or something
        private static void updateBindCount()
            => f_Input_MaxBindings
                .SetValue(
                    null,
                    GooberHelperModule.Settings.UnlimitedBinds
                        ? ArbitrarilyLargeAmount
                        : DefaultMaxBindings
                );

        [OnHook]
        private static void patch_Input_Initialize(On.Celeste.Input.orig_Initialize orig) {
            orig();
            
            updateBindCount();
        }

        [OnHook]
        private static float patch_TextMenu_Setting_Height(On.Celeste.TextMenu.Setting.orig_Height orig, TextMenu.Setting self) {
            // compute wrapping information
            self.RightWidth();
            
            return orig(self) * (lineWidths.Count);
        }

        [ILHook]
        private static void patch_TextMenu_Setting_Render(ILContext il) {
            var cursor = new ILCursor(il);

            cursor.EmitLdarg0();
            cursor.EmitDelegate(resetStaticVariables);
            
            // one for the texture rendering branch
            // one for the string rendering branch
            // both just match Vector2 constructors with a 0.0 y component
            // which is conveniently the target
            for(var i = 0; i < 2; i++) {
                if(cursor.TryGotoNext(MoveType.After,
                    instr => instr.MatchLdcR4(0),
                    instr => instr.MatchNewobj<Vector2>()
                )) {
                    cursor.EmitDelegate(overrideOffsetVector);
                }
            }

            cursor.Index = 0;

            // hook util not emitted as a delegate
            // loc3 is num1 which
            // - gets initialized to this.RightWidth() before the loop
            // - has the item width subtracted from it each iteration
            void emitUpdateOffset() {
                cursor.EmitLdloc3();
                cursor.EmitLdarg0();
                cursor.EmitDelegate(updateOffset);
                cursor.EmitStloc3();
            }

            // after MTexture mtexture = obj as MTexture;
            if(cursor.TryGotoNext(MoveType.After, instr => instr.MatchStloc(6))) {
                cursor.EmitLdloc(6);
                cursor.EmitDelegate(getTextureWidth);
                emitUpdateOffset();
            }
            
            // after the measurement of the text
            if(cursor.TryGotoNext(MoveType.After, instr => instr.MatchStloc(7))) {
                cursor.EmitLdloc(7);
                emitUpdateOffset();
            }

            return;

            static void resetStaticVariables(TextMenu.Setting self) {
                // remember that calling RightWidth also calculates the shared static lineWidths field
                cachedWidth = self.RightWidth();
                currentLine = 0;
            }

            static float getTextureWidth(MTexture texture)
                => texture.Width;

            static float updateOffset(float itemWidth, float offset, TextMenu.Setting self) {
                // overflow happened
                // should be < 0 and not <= 0 because yeah
                // im trying to be really verbose with these comments 😭
                if(GooberHelperModule.Settings.UnlimitedBinds && offset - itemWidth < 0) {
                    // remember that its initialized to this.RightWidth() before the loop
                    // cachedWidth is just a cached version of that
                    // unless someone is emitting a delegate to override that initial assignment, this should be fine?
                    offset = cachedWidth;
                    
                    currentLine++;
                }

                return offset;
            }

            static Vector2 overrideOffsetVector(Vector2 orig) {
                if (GooberHelperModule.Settings.UnlimitedBinds) {
                    // this measures the "indent" (?) on the left of the line
                    // since the offset thing starts at the left, this offsets it and switches to right alignment 
                    orig.X += cachedWidth - lineWidths[currentLine];
                    
                    // idk how to explain this one elegantly
                    // yea
                    orig.Y = (currentLine - (lineWidths.Count - 1) * 0.5f) * ActiveFont.LineHeight;
                }
                
                return orig;
            }
        }

        [ILHook]
        private static void patch_TextMenu_Setting_RightWidth(ILContext il) {
            // this here hook makes RightWidth account for wrapping
            // and it also outputs line width data into the static lineWidths field
            
            var cursor = new ILCursor(il);

            cursor.EmitDelegate(resetStaticVariables);

            for(var i = 0; i < 2; i++) {
                // theres a bunch of "num += [something]"s
                // get go before the num += and yoink the [something]s
                if(cursor.TryGotoNext(MoveType.AfterLabel,
                    instr => instr.MatchAdd(),
                    instr => instr.MatchStloc0()
                )) {
                    cursor.EmitDelegate(interceptWidth);
                    cursor.Index += 2;
                }
            }

            // replace the return value with the best width
            if(cursor.TryGotoNext(MoveType.Before, instr => instr.MatchRet())) {
                cursor.EmitDelegate(overrideReturn);
            }

            return;

            static void resetStaticVariables() {
                currentRowWidth = wrappedWidth = 0;
                lineWidths = [];
            }
            
            static float interceptWidth(float orig) {
                if(GooberHelperModule.Settings.UnlimitedBinds) {
                    // overflow happened
                    if(currentRowWidth + orig > MaxWidth) {
                        wrappedWidth = Math.Max(wrappedWidth, currentRowWidth);
                        lineWidths.Add(currentRowWidth);
                        currentRowWidth = 0;
                    }

                    currentRowWidth += orig;
                }

                return orig;
            }

            static float overrideReturn(float orig) {
                if(!GooberHelperModule.Settings.UnlimitedBinds)
                    return orig;
                
                // this isnt Entirely necessary but it avoids handling the exception case
                lineWidths.Add(currentRowWidth);

                return Math.Max(wrappedWidth, currentRowWidth);
            }
        }
    }
}