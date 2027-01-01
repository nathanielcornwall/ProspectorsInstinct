using Vintagestory.API.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using ProspectorsInstinct.Config;
using Vintagestory.API.Client;
using ProspectorsInstinct.Metadata;
using ProspectorsInstinct.Rendering;

namespace ProspectorsInstinct.Gui;

public sealed class GuiDialogDetectionSettings : GuiDialog
{
    private const double VisibleListHeight = 260;
    private const double RowHeight = 42;

    private const double CategoryHeaderHeight = 38;

    private readonly ProspectorsInstinctConfig workingConfig;

    private readonly List<OreMetadata>
    displayedOres;

    private ElementBounds? scrollContainerBounds;
    private string searchText = string.Empty;
    private string appliedSearch = string.Empty;

    private readonly Dictionary<string, GuiElementSwitch>
    oreSwitches = new();

    public override string ToggleKeyCombinationCode =>
        "prospectorsinstinct-detection-settings";

    public GuiDialogDetectionSettings(
        ICoreClientAPI capi,
        ProspectorsInstinctConfig workingConfig)
        : base(capi)
    {
        this.workingConfig =
            workingConfig
            ?? throw new ArgumentNullException(
                nameof(workingConfig));

       displayedOres =
    OreMetadataProvider
        .GetAll()
        .Where(ore =>
            workingConfig
                .DetectOres
                .ContainsKey(ore.DisplayName))
        .OrderBy(ore => ore.Category)
        .ThenBy(ore => ore.DisplayName)
        .ToList();

        ComposeDialog();
    }

    private void ComposeDialog()
    {
        ElementBounds dialogBounds =
            ElementStdBounds
                .AutosizedMainDialog
                .WithAlignment(
                    EnumDialogArea.CenterMiddle);

        ElementBounds contentBounds =
            ElementBounds.Fixed(
                    0,
                    0,
                    580,
                    490)
                .WithFixedPadding(
                    GuiStyle.ElementToDialogPadding);

        ElementBounds descriptionBounds =
            ElementBounds.Fixed(
                20,
                48,
                500,
                30);

        ElementBounds insetBounds =
            ElementBounds.Fixed(
                20,
                126,
                500,
                VisibleListHeight);

        ElementBounds clipBounds =
            insetBounds.ForkContainingChild(
                GuiStyle.HalfPadding,
                GuiStyle.HalfPadding,
                GuiStyle.HalfPadding,
                GuiStyle.HalfPadding);

        var visibleOres = displayedOres.Where(MatchesSearch).ToList();
        oreSwitches.Clear();
        int categoryCount =
    visibleOres
        .Select(ore => ore.Category)
        .Distinct()
        .Count();

double totalListHeight =
    visibleOres.Count * RowHeight
    + categoryCount * CategoryHeaderHeight;

        scrollContainerBounds =
            ElementBounds.Fixed(
                0,
                0,
                450,
                Math.Max(VisibleListHeight, totalListHeight))
            .WithParent(clipBounds);

        ElementBounds scrollbarBounds =
            ElementBounds.Fixed(
                525,
                126,
                20,
                VisibleListHeight);

                ElementBounds enableAllButtonBounds =
    ElementBounds.Fixed(
        20,
        424,
        110,
        35);

ElementBounds disableAllButtonBounds =
    ElementBounds.Fixed(
        140,
        424,
        110,
        35);

        ElementBounds closeButtonBounds =
            ElementBounds.Fixed(
                460,
                424,
                90,
                35);

        SingleComposer = capi.Gui
            .CreateCompo(
                "prospectorsinstinct-detection-settings",
                dialogBounds)
            .AddShadedDialogBG(contentBounds)
            .AddDialogTitleBar(
                Lang.Get("prospectorsinstinct:detection-title"),
                OnCloseClicked)
            .AddStaticText(
                Lang.Get("prospectorsinstinct:search-bulk-scope"),
                CairoFont.WhiteSmallishText(),
                descriptionBounds)
            .AddTextInput(ElementBounds.Fixed(20, 82, 315, 32), value => searchText = value,
                CairoFont.WhiteSmallishText(), "resource-search")
            .AddSmallButton(Lang.Get("prospectorsinstinct:search-resources"),
                () => ApplySearch(searchText), ElementBounds.Fixed(345, 82, 95, 32))
            .AddSmallButton(Lang.Get("prospectorsinstinct:clear-search"),
                () => ApplySearch(string.Empty), ElementBounds.Fixed(450, 82, 95, 32))
            .AddStaticText(Lang.Get("prospectorsinstinct:category-color-legend"),
                CairoFont.WhiteSmallishText(), ElementBounds.Fixed(20, 391, 535, 27))
            .BeginChildElements(contentBounds)
                .AddInset(
                    insetBounds,
                    3)
                .BeginClip(
                    clipBounds)
                    .AddContainer(
                        scrollContainerBounds,
                        "scroll-content")
                .EndClip()
                .AddVerticalScrollbar(
    OnScrollbarChanged,
    scrollbarBounds,
    "oreScrollbar")
.AddSmallButton(
    Lang.Get("prospectorsinstinct:enable-all"),
    OnEnableAllClicked,
    enableAllButtonBounds)
.AddSmallButton(
    Lang.Get("prospectorsinstinct:disable-all"),
    OnDisableAllClicked,
    disableAllButtonBounds)
.AddSmallButton(
    Lang.Get("prospectorsinstinct:close"),
    OnCloseButtonClicked,
    closeButtonBounds)
            .EndChildElements();

        PopulateScrollContainer(visibleOres);

        SingleComposer.Compose();
        SingleComposer.GetTextInput("resource-search").SetValue(searchText, false);

        SingleComposer
            .GetScrollbar("oreScrollbar")
            .SetHeights(
                (float)VisibleListHeight,
                (float)Math.Max(VisibleListHeight, totalListHeight));
    }

    private void PopulateScrollContainer(IReadOnlyList<OreMetadata> visibleOres)
{
    GuiElementContainer container =
        SingleComposer.GetContainer(
            "scroll-content");

    double currentY = 0;

    OreCategory? currentCategory = null;

    if (visibleOres.Count == 0)
    {
        container.Add(new GuiElementStaticText(capi, Lang.Get("prospectorsinstinct:no-resources-found"),
            EnumTextOrientation.Left, ElementBounds.Fixed(10, 5, 420, 30).WithParent(scrollContainerBounds),
            CairoFont.WhiteSmallishText()));
    }

    foreach (OreMetadata ore in visibleOres)
    {
        if (currentCategory != ore.Category)
        {
            currentCategory = ore.Category;

            ElementBounds headerBounds =
                ElementBounds.Fixed(
                        24,
                        currentY + 4,
                        206,
                        25)
                    .WithParent(
                        scrollContainerBounds);

            GuiElementStaticText header =
                new(
                    capi,
                    GetCategoryDisplayName(
                        ore.Category),
                    EnumTextOrientation.Left,
                    headerBounds,
                    CairoFont.WhiteSmallishText());

            var (red, green, blue) = ParticleGuide.GetCategoryRgb(ore.Category);
            container.Add(new GuiElementStaticText(capi, "●", EnumTextOrientation.Left,
                ElementBounds.Fixed(0, currentY + 4, 22, 25).WithParent(scrollContainerBounds),
                CairoFont.WhiteSmallishText().WithColor([red / 255d, green / 255d, blue / 255d, 1d])));
            container.Add(header);

            OreCategory category = ore.Category;
            var enableBounds = ElementBounds.Fixed(240, currentY, 90, 30)
                .WithParent(scrollContainerBounds);
            var disableBounds = ElementBounds.Fixed(340, currentY, 90, 30)
                .WithParent(scrollContainerBounds);
            container.Add(new GuiElementTextButton(capi, Lang.Get("prospectorsinstinct:enable-category"), CairoFont.WhiteSmallishText(),
                CairoFont.WhiteSmallishText(), () => SetCategory(category, true),
                enableBounds, EnumButtonStyle.Small));
            container.Add(new GuiElementTextButton(capi, Lang.Get("prospectorsinstinct:disable-category"), CairoFont.WhiteSmallishText(),
                CairoFont.WhiteSmallishText(), () => SetCategory(category, false),
                disableBounds, EnumButtonStyle.Small));

            currentY += CategoryHeaderHeight;
        }

        string oreName =
            ore.DisplayName;

        bool isEnabled =
            workingConfig.DetectOres[oreName];

        ElementBounds labelBounds =
            ElementBounds.Fixed(
                    10,
                    currentY + 5,
                    360,
                    30)
                .WithParent(
                    scrollContainerBounds);

        ElementBounds switchBounds =
            ElementBounds.Fixed(
                    390,
                    currentY,
                    40,
                    30)
                .WithParent(
                    scrollContainerBounds);

        GuiElementStaticText label =
            new(
                capi,
                GetResourceDisplayName(ore),
                EnumTextOrientation.Left,
                labelBounds,
                CairoFont.WhiteSmallishText());

        GuiElementSwitch oreSwitch =
            new(
                capi,
                enabled =>
                    OnOreChanged(
                        oreName,
                        enabled),
                switchBounds);

        oreSwitch.On = isEnabled;

oreSwitches[oreName] = oreSwitch;

container.Add(label);
container.Add(oreSwitch);

        currentY += RowHeight;
    }
}

    private bool ApplySearch(string query)
    {
        searchText = query;
        string normalized = query.Trim();
        if (normalized == appliedSearch)
        {
            SingleComposer.GetTextInput("resource-search").SetValue(searchText, false);
            return true;
        }

        capi.Event.EnqueueMainThreadTask(() =>
        {
            if (!IsOpened()) return;

            appliedSearch = normalized;
            SingleComposer.Dispose();
            ComposeDialog();
        }, "prospectorsinstinct-resource-search");
        return true;
    }

    private bool MatchesSearch(OreMetadata ore) =>
        appliedSearch.Length == 0
        || ore.DisplayName.Contains(appliedSearch, StringComparison.OrdinalIgnoreCase)
        || GetResourceDisplayName(ore).Contains(appliedSearch, StringComparison.CurrentCultureIgnoreCase);

    private static string GetResourceDisplayName(OreMetadata ore)
    {
        string key = "prospectorsinstinct:resource-" + ore.RuntimeName;
        return Lang.HasTranslation(key) ? Lang.Get(key) : ore.DisplayName;
    }

private static string GetCategoryDisplayName(
    OreCategory category)
{
    return category switch
    {
        OreCategory.Metal =>
            Lang.Get("prospectorsinstinct:category-metal"),

        OreCategory.PreciousMetal =>
            Lang.Get("prospectorsinstinct:category-preciousmetal"),

        OreCategory.Industrial =>
            Lang.Get("prospectorsinstinct:category-industrial"),

        OreCategory.Chemical =>
            Lang.Get("prospectorsinstinct:category-chemical"),

        OreCategory.Fuel =>
            Lang.Get("prospectorsinstinct:category-fuel"),

        OreCategory.Gemstone =>
            Lang.Get("prospectorsinstinct:category-gemstone"),

        OreCategory.Misc =>
            Lang.Get("prospectorsinstinct:category-misc"),

        _ =>
            category.ToString()
    };
}

    private void OnScrollbarChanged(
    float scrollPosition)
{
    if (scrollContainerBounds == null)
    {
        return;
    }

    scrollContainerBounds.fixedY =
        -scrollPosition;

    scrollContainerBounds.CalcWorldBounds();

    capi.Logger.Debug(
        "[Prospector's Instinct] Scroll position: {0}",
        scrollPosition);
}

private void SetAllOres(bool enabled)
{
    foreach (OreMetadata ore in displayedOres)
    {
        string oreName =
            ore.DisplayName;

        workingConfig.DetectOres[oreName] =
            enabled;

        if (oreSwitches.TryGetValue(
                oreName,
                out GuiElementSwitch? oreSwitch))
        {
            oreSwitch.On = enabled;
        }
    }

    capi.Logger.Notification(
        "[Prospector's Instinct] All detectable resources: {0}",
        enabled);
}

private bool SetCategory(OreCategory category, bool enabled)
{
    foreach (var ore in displayedOres.Where(ore => ore.Category == category))
    {
        workingConfig.DetectOres[ore.DisplayName] = enabled;
        if (oreSwitches.TryGetValue(ore.DisplayName, out var oreSwitch))
        {
            oreSwitch.On = enabled;
        }
    }
    return true;
}

private bool OnEnableAllClicked()
{
    SetAllOres(true);
    return true;
}

private bool OnDisableAllClicked()
{
    SetAllOres(false);
    return true;
}

private void OnOreChanged(
    string oreName,
    bool enabled)
{
    workingConfig.DetectOres[oreName] =
        enabled;

    capi.Logger.Notification(
        "[Prospector's Instinct] {0}: {1}",
        oreName,
        enabled);
}

private void OnCloseClicked()
{
    TryClose();
}

private bool OnCloseButtonClicked()
{
    TryClose();
    return true;
}
}
