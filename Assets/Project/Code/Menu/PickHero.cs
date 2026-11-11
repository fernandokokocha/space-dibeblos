using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    public static readonly Vector2 Area = new Vector2(1034f, 568f);
    private const float FooterHeight = 58f;
    private const float ModelSize = 56f;
    private const float PrefabModelSize = 100f;
    private const float HeroModelScale = 1.45f;
    private const float BeamPreviewSize = 40f;
    private const float LevelButtonWidth = 72f;
    private const float CurrencyIconSize = 9f;
    private const float StartButtonWidth = 226f;
    private const float AboutSpacing = 2f;
    private const float LevelButtonHeight = 24f;
    private const int TightPadding = 2;

    public event Action<string, string, string, string> OnLoadoutConfirmed;
    public event Action OnBackRequested;

    public GameObject beamProjectilePrefab;
    public GameObject dogProjectilePrefab;
    public GameObject laserProjectilePrefab;
    public GameObject plasmaGrenadeProjectilePrefab;
    public GameObject binzookaProjectilePrefab;
    public GameObject beamWeaponPrefab;
    public GameObject dogWeaponPrefab;
    public GameObject laserWeaponPrefab;
    public GameObject plasmaGrenadeWeaponPrefab;
    public GameObject binzookaWeaponPrefab;
    public GameObject developerAppearancePrefab;
    public GameObject politicianAppearancePrefab;

    private static readonly string[] Weapons =
        { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade, Loadout.Binzooka };

    private string hero;
    private string weapon;
    private string passiveItem;
    private string passiveItemSlot3;
    private bool initialized;
    private AudioSource audio;
    private GameObject heroPanel;
    private GameObject weaponPanel;
    private GameObject passivePanel;
    private GameObject upgradesPanelObject;
    private UpgradesPanel upgradesPanel;
    private GameObject weaponClose;
    private Button startButton;
    private Card[] heroCards;
    private Card[] weaponCards;
    private Card[] passiveCards;
    private TMP_Text walletText;
    private GameObject itemSlotsBox;
    private TMP_Text itemSlotsText;
    private Transform pickedChips;

    private sealed class Card
    {
        public Button button;
        public TMP_Text name;
        public TMP_Text joke;
        public TMP_Text description;
        public TMP_Text facts;
        public GameObject schools;
        public GameObject artwork;
        public GameObject question;
        public GameObject levelStrip;
        public TMP_Text now;
        public TMP_Text next;
        public Button levelUp;
        public GameObject lockLabel;
    }

    public void Setup(AudioSource audioSource)
    {
        audio = audioSource;
        InitializeUi();
    }

    private void Start() => InitializeUi();

    public void Pick(string klass)
    {
        InitializeUi();
        if (!upgradesPanel.gameSetup.IsHeroUnlocked(klass)) return;
        hero = klass;
        SoundEffectPlayer.PlayOneShot(audio, SoundForHeroPick());
        if (!CanEquip(weapon)) weapon = null;
        RefreshUi();
    }

    public void SelectWeapon(string item)
    {
        InitializeUi();
        if (!CanEquip(item)) return;
        weapon = item;
        if (audio) audio.Stop();
        SoundEffectPlayer.PlayOneShot(audio, SoundForWeapon(item));
        RefreshUi();
    }

    public void SelectPassive(string item)
    {
        InitializeUi();
        if (!upgradesPanel.gameSetup.IsItemUnlocked(item)) return;
        if (passiveItem == item)
        {
            passiveItem = passiveItemSlot3;
            passiveItemSlot3 = null;
        }
        else if (passiveItemSlot3 == item)
        {
            passiveItemSlot3 = null;
        }
        else if (string.IsNullOrEmpty(passiveItem))
        {
            passiveItem = item;
        }
        else if (upgradesPanel.gameSetup.IsThirdPassiveSlotUnlocked)
        {
            passiveItemSlot3 = item;
        }
        else
        {
            passiveItem = item;
        }
        RefreshUi();
    }

    public void ConfirmLoadout()
    {
        if (CanEquip(weapon)) OnLoadoutConfirmed?.Invoke(hero, weapon, passiveItem, passiveItemSlot3);
    }

    public void PreviousStep()
    {
        // Kept for prefab event compatibility. The redesigned picker has one window, not pages.
    }

    public void NextStep()
    {
        ConfirmLoadout();
    }

    private void InitializeUi()
    {
        if (initialized) return;
        initialized = true;
        heroPanel = transform.Find("Panel Class").gameObject;
        upgradesPanelObject = transform.Find("Panel Upgrades").gameObject;
        upgradesPanel = upgradesPanelObject.GetComponent<UpgradesPanel>();
        hero = "Dibeblos";
        weapon = upgradesPanel.gameSetup.IsItemUnlocked(Loadout.Beam) ? Loadout.Beam : null;
        CreateHeroColumn();
        CreateWeaponColumn();
        CreatePassiveColumn();
        CreateFooter();
        RefreshUi();
        foreach (GameObject column in new[] { heroPanel, weaponPanel, passivePanel })
            column.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
    }

    private void CreateHeroColumn()
    {
        HeroCalibration[] heroes = Calibration.Current.heroes;
        Transform template = heroPanel.transform.Find("Button Virus");
        foreach (HeroCalibration values in heroes)
        {
            if (heroPanel.transform.Find("Button " + values.name)) continue;
            Instantiate(template.gameObject, heroPanel.transform).name = "Button " + values.name;
        }
        foreach (Transform leftover in heroPanel.transform.Cast<Transform>().ToList())
            if (!leftover.name.StartsWith("Button ", StringComparison.Ordinal))
                DestroyImmediate(leftover.gameObject);

        Transform cards = Column(heroPanel, "Hero", null, UiPalette.Hero);
        heroCards = new Card[heroes.Length];
        for (int i = 0; i < heroes.Length; i++)
        {
            HeroCalibration values = heroes[i];
            Transform prefabCard = heroPanel.transform.Find("Button " + values.name);
            prefabCard.SetParent(cards, false);
            foreach (Transform child in prefabCard.Cast<Transform>().ToList())
                if (child.name != "Pic") DestroyImmediate(child.gameObject);

            GameObject portrait = prefabCard.Find("Pic").gameObject;
            GameObject appearancePrefab = AppearancePrefab(values.name);
            if (appearancePrefab && appearancePrefab.GetComponent<SpriteRenderer>())
                ApplyPortrait(portrait.transform, appearancePrefab.GetComponent<SpriteRenderer>().sprite);
            FitHeroPortrait(portrait);

            Card card = BuildCard(prefabCard.gameObject, portrait, true);
            card.joke = Small(card.name.transform.parent, values.jokeLine, "Joke");
            card.schools = SchoolRow(prefabCard, values);
            string captured = values.name;
            card.button.onClick.RemoveAllListeners();
            card.button.onClick.AddListener(() => Pick(captured));
            card.levelUp.onClick.AddListener(() => LevelHero(captured));
            card.levelUp.name = "Level up " + captured;
            card.lockLabel = LockLabel(prefabCard, "Held by Solbebid");
            heroCards[i] = card;
        }
    }

    private void CreateWeaponColumn()
    {
        weaponPanel = Rect("Weapon step", transform);
        Transform cards = Column(weaponPanel, "Weapon", () => OnBackRequested?.Invoke(), UiPalette.Weapon);
        weaponClose = weaponPanel.transform.Find("Header/Button ×").gameObject;
        GameObject[] projectiles =
            { beamProjectilePrefab, dogProjectilePrefab, laserProjectilePrefab, plasmaGrenadeProjectilePrefab,
                binzookaProjectilePrefab };
        weaponCards = new Card[Weapons.Length];
        for (int i = 0; i < Weapons.Length; i++)
        {
            string item = Weapons[i];
            GameObject preview = Projectile(ProjectileSprite(projectiles[i], item), ProjectileColor(projectiles[i]));
            Card card = BuildCard(NewCard(cards, item), preview, false);
            if (item == Loadout.Beam) FitBeamPreview(preview);
            card.facts = Small(card.description.transform.parent, string.Empty, "Weapon facts");
            card.button.onClick.AddListener(() => SelectWeapon(item));
            card.levelUp.onClick.AddListener(() => LevelWeapon(item));
            card.levelUp.name = "Level up " + item;
            card.lockLabel = LockLabel(card.button.transform, "Found in a chest");
            weaponCards[i] = card;
        }
    }

    private void CreatePassiveColumn()
    {
        passivePanel = Rect("Items step", transform);
        Transform cards = Column(passivePanel, "Items", () => OnBackRequested?.Invoke(), UiPalette.Item);
        passiveCards = new Card[Loadout.PassiveItems.Length];
        for (int i = 0; i < Loadout.PassiveItems.Length; i++)
        {
            string item = Loadout.PassiveItems[i];
            Image icon = Rect("Icon", transform).AddComponent<Image>();
            icon.sprite = Resources.Load<Sprite>(Loadout.PassiveIcon(item));
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Card card = BuildCard(NewCard(cards, item), icon.gameObject, false);
            card.button.onClick.AddListener(() => SelectPassive(item));
            card.levelUp.onClick.AddListener(() => LevelItem(item));
            card.levelUp.name = "Level up " + item;
            card.lockLabel = LockLabel(card.button.transform, "Found in a chest");
            passiveCards[i] = card;
        }
    }

    private void CreateFooter()
    {
        GameObject footer = Rect("Loadout footer", transform);
        RectTransform rect = (RectTransform)footer.transform;
        rect.sizeDelta = new Vector2(Area.x, FooterHeight);
        rect.anchoredPosition = new Vector2(0f, (FooterHeight - Area.y) / 2f);
        UiBlocks.Paint(footer, UiPalette.Paper);
        HorizontalLayoutGroup layout = footer.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset((int)UiBlocks.Gap, (int)UiBlocks.Gap, (int)UiBlocks.Gap, (int)UiBlocks.Gap);
        layout.spacing = UiBlocks.Gap;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;

        GameObject chips = Rect("Picked chips", footer.transform);
        HorizontalLayoutGroup chipFlow = chips.AddComponent<HorizontalLayoutGroup>();
        chipFlow.spacing = UiBlocks.Gap;
        chipFlow.childAlignment = TextAnchor.MiddleLeft;
        chipFlow.childControlWidth = chipFlow.childControlHeight = true;
        chipFlow.childForceExpandWidth = chipFlow.childForceExpandHeight = false;
        chips.AddComponent<LayoutElement>().flexibleWidth = 1f;
        pickedChips = chips.transform;

        RectTransform slots = UiBlocks.Cell(footer.transform, "Item slots", UiPalette.Item);
        itemSlotsBox = slots.gameObject;
        itemSlotsText = UiBlocks.Label(slots, string.Empty);

        RectTransform wallet = UiBlocks.Cell(footer.transform, "Currency", UiPalette.Pink);
        walletText = UiBlocks.Label(wallet, string.Empty);
        walletText.margin = new Vector4(0f, 0f, UiBlocks.Padding, 0f);
        CurrencyIcon(wallet);

        startButton = UiBlocks.Button(footer.transform, "Start run", UiPalette.Yellow, StartButtonWidth);
        startButton.name = "Start run";
        startButton.onClick.AddListener(NextStep);
    }

    private Card BuildCard(GameObject root, GameObject artwork, bool isHero)
    {
        Button button = root.GetComponent<Button>();
        if (!button) button = root.AddComponent<Button>();
        UiBlocks.Paint(root, UiPalette.Card);
        button.targetGraphic = root.GetComponent<Image>();
        button.transition = Selectable.Transition.ColorTint;
        UiBlocks.KeepFillWhenDisabled(button);
        if (!root.GetComponent<LayoutElement>()) root.AddComponent<LayoutElement>();
        Card card = new Card { button = button, artwork = artwork };

        card.question = ModelBox(root.transform, artwork, isHero);

        RectTransform about = UiBlocks.Column(root.transform, "About text", AboutSpacing);
        about.anchorMin = new Vector2(0f, 1f);
        about.anchorMax = Vector2.one;
        about.pivot = new Vector2(.5f, 1f);
        about.offsetMin = new Vector2(2f * UiBlocks.Gap + ModelSize, 0f);
        about.offsetMax = new Vector2(-UiBlocks.Gap, -UiBlocks.Gap);
        FitHeight(about);
        Transform title = isHero ? UiBlocks.Column(about, "Title") : (Transform)about;
        card.name = UiBlocks.Label(title, string.Empty);
        card.name.name = "Name";
        card.description = Small(about, string.Empty, "Effect");

        card.levelStrip = LevelStrip(root.transform, out card.now, out card.next, out card.levelUp);
        return card;
    }

    private static void PinToBottom(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(.5f, 0f);
        rect.offsetMin = Vector2.one * UiBlocks.Gap;
        rect.offsetMax = new Vector2(-UiBlocks.Gap, UiBlocks.Gap);
        FitHeight(rect);
    }

    private static void FitHeight(RectTransform rect) =>
        rect.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

    private static GameObject NewCard(Transform cards, string item) =>
        Rect("Button " + item, cards);

    private Transform Column(GameObject panel, string title, UnityAction close, Color colour)
    {
        UiBlocks.Paint(panel, UiPalette.Paper);
        RectTransform header = UiBlocks.Header((RectTransform)panel.transform, title, close);
        UiBlocks.Paint(header.gameObject, colour);
        header.anchorMin = new Vector2(0f, 1f);
        header.anchorMax = Vector2.one;
        header.pivot = new Vector2(.5f, 1f);
        header.offsetMin = new Vector2(0f, -UiBlocks.HeaderHeight);
        header.offsetMax = Vector2.zero;

        RectTransform viewport = (RectTransform)Rect("Viewport", panel.transform).transform;
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = Vector2.one * UiBlocks.Gap;
        viewport.offsetMax = new Vector2(-(2f * UiBlocks.Gap + UiBlocks.ScrollbarWidth),
            -(UiBlocks.HeaderHeight + UiBlocks.Gap));
        viewport.gameObject.AddComponent<RectMask2D>();

        RectTransform cards = UiBlocks.Column(viewport, "Cards", UiBlocks.Gap);
        cards.anchorMin = new Vector2(0f, 1f);
        cards.anchorMax = Vector2.one;
        cards.pivot = new Vector2(.5f, 1f);
        cards.offsetMin = cards.offsetMax = Vector2.zero;
        cards.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
            ContentSizeFitter.FitMode.PreferredSize;

        Scrollbar bar = UiBlocks.VerticalScrollbar(panel.transform);
        RectTransform barRect = (RectTransform)bar.transform;
        barRect.offsetMin = new Vector2(-(UiBlocks.Gap + UiBlocks.ScrollbarWidth), UiBlocks.Gap);
        barRect.offsetMax = new Vector2(-UiBlocks.Gap, -(UiBlocks.HeaderHeight + UiBlocks.Gap));

        ScrollRect scroll = panel.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = cards;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        return cards;
    }

    private static GameObject ModelBox(Transform card, GameObject artwork, bool keepArtworkSize)
    {
        GameObject box = Rect("Model box", card);
        UiBlocks.Paint(box, UiPalette.Paper);
        box.AddComponent<RectMask2D>();
        RectTransform boxRect = (RectTransform)box.transform;
        boxRect.anchorMin = boxRect.anchorMax = boxRect.pivot = new Vector2(0f, 1f);
        boxRect.anchoredPosition = new Vector2(UiBlocks.Gap, -UiBlocks.Gap);
        boxRect.sizeDelta = Vector2.one * ModelSize;

        RectTransform art = (RectTransform)artwork.transform;
        Vector2 size = art.sizeDelta;
        Vector3 scale = art.localScale;
        art.SetParent(box.transform, false);
        if (keepArtworkSize)
        {
            art.anchorMin = art.anchorMax = art.pivot = Vector2.one * .5f;
            art.anchoredPosition = Vector2.zero;
            art.sizeDelta = size;
            art.localScale = scale;
        }
        else
        {
            art.localScale = Vector3.one;
            Stretch(art, 4f);
        }
        RawImage raw = artwork.GetComponent<RawImage>();
        if (raw && raw.texture) raw.texture.filterMode = FilterMode.Point;
        Image image = artwork.GetComponent<Image>();
        if (image)
        {
            image.preserveAspect = true;
            image.useSpriteMesh = true;
            if (image.mainTexture) image.mainTexture.filterMode = FilterMode.Point;
        }

        TMP_Text question = UiBlocks.Title(box.transform, "?");
        question.name = "Question";
        question.alignment = TextAlignmentOptions.Center;
        Stretch(question.rectTransform, 0f);
        return question.gameObject;
    }

    private static void FitHeroPortrait(GameObject portrait)
    {
        RectTransform rect = (RectTransform)portrait.transform;
        rect.sizeDelta *= ModelSize / PrefabModelSize;
        rect.localScale *= HeroModelScale;
    }

    private static GameObject SchoolRow(Transform card, HeroCalibration hero)
    {
        GameObject row = Rect("Schools", card);
        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = UiBlocks.Gap;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        RectTransform rect = (RectTransform)row.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(.5f, 1f);
        FitHeight(rect);
        SchoolChip(row.transform, "Home school", "HOME", "Home", hero.homeSchool, SchoolColor(hero.homeSchool));
        SchoolChip(row.transform, "Banned school", "BANNED", "Banned", hero.bannedSchool,
            PaleSchoolColor(hero.bannedSchool));
        return row;
    }

    private static void SchoolChip(Transform schools, string name, string labelName, string label, string school,
        Color fill)
    {
        RectTransform chip = Tight(UiBlocks.Cell(schools, name + " chip", fill));
        chip.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        TMP_Text caption = UiBlocks.Label(chip, label, UiBlocks.SmallSize);
        caption.name = labelName;
        caption.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        UiBlocks.Label(chip, school, UiBlocks.SmallSize, TextAlignmentOptions.Right).name = name;
    }

    private static void PlaceSchools(Card card)
    {
        RectTransform about = (RectTransform)card.button.transform.Find("About text");
        LayoutRebuilder.ForceRebuildLayoutImmediate(about);
        RectTransform schools = (RectTransform)card.schools.transform;
        float top = UiBlocks.Gap + Mathf.Max(ModelSize, about.rect.height) + UiBlocks.Gap;
        schools.sizeDelta = new Vector2(-2f * UiBlocks.Gap, schools.sizeDelta.y);
        schools.anchoredPosition = new Vector2(0f, -top);
        LayoutRebuilder.ForceRebuildLayoutImmediate(schools);
    }

    private static Color SchoolColor(string school) =>
        Enum.TryParse(school, true, out PerkSchool parsed) ? UiPalette.School(parsed) : UiPalette.Unknown;

    private static Color PaleSchoolColor(string school) =>
        Enum.TryParse(school, true, out PerkSchool parsed) ? UiPalette.PaleSchool(parsed) : UiPalette.Unknown;

    private static RectTransform Tight(RectTransform cell)
    {
        HorizontalLayoutGroup layout = cell.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset((int)UiBlocks.Gap, (int)UiBlocks.Gap, TightPadding, TightPadding);
        layout.spacing = UiBlocks.Gap;
        return cell;
    }

    private static GameObject LevelStrip(Transform card, out TMP_Text now, out TMP_Text next, out Button buy)
    {
        RectTransform strip = UiBlocks.Column(card, "Level strip");
        PinToBottom(strip);
        now = LevelLine(strip, "NOW", "Now");
        next = LevelLine(strip, "NEXT", "Upgrade effect");
        RectTransform nextLine = (RectTransform)next.transform.parent;
        nextLine.gameObject.AddComponent<LayoutElement>().minHeight = LevelButtonHeight;
        nextLine.GetComponent<HorizontalLayoutGroup>().padding.right = (int)(LevelButtonWidth + UiBlocks.Gap);
        buy = UiBlocks.Button(nextLine, "+ 1", UiPalette.Pink, LevelButtonWidth, UiBlocks.SmallSize);
        buy.GetComponent<LayoutElement>().ignoreLayout = true;
        UiBlocks.KeepFillWhenDisabled(buy);
        RectTransform button = (RectTransform)buy.transform;
        button.anchorMin = new Vector2(1f, 0f);
        button.anchorMax = button.pivot = Vector2.one;
        button.anchoredPosition = Vector2.zero;
        button.sizeDelta = new Vector2(LevelButtonWidth, 0f);
        CurrencyIcon(buy.transform);
        return strip.gameObject;
    }

    private static TMP_Text LevelLine(Transform strip, string name, string textName)
    {
        RectTransform line = Tight(UiBlocks.Cell(strip, name, UiPalette.Paper));
        TMP_Text text = Small(line, string.Empty, textName);
        text.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        return text;
    }

    private static void CurrencyIcon(Transform parent)
    {
        Image icon = Rect("Currency icon", parent).AddComponent<Image>();
        icon.color = UiPalette.Ink;
        icon.raycastTarget = false;
        icon.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        RectTransform rect = icon.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(1f, .5f);
        rect.anchoredPosition = new Vector2(-UiBlocks.Padding, 0f);
        rect.sizeDelta = Vector2.one * CurrencyIconSize;
        rect.localRotation = Quaternion.Euler(0f, 0f, 45f);
    }

    private static GameObject LockLabel(Transform card, string text)
    {
        RectTransform row = Tight(UiBlocks.Cell(card, "Lock", UiPalette.Unknown));
        PinToBottom(row);
        Small(row, text, "Label").gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        return row.gameObject;
    }

    private static TMP_Text Small(Transform parent, string value, string name)
    {
        TMP_Text text = UiBlocks.Label(parent, value, UiBlocks.SmallSize);
        text.name = name;
        text.enableWordWrapping = true;
        return text;
    }

    private GameObject Projectile(Sprite sprite, Color color)
    {
        Image image = Rect("Projectile", transform).AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image.gameObject;
    }

    private static void FitBeamPreview(GameObject preview)
    {
        RectTransform rect = (RectTransform)preview.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.one * BeamPreviewSize;
        UiBlocks.Hairline(preview);
    }

    private GameObject AppearancePrefab(string heroName)
    {
        if (heroName == "Developer") return developerAppearancePrefab;
        if (heroName == "Politician") return politicianAppearancePrefab;
        return null;
    }

    public static void ApplyPortrait(Transform portrait, Sprite sprite)
    {
        if (!portrait || !sprite) return;

        Image image = portrait.GetComponent<Image>();
        if (image)
        {
            image.sprite = sprite;
            return;
        }

        RawImage rawImage = portrait.GetComponent<RawImage>();
        if (!rawImage) return;
        rawImage.texture = sprite.texture;
        Rect rect = sprite.textureRect;
        rawImage.uvRect = new Rect(rect.x / sprite.texture.width,
            rect.y / sprite.texture.height, rect.width / sprite.texture.width,
            rect.height / sprite.texture.height);
    }

    private void LevelHero(string heroName)
    {
        if (!upgradesPanel.gameSetup.TryLevelUp(HeroLevels.Kind, heroName)) return;
        ProgressPersistence.SaveProgression(upgradesPanel.gameSetup);
        RefreshUi();
    }

    private void LevelWeapon(string weaponName)
    {
        if (!upgradesPanel.gameSetup.TryLevelUp(WeaponLevels.Kind, weaponName)) return;
        ProgressPersistence.SaveProgression(upgradesPanel.gameSetup);
        RefreshUi();
    }

    private void LevelItem(string item)
    {
        if (!upgradesPanel.gameSetup.TryLevelUp(ItemLevels.Kind, item)) return;
        ProgressPersistence.SaveProgression(upgradesPanel.gameSetup);
        RefreshUi();
    }

    public static string HeroKitText(HeroCalibration hero)
    {
        string perk = string.IsNullOrWhiteSpace(hero.heroPerkText) ? "—" : hero.heroPerkText;
        int bonus = Mathf.RoundToInt(hero.homeSchoolBonus * 100f);
        return $"<b>HERO PERK</b>  {perk}\n" +
            $"<b>HOME</b>  {hero.homeSchool} +{bonus}%\n" +
            $"<b>BANNED</b>  {hero.bannedSchool} — {hero.jokeLine}";
    }

    private void RefreshUi()
    {
        if (!initialized) return;
        GameSetup setup = upgradesPanel.gameSetup;
        bool hasItemsStep = HasUnlockedItemsStep(setup);
        passivePanel.SetActive(hasItemsStep);
        weaponClose.SetActive(!hasItemsStep);
        LayoutColumns(hasItemsStep);
        upgradesPanelObject.SetActive(false);
        startButton.interactable = !string.IsNullOrEmpty(hero) && CanEquip(weapon);
        walletText.text = "Currency " + setup.upgrades;

        HeroCalibration[] heroes = Calibration.Current.heroes;
        for (int i = 0; i < heroCards.Length; i++)
        {
            string heroName = heroes[i].name;
            bool unlocked = setup.IsHeroUnlocked(heroName);
            if (!unlocked && hero == heroName) hero = null;
            Card card = heroCards[i];
            RefreshCard(card, heroName, unlocked, unlocked && heroName == hero, unlocked, UiPalette.Hero);
            card.description.text = unlocked ? HeroCardDescription(heroes[i]) : string.Empty;
            AreaIconText.Apply(card.description, unlocked && AreaScaling.UsesHero(heroName));
            card.schools.SetActive(unlocked);
            card.joke.gameObject.SetActive(unlocked);
            RefreshLevelStrip(card, setup.LevelOf(HeroLevels.Kind, heroName), unlocked, setup.upgrades,
                value => HeroLevels.NextDescription(heroName, value));
        }
        for (int i = 0; i < weaponCards.Length; i++)
        {
            string item = Weapons[i];
            bool unlocked = setup.IsItemUnlocked(item);
            Card card = weaponCards[i];
            RefreshCard(card, item, unlocked, unlocked && item == weapon, CanEquip(item), UiPalette.Weapon);
            card.description.text = unlocked ? WeaponCardDescription(item) : string.Empty;
            AreaIconText.Apply(card.description, unlocked && AreaScaling.UsesLoadout(item));
            card.facts.gameObject.SetActive(unlocked);
            card.facts.text = unlocked ? WeaponFacts(item) : string.Empty;
            RefreshLevelStrip(card, setup.LevelOf(WeaponLevels.Kind, item), unlocked, setup.upgrades,
                value => WeaponLevelDescription(item, value));
        }
        for (int i = 0; i < passiveCards.Length; i++)
        {
            string item = Loadout.PassiveItems[i];
            bool unlocked = setup.IsItemUnlocked(item);
            Card card = passiveCards[i];
            bool picked = item == passiveItem || item == passiveItemSlot3;
            RefreshCard(card, item, unlocked, unlocked && picked, unlocked, UiPalette.Item);
            card.description.gameObject.SetActive(unlocked);
            card.description.text = ItemCardDescription(item);
            AreaIconText.Apply(card.description, unlocked && AreaScaling.UsesLoadout(item));
            RefreshLevelStrip(card, setup.LevelOf(ItemLevels.Kind, item),
                unlocked && ItemLevels.IsSupported(item), setup.upgrades,
                value => ItemLevels.NextDescription(item, value));
        }

        PutUnlockedCardsFirst(heroCards, index => setup.IsHeroUnlocked(heroes[index].name));
        PutUnlockedCardsFirst(weaponCards, index => setup.IsItemUnlocked(Weapons[index]));
        PutUnlockedCardsFirst(passiveCards, index => setup.IsItemUnlocked(Loadout.PassiveItems[index]));

        bool slot3Unlocked = setup.IsThirdPassiveSlotUnlocked;
        if (!slot3Unlocked) passiveItemSlot3 = null;
        int selectedCount = (string.IsNullOrEmpty(passiveItem) ? 0 : 1) +
            (string.IsNullOrEmpty(passiveItemSlot3) ? 0 : 1);
        itemSlotsBox.SetActive(hasItemsStep);
        itemSlotsText.text = $"Item slots {selectedCount} / {(slot3Unlocked ? 2 : 1)}";
        RefreshPickedChips();
        MakeCardsEqualHeight();
    }

    private static void RefreshCard(Card card, string name, bool unlocked, bool picked, bool interactable,
        Color pickedFill)
    {
        card.button.interactable = interactable;
        card.button.gameObject.SetActive(true);
        card.button.targetGraphic.color = !unlocked ? UiPalette.Unknown
            : picked ? pickedFill : UiPalette.Card;
        card.name.text = Concealed(name, unlocked);
        card.artwork.SetActive(unlocked);
        card.question.SetActive(!unlocked);
        card.lockLabel.SetActive(!unlocked);
    }

    public static bool HasUnlockedItemsStep(GameSetup setup)
    {
        if (!setup) return false;
        foreach (string item in Loadout.PassiveItems)
            if (setup.IsItemUnlocked(item)) return true;
        return false;
    }

    private void MakeCardsEqualHeight()
    {
        Card[] all = heroCards.Concat(weaponCards).Concat(passiveCards).ToArray();
        foreach (GameObject column in new[] { heroPanel, weaponPanel, passivePanel })
            LayoutRebuilder.ForceRebuildLayoutImmediate(column.GetComponent<ScrollRect>().content);
        foreach (Card card in heroCards) PlaceSchools(card);
        float tallest = all.Max(CardHeight);
        foreach (Card card in all)
            card.button.GetComponent<LayoutElement>().minHeight = tallest;
        foreach (GameObject column in new[] { heroPanel, weaponPanel, passivePanel })
            LayoutRebuilder.ForceRebuildLayoutImmediate(column.GetComponent<ScrollRect>().content);
    }

    private static float CardHeight(Card card)
    {
        RectTransform about = (RectTransform)card.button.transform.Find("About text");
        RectTransform bottom = (RectTransform)(card.levelStrip.activeSelf
            ? card.levelStrip.transform : card.lockLabel.transform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(about);
        LayoutRebuilder.ForceRebuildLayoutImmediate(bottom);
        float schools = card.schools && card.schools.activeSelf
            ? ((RectTransform)card.schools.transform).rect.height + UiBlocks.Gap : 0f;
        return Mathf.Ceil(UiBlocks.Gap + Mathf.Max(ModelSize, about.rect.height) + UiBlocks.Gap + schools +
            bottom.rect.height + UiBlocks.Gap);
    }

    private static string HeroCardDescription(HeroCalibration values)
    {
        switch (values.name)
        {
            case "Dibeblos": return "Stand still to fire faster. Hold it and glow like a tiny sun.";
            case "Druid": return "Turns a random mob into a sheep. Sheep take double damage.";
            case "Welder": return "A shield blocks one hit and pops, pushing mobs away.";
            case "Virus": return "Dashes on Space. Half the hitbox.";
            case "Developer": return "A rubber duck marks a mob: hits on it always crit.";
            case "Politician": return "The first mob that touches you switches sides.";
            default: return values.heroPerkText;
        }
    }

    private static string WeaponCardDescription(string item)
    {
        switch (item)
        {
            case Loadout.Beam: return "Fast straight shot.";
            case Loadout.DogLauncher: return "Bites a mob, then fetches a second one.";
            case Loadout.Laser: return "Pierces two mobs, weaker on each.";
            case Loadout.PlasmaGrenade: return "Explodes on hit, hurting every mob nearby.";
            case Loadout.Binzooka: return "A wheelie bin ploughs through two mobs and sends them flying.";
            default: return string.Empty;
        }
    }

    private static string ItemCardDescription(string item)
    {
        switch (item)
        {
            case Loadout.Feather: return "Caps how hard one hit can hurt. Dash goes twice as far.";
            case Loadout.VampireFangs: return "Hits heal you. No other healing works.";
            case Loadout.MagicMirror: return "Doubles your projectiles; mirrored shots hit softer.";
            case Loadout.PlotArmor: return "Survive a lethal hit at 1 HP.";
            case Loadout.GreedyWig: return "Gems are worth more XP, but vanish if ignored.";
            case Loadout.PetRock: return "Rocks circle you, bonking mobs away.";
            default: return string.Empty;
        }
    }

    private static string WeaponFacts(string item)
    {
        WeaponCalibration values = Calibration.Current.Weapon(item);
        string range = values.range.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        float seconds = item == Loadout.PlasmaGrenade
            ? WeaponLevels.Cooldown(item, Calibration.Current.levels.minimum)
            : values.cooldown;
        string cooldown = seconds.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        return $"Range {range} · every {cooldown} s";
    }

    private static string WeaponLevelDescription(string item, int level)
    {
        string value = WithoutLevelPrefix(WeaponLevels.NextDescription(item, level));
        return level == Calibration.Current.levels.minimum && value.StartsWith("+0% damage",
            StringComparison.Ordinal) ? string.Empty : value;
    }

    private static void RefreshLevelStrip(Card card, int level, bool canLevel, int wallet,
        Func<int, string> descriptionAtLevel)
    {
        card.levelStrip.SetActive(canLevel);
        if (!canLevel) return;
        int maximum = Calibration.Current.levels.maximum;
        bool maxed = level >= maximum;
        int cost = HeroLevels.CostForLevel(level);
        string now = WithoutLevelPrefix(descriptionAtLevel(level));
        card.now.text = string.IsNullOrEmpty(now) ? $"Lvl {level}/{maximum}" : $"Lvl {level}/{maximum} · {now}";
        card.next.text = maxed
            ? "Fully upgraded"
            : $"Next: {level + 1} · {WithoutLevelPrefix(descriptionAtLevel(level + 1))}";
        bool affordable = !maxed && wallet >= cost;
        card.levelUp.GetComponentInChildren<TMP_Text>().text = maxed ? "MAX" : "+ " + cost;
        card.levelUp.transform.Find("Currency icon").gameObject.SetActive(!maxed);
        UiBlocks.Fill(card.levelUp, affordable ? UiPalette.Pink : UiPalette.Unknown);
        card.levelUp.interactable = affordable;
    }

    private void RefreshPickedChips()
    {
        for (int i = pickedChips.childCount - 1; i >= 0; i--)
        {
            GameObject child = pickedChips.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        foreach ((string picked, Color fill) in new[]
                 {
                     (hero, UiPalette.Hero), (weapon, UiPalette.Weapon),
                     (passiveItem, UiPalette.Item), (passiveItemSlot3, UiPalette.Item)
                 })
            if (!string.IsNullOrWhiteSpace(picked))
                UiBlocks.Label(UiBlocks.Cell(pickedChips, "Picked " + picked, fill), picked);
    }

    private void LayoutColumns(bool showItems)
    {
        GameObject[] columns = showItems
            ? new[] { heroPanel, weaponPanel, passivePanel }
            : new[] { heroPanel, weaponPanel };
        float gap = UiBlocks.Padding;
        float width = (Area.x - gap * (columns.Length - 1)) / columns.Length;
        float height = Area.y - FooterHeight - UiBlocks.Gap;
        for (int i = 0; i < columns.Length; i++)
        {
            RectTransform rect = (RectTransform)columns[i].transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(-Area.x / 2f + width / 2f + i * (width + gap),
                Area.y / 2f - height / 2f);
        }
    }

    private static void PutUnlockedCardsFirst(Card[] cards, Func<int, bool> isUnlocked)
    {
        int sibling = 0;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < cards.Length; i++)
                if (isUnlocked(i) == (pass == 0))
                    cards[i].button.transform.SetSiblingIndex(sibling++);
    }

    public static string ProgressionText(Func<int, string> descriptionAtLevel, int level)
    {
        string current = WithoutLevelPrefix(descriptionAtLevel(level));
        if (level >= Calibration.Current.levels.maximum) return current;
        return current + "\nNext: " + WithoutLevelPrefix(descriptionAtLevel(level + 1));
    }

    public static string LevelBadge(int level) =>
        $"LEVEL {level}/{Calibration.Current.levels.maximum}";

    public static string UpgradeText(Func<int, string> descriptionAtLevel, int level) =>
        level >= Calibration.Current.levels.maximum
            ? "MAXED OUT"
            : WithoutLevelPrefix(descriptionAtLevel(level + 1));

    private static string WithoutLevelPrefix(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        int separator = value.IndexOf(": ", StringComparison.Ordinal);
        return separator < 0 ? value : value.Substring(separator + 2);
    }

    private bool CanEquip(string item)
    {
        return Loadout.CanEquip(hero, item, upgradesPanel.gameSetup);
    }

    public static string Concealed(string text, bool unlocked) => unlocked ? text : "???";

    public static SoundEffect SoundForWeapon(string item)
    {
        switch (item)
        {
            case Loadout.DogLauncher: return SoundEffect.DruidAttack;
            case Loadout.Laser: return SoundEffect.DibeblosAttack;
            case Loadout.PlasmaGrenade: return SoundEffect.PlasmaGrenadeBlast;
            case Loadout.Binzooka: return SoundEffect.BazookaShot;
            default: return SoundEffect.NormalAttack;
        }
    }

    public static SoundEffect SoundForHeroPick() => SoundEffect.MenuClick;

    private static Sprite ProjectileSprite(GameObject prefab, string weapon)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        if (renderer && renderer.sprite) return renderer.sprite;
        return weapon == Loadout.Binzooka ? BinzookaArt.Sprite : null;
    }

    private static Color ProjectileColor(GameObject prefab)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return renderer ? renderer.color : UiPalette.Card;
    }

    private static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
    }

    private static GameObject Rect(string objectName, Transform parent)
    {
        GameObject gameObject = new GameObject(objectName, typeof(RectTransform));
        gameObject.layer = 5;
        RectTransform rect = (RectTransform)gameObject.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        return gameObject;
    }
}
