using System;
using System.Globalization;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;

namespace KillStreak;

public sealed class KillStreakClientSystem : ModSystem
{
    public const string ComposerKey = "killstreak-ksr-ui";
    private const string DynamicTextKey = "ksr-bloodtext";
    private const int ClipW = 400;
    private const int ClipH = 200;
    private const int YUnder = 24;
    private const int PanelGap = 8;

    private ICoreClientAPI? capi;
    private GuiDialogCharacterBase? charDlg;
    private long tick;
    private string lastSig = "";

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    public override void StartClientSide(ICoreClientAPI api)
    {
        capi = api;
        api.RegisterEntityBehaviorClass(KillStreakConstants.BehaviorPropertyName, typeof(KillStreakTargetBehavior));
        tick = api.Event.RegisterGameTickListener(OnClientTick, 200, 0);
    }

    public override void Dispose()
    {
        if (capi is not null)
        {
            capi.Event.UnregisterGameTickListener(tick);
        }

        Detach();
    }

    private void OnClientTick(float _dt)
    {
        if (capi is null)
        {
            return;
        }

        if (charDlg is not null)
        {
            if (!IsDialogStill(charDlg))
            {
                Detach();
            }
            else if (HasOurs() && charDlg?.Composers is { } c && c[ComposerKey] is not null)
            {
                string t = BuildPanelString();
                if (t != lastSig)
                {
                    lastSig = t;
                    if (c[ComposerKey] is GuiComposer co && co.GetDynamicText(DynamicTextKey) is { } d)
                    {
                        d.SetNewText(t, false, true, false);
                    }
                }
            }

            return;
        }

        for (int i = 0; i < capi.Gui.LoadedGuis.Count; i++)
        {
            if (capi.Gui.LoadedGuis[i] is not GuiDialogCharacterBase found)
            {
                continue;
            }

            charDlg = found;
            charDlg.ComposeExtraGuis += OnCompose;
            charDlg.OnClosed += OnClose;
            return;
        }
    }

    private bool IsDialogStill(GuiDialogCharacterBase d)
    {
        if (capi is null)
        {
            return false;
        }

        for (int i = 0; i < capi.Gui.LoadedGuis.Count; i++)
        {
            if (ReferenceEquals(capi.Gui.LoadedGuis[i], d))
            {
                return true;
            }
        }

        return false;
    }

    private void OnClose()
    {
        lastSig = "";
        Detach();
    }

    private void Detach()
    {
        if (charDlg is not null)
        {
            charDlg.ComposeExtraGuis -= OnCompose;
            charDlg.OnClosed -= OnClose;
        }

        charDlg = null;
    }

    private bool HasOurs()
    {
        if (charDlg?.Composers is not { } c)
        {
            return false;
        }

        try
        {
            return c[ComposerKey] is not null;
        }
        catch
        {
            return false;
        }
    }

    private void OnCompose()
    {
        if (capi is null || charDlg is null)
        {
            return;
        }

        var composers = charDlg.Composers;
        if (composers is null || composers["playercharacter"] is null)
        {
            return;
        }

        lastSig = BuildPanelString();

        ElementBounds left = composers["playercharacter"]!.Bounds;
        double g = RuntimeEnv.GUIScale;
        double offsetY = (left.OuterHeight / g) + 4;
        if (composers[FullStatsComposerKey] is GuiComposer fsg)
        {
            ElementBounds fbs = fsg.Bounds;
            offsetY = (fbs.renderY - left.renderY + fbs.OuterHeight) / g + PanelGap;
        }
        else
        {
            try
            {
                if (composers["environment"] is { Bounds: { } ebs })
                {
                    offsetY = (ebs.renderY - left.renderY + ebs.OuterHeight) / g + PanelGap;
                }
            }
            catch
            {
                // environment composer not present
            }
        }

        CairoFont font = CairoFont.WhiteSmallText().WithLineHeightMultiplier(1.2);
        ElementBounds textBounds = ElementBounds.Fixed(0, YUnder, ClipW, ClipH);
        ElementBounds bg = ElementBounds.Fill.WithFixedPadding(GuiStyle.ElementToDialogPadding);
        bg.BothSizing = ElementSizing.FitToChildren;
        textBounds = textBounds.WithParent(bg);
        _ = bg.WithChildren(textBounds);

        ElementBounds dialog = ElementStdBounds.AutosizedMainDialog
            .WithAlignment(EnumDialogArea.None)
            .WithFixedPosition(
                left.renderX / RuntimeEnv.GUIScale,
                left.renderY / RuntimeEnv.GUIScale + offsetY);

        GuiComposer co = capi.Gui
            .CreateCompo(ComposerKey, dialog)
            .AddShadedDialogBG(bg, true, 0, 0.5f)
            .AddDialogTitleBar(KillStreakFlavor.Title, () => charDlg?.TryClose())
            .BeginChildElements(bg)
            .AddDynamicText(lastSig, font, textBounds, DynamicTextKey)
            .EndChildElements()
            .Compose();

        composers[ComposerKey] = co;
    }

    private const string FullStatsComposerKey = "fullstatgui-panel";

    private string BuildPanelString()
    {
        if (capi?.World?.Player?.Entity is not Entity e)
        {
            return "No local player; streak data unavailable.";
        }

        int tier = StreakService.GetStreakTier(e);
        double end = StreakService.GetStreakEndMs(e);
        double now = capi.World.ElapsedMilliseconds;
        if (tier < 1)
        {
            return "Streak: none.\n\nBloodlust: while the streak is active, you gain +5% walk and sprint speed, +5% more per tier, on top of loot buffs. Land melee or bow hits in 10s count for co-op; each kill +1 tier, +20%/tier to six loot stats (max +200%). Streak cools 70s after the last kill (gives a little slack if the panel updates a few seconds late), then the rush ends.";
        }

        double secLeft = Math.Max(0, (end - now) / 1000.0);
        int s = (int)secLeft;
        int mm = s / 60;
        int ss = s % 60;

        string tname = KillStreakFlavor.TierName(Math.Min(10, tier));
        string blurb = KillStreakFlavor.BlurbForTier(Math.Min(10, Math.Max(1, tier)));
        int pct = tier * 20;
        int tShow = Math.Min(10, Math.Max(1, tier));
        float movePct = (KillStreakConstants.BloodlustMoveSpeedBase + KillStreakConstants.BloodlustMoveSpeedPerTier * tShow) * 100f;
        return string.Format(
            CultureInfo.InvariantCulture,
            "Tier {0} (bloodlust)\n{1}\n\n+{2}% to six loot stats. Walk/sprint: +{3:0}% (ramps with tier).\nCools in {4}:{5:00}",
            tname,
            blurb,
            pct,
            (double)movePct,
            mm,
            ss);
    }
}
