using Vintagestory.API.Config;
using System;
using System.Linq;
using ProspectorsInstinct.Config;
using ProspectorsInstinct.Detection;
using Vintagestory.API.Client;

namespace ProspectorsInstinct.Gui;

public sealed class GuiDialogProspectorsInstinct : GuiDialog
{
    private static readonly string[] PresetCodes = Enum.GetNames<ParticlePreset>();

    private ProspectorsInstinctConfig workingConfig;

    private GuiDialogDetectionSettings? detectionDialog;
    private bool showDebugControls;

    public override string ToggleKeyCombinationCode =>
        "prospectorsinstinct-config";

    public GuiDialogProspectorsInstinct(
        ICoreClientAPI capi)
        : base(capi)
    {
        workingConfig =
            ProspectorsInstinctModSystem
                .Config
                .Clone();

        ComposeDialog();
    }

    public override bool TryOpen()
    {
        workingConfig =
            ProspectorsInstinctModSystem
                .Config
                .Clone();

        detectionDialog?.Dispose();
        detectionDialog = null;

        if (showDebugControls != CanUseDebugMode())
        {
            SingleComposer.Dispose();
            ComposeDialog();
        }

        RefreshControls();
        return base.TryOpen();
    }

    private void RefreshControls()
    {
        SingleComposer.GetDropDown("particlePreset").SetSelectedIndex((int)workingConfig.Preset);
        SingleComposer.GetSwitch("feedbackPulseSwitch").On = workingConfig.FeedbackPulse;
        SingleComposer
            .GetSwitch("enableModSwitch")
            .On = workingConfig.Enabled;

        SingleComposer
            .GetSwitch("categoryColorsSwitch")
            .On = workingConfig.ResourceCategoryColors;

        SingleComposer
            .GetSwitch("highVisibilitySwitch")
            .On = workingConfig.HighVisibilityParticles;

        SingleComposer
            .GetSwitch("requirePickSwitch")
            .On = workingConfig.RequireProspectingPick;

        if (showDebugControls)
        {
            SingleComposer
                .GetSwitch("debugModeSwitch")
                .On = workingConfig.DebugMode;
        }

        SingleComposer
            .GetSlider("scanRadiusSlider")
            .SetValues(
                workingConfig.ScanRadius,
                1,
                12,
                1,
                Lang.Get("prospectorsinstinct:blocks-unit"));

        SingleComposer
            .GetDynamicText("scanRadiusLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:scan-radius", workingConfig.ScanRadius),
                forceRedraw: true);

        int densityStep =
            (int)Math.Round(
                workingConfig.ParticleDensity * 10);

        SingleComposer
            .GetSlider("particleDensitySlider")
            .SetValues(
                densityStep,
                1,
                20,
                1,
                string.Empty);

        SingleComposer
            .GetDynamicText("particleDensityLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:particle-density", workingConfig.ParticleDensity),
                forceRedraw: true);

        int sizeStep =
            (int)Math.Round(
                workingConfig.ParticleSize * 10);

        SingleComposer
            .GetSlider("particleSizeSlider")
            .SetValues(
                sizeStep,
                5,
                20,
                1,
                string.Empty);

        SingleComposer
            .GetDynamicText("particleSizeLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:particle-size", workingConfig.ParticleSize),
                forceRedraw: true);

    }

    private void ComposeDialog()
    {
        showDebugControls = CanUseDebugMode();
        ElementBounds dialogBounds =
            ElementStdBounds
                .AutosizedMainDialog
                .WithAlignment(
                    EnumDialogArea.CenterMiddle);

        ElementBounds contentBounds =
            ElementBounds.Fixed(
                0,
                0,
                560,
                650)
                .WithFixedPadding(
                    GuiStyle.ElementToDialogPadding);

        ElementBounds descriptionBounds =
            ElementBounds.Fixed(
                20,
                55,
                500,
                30);

        ElementBounds enableLabelBounds =
            ElementBounds.Fixed(
                20,
                92,
                420,
                30);

        ElementBounds enableSwitchBounds =
            ElementBounds.Fixed(
                470,
                87,
                40,
                30);

        // ---------- Scan Radius ----------

        ElementBounds radiusLabelBounds =
            ElementBounds.Fixed(
                20,
                132,
                500,
                25);

        ElementBounds radiusSliderBounds =
            ElementBounds.Fixed(
                20,
                156,
                500,
                35);

        // ---------- Particle Density ----------

        ElementBounds densityLabelBounds =
            ElementBounds.Fixed(
                20,
                226,
                500,
                25);

        ElementBounds densitySliderBounds =
            ElementBounds.Fixed(
                20,
                250,
                500,
                35);

        // ---------- Particle Size ----------

        ElementBounds sizeLabelBounds =
            ElementBounds.Fixed(
                20,
                292,
                500,
                25);

        ElementBounds sizeSliderBounds =
            ElementBounds.Fixed(
                20,
                316,
                500,
                35);

        // ---------- High Visibility ----------

        ElementBounds highVisibilityLabelBounds =
            ElementBounds.Fixed(
                20,
                362,
                420,
                30);

        ElementBounds highVisibilitySwitchBounds =
            ElementBounds.Fixed(
                470,
                357,
                40,
                30);

        // ---------- Require Pick ----------

        ElementBounds pickLabelBounds =
            ElementBounds.Fixed(
                20,
                404,
                420,
                30);

        ElementBounds pickSwitchBounds =
            ElementBounds.Fixed(
                470,
                399,
                40,
                30);

        // ---------- Debug Mode ----------

        ElementBounds debugLabelBounds =
            ElementBounds.Fixed(
                20,
                446,
                420,
                30);

        ElementBounds debugSwitchBounds =
            ElementBounds.Fixed(
                470,
                441,
                40,
                30);

        // ---------- Detection Settings ----------

        ElementBounds detectionButtonBounds =
            ElementBounds.Fixed(
                20,
                560,
                500,
                40);

        // ---------- Buttons ----------

        ElementBounds resetButtonBounds = ElementBounds.Fixed(20, 612, 230, 35);

        ElementBounds saveButtonBounds =
            ElementBounds.Fixed(
                330,
                612,
                90,
                35);

        ElementBounds cancelButtonBounds =
            ElementBounds.Fixed(
                430,
                612,
                90,
                35);

        SingleComposer = capi.Gui
            .CreateCompo(
                "prospectorsinstinct-config",
                dialogBounds)
            .AddShadedDialogBG(
                contentBounds)
            .AddDialogTitleBar(
                Lang.Get("prospectorsinstinct:title"),
                OnCloseClicked)
            .AddStaticText(
                Lang.Get("prospectorsinstinct:description"),
                CairoFont.WhiteSmallishText(),
                descriptionBounds)
            .AddStaticText(
                Lang.Get("prospectorsinstinct:enable-mod"),
                CairoFont.WhiteSmallishText(),
                enableLabelBounds)
            .AddSwitch(
                OnEnabledChanged,
                enableSwitchBounds,
                "enableModSwitch")
            .AddDynamicText(
                Lang.Get("prospectorsinstinct:scan-radius", workingConfig.ScanRadius),
                CairoFont.WhiteSmallishText(),
                radiusLabelBounds,
                "scanRadiusLabel")
            .AddSlider(
                OnScanRadiusChanged,
                radiusSliderBounds,
                "scanRadiusSlider")
            .AddStaticText(Lang.Get("prospectorsinstinct:particle-preset"),
                CairoFont.WhiteSmallishText(), ElementBounds.Fixed(20, 194, 200, 26))
            .AddDropDown(PresetCodes, PresetCodes.Select(code =>
                    Lang.Get("prospectorsinstinct:preset-" + code.ToLowerInvariant())).ToArray(),
                (int)workingConfig.Preset, OnPresetChanged,
                ElementBounds.Fixed(230, 192, 290, 28), "particlePreset")
            .AddDynamicText(
                Lang.Get("prospectorsinstinct:particle-density", workingConfig.ParticleDensity),
                CairoFont.WhiteSmallishText(),
                densityLabelBounds,
                "particleDensityLabel")
            .AddSlider(
                OnParticleDensityChanged,
                densitySliderBounds,
                "particleDensitySlider")
            .AddDynamicText(
                Lang.Get("prospectorsinstinct:particle-size", workingConfig.ParticleSize),
                CairoFont.WhiteSmallishText(),
                sizeLabelBounds,
                "particleSizeLabel")
            .AddSlider(
                OnParticleSizeChanged,
                sizeSliderBounds,
                "particleSizeSlider")
            .AddStaticText(
                Lang.Get("prospectorsinstinct:high-visibility"),
                CairoFont.WhiteSmallishText(),
                highVisibilityLabelBounds)
            .AddSwitch(
                OnHighVisibilityChanged,
                highVisibilitySwitchBounds,
                "highVisibilitySwitch")
            .AddStaticText(
                Lang.Get("prospectorsinstinct:require-pick"),
                CairoFont.WhiteSmallishText(),
                pickLabelBounds)
            .AddSwitch(
                OnRequirePickChanged,
                pickSwitchBounds,
                "requirePickSwitch");

        if (showDebugControls)
        {
            SingleComposer
                .AddStaticText(
                    Lang.Get("prospectorsinstinct:debug-mode"),
                    CairoFont.WhiteSmallishText(),
                    debugLabelBounds)
                .AddSwitch(
                    OnDebugModeChanged,
                    debugSwitchBounds,
                    "debugModeSwitch");
        }

        SingleComposer
            .AddSmallButton(
                Lang.Get("prospectorsinstinct:detection-button"),
                OnDetectionSettingsClicked,
                detectionButtonBounds)
            .AddStaticText(
                Lang.Get("prospectorsinstinct:category-colors"),
                CairoFont.WhiteSmallishText(), ElementBounds.Fixed(20, 488, 420, 30))
            .AddSwitch(value => workingConfig.ResourceCategoryColors = value,
                ElementBounds.Fixed(470, 483, 40, 30), "categoryColorsSwitch")
            .AddStaticText(Lang.Get("prospectorsinstinct:feedback-pulse"),
                CairoFont.WhiteSmallishText(), ElementBounds.Fixed(20, 524, 420, 30))
            .AddSwitch(value => workingConfig.FeedbackPulse = value,
                ElementBounds.Fixed(470, 519, 40, 30), "feedbackPulseSwitch")
            .AddSmallButton(
                Lang.Get("prospectorsinstinct:reset-defaults"),
                OnResetDefaultsClicked,
                resetButtonBounds)
            .AddSmallButton(
                Lang.Get("prospectorsinstinct:save"),
                OnSaveClicked,
                saveButtonBounds)
            .AddSmallButton(
                Lang.Get("prospectorsinstinct:cancel"),
                OnCancelClicked,
                cancelButtonBounds)
            .Compose();

        SingleComposer
            .GetSwitch("enableModSwitch")
            .On = workingConfig.Enabled;

        SingleComposer
            .GetSwitch("categoryColorsSwitch")
            .On = workingConfig.ResourceCategoryColors;

        SingleComposer
            .GetSwitch("highVisibilitySwitch")
            .On = workingConfig.HighVisibilityParticles;

        SingleComposer
            .GetSwitch("requirePickSwitch")
            .On = workingConfig.RequireProspectingPick;

        if (showDebugControls)
        {
            SingleComposer
                .GetSwitch("debugModeSwitch")
                .On = workingConfig.DebugMode;
        }

        SingleComposer
            .GetSlider("scanRadiusSlider")
            .SetValues(
                workingConfig.ScanRadius,
                1,
                12,
                1,
                Lang.Get("prospectorsinstinct:blocks-unit"));

        int densityStep =
            (int)Math.Round(
                workingConfig.ParticleDensity * 10);

        SingleComposer
            .GetSlider("particleDensitySlider")
            .SetValues(
                densityStep,
                1,
                20,
                1,
                string.Empty);

        int sizeStep =
            (int)Math.Round(
                workingConfig.ParticleSize * 10);

        SingleComposer
            .GetSlider("particleSizeSlider")
            .SetValues(
                sizeStep,
                5,
                20,
                1,
                string.Empty);
    }

    private void OnPresetChanged(string code, bool selected)
    {
        if (selected && Enum.TryParse(code, out ParticlePreset preset))
        {
            workingConfig.ApplyPreset(preset);
            RefreshControls();
        }
    }

    private void MarkParticleSettingsCustom()
    {
        workingConfig.Preset = ParticlePreset.Custom;
        SingleComposer.GetDropDown("particlePreset").SetSelectedIndex((int)ParticlePreset.Custom);
    }

    private bool CanUseDebugMode() => OreScanner.CanUseDebugMode(capi.World.Player);

    private void OnEnabledChanged(bool enabled)
    {
        workingConfig.Enabled = enabled;

        capi.Logger.Notification(
            "[Prospector's Instinct] Working config Enabled changed to {0}.",
            enabled
        );
    }

    private bool OnScanRadiusChanged(int radius)
    {
        workingConfig.ScanRadius = radius;

        SingleComposer
            .GetDynamicText("scanRadiusLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:scan-radius", radius),
                forceRedraw: true);

        capi.Logger.Notification(
            "[Prospector's Instinct] Working scan radius changed to {0}.",
            radius
        );

        return true;
    }

    private bool OnParticleDensityChanged(int densityStep)
    {
        MarkParticleSettingsCustom();
        workingConfig.ParticleDensity =
            densityStep / 10f;

        SingleComposer
            .GetDynamicText("particleDensityLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:particle-density", workingConfig.ParticleDensity),
                forceRedraw: true);

        capi.Logger.Notification(
            "[Prospector's Instinct] Working particle density changed to {0:0.0}x.",
            workingConfig.ParticleDensity
        );

        return true;
    }

    private bool OnParticleSizeChanged(int sizeStep)
    {
        MarkParticleSettingsCustom();
        workingConfig.ParticleSize =
            sizeStep / 10f;

        SingleComposer
            .GetDynamicText("particleSizeLabel")
            .SetNewText(
                Lang.Get("prospectorsinstinct:particle-size", workingConfig.ParticleSize),
                forceRedraw: true);

        capi.Logger.Notification(
            "[Prospector's Instinct] Working particle size changed to {0:0.0}x.",
            workingConfig.ParticleSize
        );

        return true;
    }

    private void OnHighVisibilityChanged(bool enabled)
    {
        MarkParticleSettingsCustom();
        workingConfig.HighVisibilityParticles = enabled;

        capi.Logger.Notification(
            "[Prospector's Instinct] High Visibility Particles changed to {0}.",
            enabled
        );
    }

    private void OnRequirePickChanged(bool enabled)
    {
        workingConfig.RequireProspectingPick = enabled;

        capi.Logger.Notification(
            "[Prospector's Instinct] Require Prospecting Pick changed to {0}.",
            enabled
        );
    }

    private void OnDebugModeChanged(bool enabled)
    {
        workingConfig.DebugMode = enabled && CanUseDebugMode();

        capi.Logger.Notification(
            "[Prospector's Instinct] Debug Mode changed to {0}.",
            enabled
        );
    }

    private bool OnDetectionSettingsClicked()
    {
        detectionDialog ??=
            new GuiDialogDetectionSettings(
                capi,
                workingConfig);

        if (detectionDialog.IsOpened())
        {
            detectionDialog.TryClose();
        }
        else
        {
            detectionDialog.TryOpen();
        }

        return true;
    }

    private bool OnResetDefaultsClicked()
    {
        detectionDialog?.TryClose();
        detectionDialog?.Dispose();
        detectionDialog = null;

        var defaults = new ProspectorsInstinctConfig { Preset = ParticlePreset.Balanced };
        defaults.Normalize();
        // Keep settings for resources unknown to this version and retain future schema markers.
        foreach (var entry in workingConfig.DetectOres)
        {
            defaults.DetectOres.TryAdd(entry.Key, entry.Value);
        }
        defaults.ConfigVersion = workingConfig.ConfigVersion;
        workingConfig.CopyFrom(defaults);
        RefreshControls();
        return true;
    }

    private bool OnSaveClicked()
    {
        workingConfig.DebugMode &= CanUseDebugMode();
        ProspectorsInstinctModSystem
            .Config
            .CopyFrom(workingConfig);

        ConfigManager.Save(
            capi,
            ProspectorsInstinctModSystem.Config);

        capi.Logger.Notification(
            "[Prospector's Instinct] UI settings applied."
        );

        TryClose();
        return true;
    }

    private void OnCloseClicked()
    {
        OnCancelClicked();
    }

    private bool OnCancelClicked()
    {
        workingConfig =
            ProspectorsInstinctModSystem
                .Config
                .Clone();

        TryClose();
        return true;
    }
}