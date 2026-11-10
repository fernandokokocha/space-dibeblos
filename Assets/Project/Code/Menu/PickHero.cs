using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    private const float CardHeight = 198f;
    private const float LevelHeight = 76f;
    private const float ModelSize = 100f;
    private const float ThinBorder = 3f;
    private const float HeroModelScale = 1.45f;

    public event Action<string, string, string, string> OnLoadoutConfirmed;
    public event Action OnBackRequested;

    public GameObject beamProjectilePrefab;
    public GameObject dogProjectilePrefab;
    public GameObject laserProjectilePrefab;
    public GameObject plasmaGrenadeProjectilePrefab;
    public GameObject beamWeaponPrefab;
    public GameObject dogWeaponPrefab;
    public GameObject laserWeaponPrefab;
    public GameObject plasmaGrenadeWeaponPrefab;
    public GameObject developerAppearancePrefab;
    public GameObject politicianAppearancePrefab;

    private readonly Color heroColor = new Color32(92, 218, 255, 255);
    private readonly Color weaponColor = new Color32(255, 194, 74, 255);
    private readonly Color upgradeColor = new Color32(240, 166, 195, 255);
    private readonly Color passiveColor = new Color32(199, 126, 255, 255);

    private string hero;
    private string weapon;
    private string passiveItem;
    private string passiveItemSlot3;
    private bool initialized;
    private AudioSource audio;
    private GameObject heroPanel;
    private GameObject weaponPanel;
    private GameObject upgradesPanelObject;
    private GameObject passivePanel;
    private UpgradesPanel upgradesPanel;
    private Button rightButton;
    private Button[] heroButtons;
    private Button[] heroLevelButtons;
    private TMP_Text[] heroLevelButtonTexts;
    private TMP_Text[] heroNameTexts;
    private TMP_Text[] heroDescriptionTexts;
    private TMP_Text[] heroHomeTexts;
    private TMP_Text[] heroBannedTexts;
    private TMP_Text[] heroJokeTexts;
    private GameObject[] heroSchoolRows;
    private TMP_Text[] heroUpgradeTexts;
    private GameObject[] heroPortraits;
    private GameObject[] heroQuestions;
    private GameObject[] heroLockLabels;
    private Button[] weaponButtons;
    private Button[] weaponLevelButtons;
    private TMP_Text[] weaponLevelButtonTexts;
    private TMP_Text[] weaponNameTexts;
    private TMP_Text[] weaponDescriptionTexts;
    private TMP_Text[] weaponUpgradeTexts;
    private TMP_Text[] weaponFactTexts;
    private GameObject[] weaponQuestions;
    private Button[] passiveButtons;
    private Button[] passiveLevelButtons;
    private TMP_Text[] passiveLevelButtonTexts;
    private TMP_Text[] passiveNameTexts;
    private TMP_Text[] passiveSlotLabels;
    private GameObject[] weaponLockLabels;
    private GameObject[] passiveLockLabels;
    private GameObject[] weaponPreviews;
    private GameObject[] passiveIcons;
    private TMP_Text[] passiveDescriptions;
    private TMP_Text[] passiveUpgradeTexts;
    private GameObject[] passiveQuestions;
    private TMP_Text passiveHeading;
    private TMP_Text walletText;
    private GameObject itemSlotsBox;
    private TMP_Text itemSlotsText;
    private Transform pickedChips;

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
        hero = upgradesPanel.gameSetup.IsHeroUnlocked("Druid") ? "Druid" : GameSetup.StartingHeroes[0];
        weapon = upgradesPanel.gameSetup.IsItemUnlocked(Loadout.Beam) ? Loadout.Beam : null;
        ConfigureHeroPanel();
        CreateWeaponPanel();
        CreatePassivePanel();
        CreateChrome();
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

    private void CreatePassivePanel()
    {
        passivePanel = Rect("Items step", transform, Vector2.zero, Vector2.zero);

        passiveButtons = new Button[Loadout.PassiveItems.Length];
        passiveLevelButtons = new Button[Loadout.PassiveItems.Length];
        passiveLevelButtonTexts = new TMP_Text[Loadout.PassiveItems.Length];
        passiveNameTexts = new TMP_Text[Loadout.PassiveItems.Length];
        passiveSlotLabels = new TMP_Text[Loadout.PassiveItems.Length];
        passiveLockLabels = new GameObject[Loadout.PassiveItems.Length];
        passiveIcons = new GameObject[Loadout.PassiveItems.Length];
        passiveDescriptions = new TMP_Text[Loadout.PassiveItems.Length];
        passiveUpgradeTexts = new TMP_Text[Loadout.PassiveItems.Length];
        passiveQuestions = new GameObject[Loadout.PassiveItems.Length];
        for (int i = 0; i < Loadout.PassiveItems.Length; i++)
        {
            string item = Loadout.PassiveItems[i];
            Vector2 position = new Vector2(i % 2 == 0 ? -117 : 117, 118 - (i / 2) * 118);
            Button button = CreateButton(string.Empty, passivePanel.transform, position,
                new Vector2(220, 108), Color.white, Color.black);
            button.name = "Button " + item;
            button.onClick.AddListener(() => SelectPassive(item));

            GameObject iconObject = Rect("Icon", button.transform, Vector2.zero, new Vector2(64, 64));
            Image icon = iconObject.AddComponent<Image>();
            icon.sprite = Resources.Load<Sprite>(Loadout.PassiveIcon(item));
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            passiveIcons[i] = iconObject;

            TMP_Text name = Text(item.ToUpperInvariant(), button.transform, Vector2.zero,
                Vector2.zero, 24, Color.black);
            name.gameObject.name = "Name";
            name.alignment = TextAlignmentOptions.MidlineLeft;
            name.enableAutoSizing = false;
            passiveNameTexts[i] = name;
            TMP_Text description = Text(string.Empty, button.transform,
                Vector2.zero, Vector2.zero, 18, new Color32(42, 45, 58, 255));
            description.gameObject.name = "Effect";
            description.alignment = TextAlignmentOptions.MidlineLeft;
            description.enableWordWrapping = true;
            description.enableAutoSizing = false;
            passiveDescriptions[i] = description;
            Button levelButton;
            TMP_Text levelText;
            TMP_Text nextText;
            CreateLevelStrip(button.transform, item, () => LevelItem(item), out levelButton,
                out levelText, out nextText);
            passiveLevelButtons[i] = levelButton;
            passiveLevelButtonTexts[i] = levelText;
            nextText.gameObject.name = "Upgrade effect";
            passiveUpgradeTexts[i] = nextText;
            TMP_Text slot = Text(string.Empty, button.transform, Vector2.zero, Vector2.zero, 1, Color.clear);
            passiveSlotLabels[i] = slot;
            passiveQuestions[i] = CreateModelBox(button.transform, iconObject);
            LayoutAboutStack(button.transform, name, description);
            passiveLockLabels[i] = LockLabel(button.transform, "Found in a chest");
            passiveButtons[i] = button;
        }
        passiveHeading = MakeScrollableColumn(passivePanel, "ITEMS", passiveColor, passiveButtons);
    }

    private void LevelItem(string item)
    {
        if (!upgradesPanel.gameSetup.TryLevelUp(ItemLevels.Kind, item)) return;
        ProgressPersistence.SaveProgression(upgradesPanel.gameSetup);
        RefreshUi();
    }

    private void ConfigureHeroPanel()
    {
        RectTransform panel = heroPanel.GetComponent<RectTransform>();
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
        panel.anchoredPosition = new Vector2(-142, -8);
        panel.sizeDelta = new Vector2(500, 455);
        HeroCalibration[] heroes = Calibration.Current.heroes;
        heroButtons = new Button[heroes.Length];
        heroLevelButtons = new Button[heroes.Length];
        heroLevelButtonTexts = new TMP_Text[heroes.Length];
        heroNameTexts = new TMP_Text[heroes.Length];
        heroDescriptionTexts = new TMP_Text[heroes.Length];
        heroHomeTexts = new TMP_Text[heroes.Length];
        heroBannedTexts = new TMP_Text[heroes.Length];
        heroJokeTexts = new TMP_Text[heroes.Length];
        heroSchoolRows = new GameObject[heroes.Length];
        heroUpgradeTexts = new TMP_Text[heroes.Length];
        heroPortraits = new GameObject[heroes.Length];
        heroQuestions = new GameObject[heroes.Length];
        heroLockLabels = new GameObject[heroes.Length];
        Transform template = heroPanel.transform.Find("Button Virus");
        foreach (HeroCalibration values in heroes)
        {
            if (heroPanel.transform.Find("Button " + values.name)) continue;
            GameObject card = Instantiate(template.gameObject, heroPanel.transform);
            card.name = "Button " + values.name;
        }
        for (int i = 0; i < heroes.Length; i++)
        {
            string captured = heroes[i].name;
            Transform card = heroPanel.transform.Find("Button " + captured);
            heroButtons[i] = card.GetComponent<Button>();
            heroButtons[i].onClick.RemoveAllListeners();
            heroButtons[i].onClick.AddListener(() => Pick(captured));
            RectTransform rect = card.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(239, CardHeight);

            RectTransform portrait = card.Find("Pic").GetComponent<RectTransform>();
            heroPortraits[i] = portrait.gameObject;
            GameObject appearancePrefab = AppearancePrefab(captured);
            SpriteRenderer appearanceRenderer = appearancePrefab
                ? appearancePrefab.GetComponent<SpriteRenderer>()
                : null;
            if (appearanceRenderer)
                ApplyPortrait(portrait, appearanceRenderer.sprite);

            Transform nameObject = card.Find("Class") ?? card.Find("Name");
            TMP_Text heroName = nameObject.GetComponent<TMP_Text>();
            heroName.gameObject.name = "Name";
            heroNameTexts[i] = heroName;
            heroName.fontSize = 24f;
            heroName.enableAutoSizing = false;
            heroName.fontStyle = FontStyles.Bold;
            heroName.alignment = TextAlignmentOptions.MidlineLeft;

            Transform tagline = card.Find("Desc") ?? card.Find("Effect");
            if (tagline)
            {
                TMP_Text text = tagline.GetComponent<TMP_Text>();
                tagline.gameObject.name = "Effect";
                heroDescriptionTexts[i] = text;
                text.text = string.Empty;
                text.fontSize = 18f;
                text.enableAutoSizing = false;
                text.fontStyle = FontStyles.Normal;
                text.alignment = TextAlignmentOptions.TopLeft;
                text.lineSpacing = 2f;
                text.enableWordWrapping = true;
                text.color = new Color32(35, 38, 50, 255);
                tagline.gameObject.SetActive(true);
            }
            heroSchoolRows[i] = CreateSchoolRow(card, heroes[i], out heroHomeTexts[i],
                out heroBannedTexts[i]);
            heroJokeTexts[i] = Text(heroes[i].jokeLine, card, Vector2.zero, Vector2.zero,
                17f, new Color32(92, 83, 108, 255));
            heroJokeTexts[i].gameObject.name = "Joke";
            heroJokeTexts[i].fontStyle = FontStyles.Italic;
            heroJokeTexts[i].enableWordWrapping = false;
            heroJokeTexts[i].overflowMode = TextOverflowModes.Overflow;
            Button levelButton;
            TMP_Text levelText;
            TMP_Text upgrade;
            CreateLevelStrip(card, captured, () => LevelHero(captured), out levelButton,
                out levelText, out upgrade);
            heroLevelButtons[i] = levelButton;
            heroLevelButtonTexts[i] = levelText;
            heroUpgradeTexts[i] = upgrade;
            heroQuestions[i] = CreateModelBox(card, portrait.gameObject, true);
            LayoutAboutStack(card, heroName, heroDescriptionTexts[i], heroSchoolRows[i].transform,
                heroJokeTexts[i]);
            heroLockLabels[i] = LockLabel(card, "Held by Solbebid");
        }
        MakeScrollableColumn(heroPanel, "HERO", heroColor, heroButtons);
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

    public static string HeroKitText(HeroCalibration hero)
    {
        string perk = string.IsNullOrWhiteSpace(hero.heroPerkText) ? "—" : hero.heroPerkText;
        int bonus = Mathf.RoundToInt(hero.homeSchoolBonus * 100f);
        return $"<b>HERO PERK</b>  {perk}\n" +
            $"<b>HOME</b>  {hero.homeSchool} +{bonus}%\n" +
            $"<b>BANNED</b>  {hero.bannedSchool} — {hero.jokeLine}";
    }

    private void CreateWeaponPanel()
    {
        weaponPanel = Rect("Weapon step", transform, Vector2.zero, Vector2.zero);
        string[] items = { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade };
        GameObject[] projectiles = { beamProjectilePrefab, dogProjectilePrefab, laserProjectilePrefab, plasmaGrenadeProjectilePrefab };
        weaponButtons = new Button[items.Length];
        weaponLevelButtons = new Button[items.Length];
        weaponLevelButtonTexts = new TMP_Text[items.Length];
        weaponNameTexts = new TMP_Text[items.Length];
        weaponDescriptionTexts = new TMP_Text[items.Length];
        weaponUpgradeTexts = new TMP_Text[items.Length];
        weaponFactTexts = new TMP_Text[items.Length];
        weaponLockLabels = new GameObject[items.Length];
        weaponPreviews = new GameObject[items.Length];
        weaponQuestions = new GameObject[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            int index = i;
            Vector2 position = new Vector2(i % 2 == 0 ? -117 : 117, i < 2 ? 82 : -108);
            Button button = CreateButton(items[i].ToUpperInvariant(), weaponPanel.transform, position,
                new Vector2(220, 178), Color.white, Color.black);
            button.name = "Button " + items[i];
            TMP_Text weaponName = button.GetComponentInChildren<TMP_Text>();
            weaponName.gameObject.name = "Name";
            weaponName.fontSize = 24;
            weaponName.fontStyle = FontStyles.Bold;
            weaponNameTexts[i] = weaponName;
            weaponPreviews[i] = ProjectilePreview(button.transform, ProjectileSprite(projectiles[i]),
                items[i] == Loadout.Laser ? (Color)new Color32(0, 225, 255, 255) : ProjectileColor(projectiles[i]));
            weaponName.enableAutoSizing = false;
            weaponName.alignment = TextAlignmentOptions.MidlineLeft;
            TMP_Text description = Text(string.Empty, button.transform, Vector2.zero,
                Vector2.zero, 18, new Color32(42, 45, 58, 255));
            description.gameObject.name = "Effect";
            description.alignment = TextAlignmentOptions.MidlineLeft;
            description.enableWordWrapping = true;
            description.enableAutoSizing = false;
            weaponDescriptionTexts[i] = description;
            button.onClick.AddListener(() => SelectWeapon(items[index]));
            string captured = items[i];
            weaponButtons[i] = button;
            weaponFactTexts[i] = Text(string.Empty, button.transform, Vector2.zero, Vector2.zero,
                17f, new Color32(92, 83, 108, 255));
            weaponFactTexts[i].gameObject.name = "Weapon facts";
            weaponFactTexts[i].alignment = TextAlignmentOptions.MidlineLeft;
            Button levelButton;
            TMP_Text levelText;
            TMP_Text upgrade;
            CreateLevelStrip(button.transform, captured, () => LevelWeapon(captured), out levelButton,
                out levelText, out upgrade);
            weaponLevelButtons[i] = levelButton;
            weaponLevelButtonTexts[i] = levelText;
            weaponUpgradeTexts[i] = upgrade;
            weaponQuestions[i] = CreateModelBox(button.transform, weaponPreviews[i]);
            if (items[i] == Loadout.Beam)
                FitBeamPreview(weaponPreviews[i]);
            LayoutAboutStack(button.transform, weaponName, description, weaponFactTexts[i].transform);
            weaponLockLabels[i] = LockLabel(button.transform, "Found in a chest");
        }
        MakeScrollableColumn(weaponPanel, "WEAPON", weaponColor, weaponButtons);
    }

    private void LevelWeapon(string weaponName)
    {
        if (!upgradesPanel.gameSetup.TryLevelUp(WeaponLevels.Kind, weaponName)) return;
        ProgressPersistence.SaveProgression(upgradesPanel.gameSetup);
        RefreshUi();
    }

    private void CreateChrome()
    {
        GameObject footer = Rect("Loadout footer", transform, new Vector2(0, -474), new Vector2(1828, 84));
        StylePanel(footer, Color.white);
        pickedChips = Rect("Picked chips", footer.transform, new Vector2(-300, 0), new Vector2(1160, 62)).transform;

        itemSlotsBox = Rect("Item slots", footer.transform, new Vector2(387, 0), new Vector2(190, 48));
        StylePanel(itemSlotsBox, passiveColor, ThinBorder);
        itemSlotsText = Text(string.Empty, itemSlotsBox.transform, Vector2.zero, new Vector2(178, 42),
            18, new Color32(28, 28, 36, 255));
        itemSlotsText.fontStyle = FontStyles.Bold;

        GameObject wallet = Rect("Currency", footer.transform, new Vector2(587, 0), new Vector2(190, 48));
        StylePanel(wallet, upgradeColor, ThinBorder);
        walletText = Text(string.Empty, wallet.transform, new Vector2(-10f, 0f), new Vector2(156, 42), 18,
            new Color32(28, 28, 36, 255));
        walletText.fontStyle = FontStyles.Bold;
        CreateCurrencyIcon(wallet.transform, new Vector2(72f, 0f), 12f);

        rightButton = CreateButton("START RUN", footer.transform, new Vector2(797, 0), new Vector2(210, 62),
            new Color32(250, 205, 72, 255), Color.black);
        StylePanel(rightButton.gameObject, new Color32(250, 205, 72, 255), ThinBorder);
        TMP_Text startText = rightButton.GetComponentInChildren<TMP_Text>();
        startText.fontStyle = FontStyles.Bold;
        startText.fontSize = 30f;
        startText.enableAutoSizing = false;
        rightButton.onClick.AddListener(NextStep);

        Button close = CreateButton("×", transform, new Vector2(899, 505), new Vector2(58, 58),
            new Color32(240, 166, 195, 255), new Color32(28, 28, 36, 255));
        StylePanel(close.gameObject, new Color32(240, 166, 195, 255), ThinBorder);
        TMP_Text closeText = close.GetComponentInChildren<TMP_Text>();
        closeText.fontSize = 34f;
        closeText.fontStyle = FontStyles.Bold;
        close.onClick.AddListener(() => OnBackRequested?.Invoke());
    }

    private void RefreshUi()
    {
        if (!initialized) return;
        bool hasItemsStep = HasUnlockedItemsStep(upgradesPanel.gameSetup);
        heroPanel.SetActive(true);
        weaponPanel.SetActive(true);
        passivePanel.SetActive(hasItemsStep);
        LayoutColumns(hasItemsStep);
        upgradesPanelObject.SetActive(false);
        rightButton.interactable = !string.IsNullOrEmpty(hero) && CanEquip(weapon);
        walletText.text = "CURRENCY  " + upgradesPanel.gameSetup.upgrades;
        HeroCalibration[] heroes = Calibration.Current.heroes;
        for (int i = 0; i < heroButtons.Length; i++)
        {
            string heroName = heroes[i].name;
            bool unlocked = upgradesPanel.gameSetup.IsHeroUnlocked(heroName);
            if (!unlocked && hero == heroName) hero = null;
            heroButtons[i].interactable = unlocked;
            SetCardState(heroButtons[i], unlocked, unlocked && heroName == hero, heroColor);
            int level = upgradesPanel.gameSetup.LevelOf(HeroLevels.Kind, heroName);
            heroNameTexts[i].text = Concealed(heroName.ToUpperInvariant(), unlocked);
            SetIntrinsicWidth(heroNameTexts[i], 32f);
            if (heroDescriptionTexts[i])
            {
                heroDescriptionTexts[i].text = unlocked ? HeroCardDescription(heroes[i]) : string.Empty;
                AreaIconText.Apply(heroDescriptionTexts[i], unlocked && AreaScaling.UsesHero(heroName));
            }
            heroSchoolRows[i].SetActive(unlocked);
            heroJokeTexts[i].gameObject.SetActive(unlocked);
            heroHomeTexts[i].text = heroes[i].homeSchool.ToUpperInvariant();
            heroBannedTexts[i].text = heroes[i].bannedSchool.ToUpperInvariant();
            heroJokeTexts[i].text = heroes[i].jokeLine;
            SetIntrinsicWidth(heroJokeTexts[i]);
            SetModelState(heroPortraits[i], heroQuestions[i], unlocked);
            heroLockLabels[i].SetActive(!unlocked);
            RefreshLevelStrip(heroLevelButtons[i], heroLevelButtonTexts[i], heroUpgradeTexts[i],
                level, unlocked,
                upgradesPanel.gameSetup.upgrades, value => HeroLevels.NextDescription(heroName, value));
        }
        string[] items = { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade };
        for (int i = 0; i < weaponButtons.Length; i++)
        {
            weaponButtons[i].interactable = CanEquip(items[i]);
            bool unlocked = upgradesPanel.gameSetup.IsItemUnlocked(items[i]);
            weaponButtons[i].gameObject.SetActive(true);
            SetCardState(weaponButtons[i], unlocked, unlocked && items[i] == weapon, weaponColor);
            int level = upgradesPanel.gameSetup.LevelOf(WeaponLevels.Kind, items[i]);
            weaponNameTexts[i].text = Concealed(items[i].ToUpperInvariant(), unlocked);
            weaponDescriptionTexts[i].text = unlocked ? WeaponCardDescription(items[i]) : string.Empty;
            AreaIconText.Apply(weaponDescriptionTexts[i],
                unlocked && AreaScaling.UsesLoadout(items[i]));
            weaponFactTexts[i].gameObject.SetActive(unlocked);
            weaponFactTexts[i].text = unlocked ? WeaponFacts(items[i]) : string.Empty;
            SetModelState(weaponPreviews[i], weaponQuestions[i], unlocked);
            weaponLockLabels[i].SetActive(!unlocked);
            RefreshLevelStrip(weaponLevelButtons[i], weaponLevelButtonTexts[i], weaponUpgradeTexts[i],
                level, unlocked, upgradesPanel.gameSetup.upgrades,
                value => WeaponLevelDescription(items[i], value));
        }
        for (int i = 0; i < passiveButtons.Length; i++)
        {
            string passive = Loadout.PassiveItems[i];
            bool unlocked = upgradesPanel.gameSetup.IsItemUnlocked(passive);
            passiveButtons[i].gameObject.SetActive(true);
            passiveButtons[i].interactable = unlocked;
            bool inSlot2 = passive == passiveItem;
            bool inSlot3 = passive == passiveItemSlot3;
            SetCardState(passiveButtons[i], unlocked, unlocked && (inSlot2 || inSlot3), passiveColor);
            passiveSlotLabels[i].text = string.Empty;
            bool levelledItem = ItemLevels.IsSupported(passive);
            int level = upgradesPanel.gameSetup.LevelOf(ItemLevels.Kind, passive);
            passiveNameTexts[i].text = Concealed(passive.ToUpperInvariant(), unlocked);
            SetModelState(passiveIcons[i], passiveQuestions[i], unlocked);
            passiveDescriptions[i].gameObject.SetActive(unlocked);
            passiveDescriptions[i].text = ItemCardDescription(passive);
            AreaIconText.Apply(passiveDescriptions[i],
                unlocked && AreaScaling.UsesLoadout(passive));
            passiveLockLabels[i].SetActive(!unlocked);
            RefreshLevelStrip(passiveLevelButtons[i], passiveLevelButtonTexts[i], passiveUpgradeTexts[i],
                level, unlocked && levelledItem, upgradesPanel.gameSetup.upgrades,
                value => ItemLevels.NextDescription(passive, value));
        }
        PutUnlockedCardsFirst(heroButtons, index =>
            upgradesPanel.gameSetup.IsHeroUnlocked(heroes[index].name));
        PutUnlockedCardsFirst(weaponButtons, index =>
            upgradesPanel.gameSetup.IsItemUnlocked(items[index]));
        PutUnlockedCardsFirst(passiveButtons, index =>
            upgradesPanel.gameSetup.IsItemUnlocked(Loadout.PassiveItems[index]));
        ResizeCardsToContent();
        RelayoutVisibleCards(heroPanel);
        RelayoutVisibleCards(weaponPanel);
        RelayoutVisibleCards(passivePanel);
        bool slot3Unlocked = upgradesPanel.gameSetup.IsThirdPassiveSlotUnlocked;
        if (!slot3Unlocked) passiveItemSlot3 = null;
        int selectedCount = (string.IsNullOrEmpty(passiveItem) ? 0 : 1) +
            (string.IsNullOrEmpty(passiveItemSlot3) ? 0 : 1);
        int slotCount = slot3Unlocked ? 2 : 1;
        passiveHeading.text = "ITEMS";
        itemSlotsBox.SetActive(hasItemsStep);
        itemSlotsText.text = $"ITEM SLOTS  {selectedCount} / {slotCount}";
        LayoutFooter(hasItemsStep);
        RefreshPickedChips();
        PreventTextCropping();
    }

    public static bool HasUnlockedItemsStep(GameSetup setup)
    {
        if (!setup) return false;
        foreach (string item in Loadout.PassiveItems)
            if (setup.IsItemUnlocked(item)) return true;
        return false;
    }

    private void PreventTextCropping()
    {
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            text.enableAutoSizing = false;
            text.overflowMode = TextOverflowModes.Overflow;
        }
    }

    private void ResizeCardsToContent()
    {
        float contentHeight = ModelSize;
        foreach (Button[] cards in new[] { heroButtons, weaponButtons, passiveButtons })
        {
            foreach (Button card in cards)
            {
                RectTransform stack = card.transform.Find("About text") as RectTransform;
                if (!stack) continue;
                LayoutRebuilder.ForceRebuildLayoutImmediate(stack);
                contentHeight = Mathf.Max(contentHeight, LayoutUtility.GetPreferredHeight(stack));
            }
        }

        float height = Mathf.Ceil(12f + contentHeight + 10f + LevelHeight);
        foreach (Button[] cards in new[] { heroButtons, weaponButtons, passiveButtons })
        {
            foreach (Button card in cards)
            {
                RectTransform rect = card.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
            }
        }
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
            StringComparison.Ordinal) ? "no bonus yet" : value;
    }

    private static void RefreshLevelStrip(Button buy, TMP_Text now, TMP_Text next, int level,
        bool canLevel, int wallet, Func<int, string> descriptionAtLevel)
    {
        GameObject strip = buy.transform.parent.gameObject;
        strip.SetActive(canLevel);
        if (!canLevel) return;
        int maximum = Calibration.Current.levels.maximum;
        bool maxed = level >= maximum;
        int cost = HeroLevels.CostForLevel(level);
        now.text = $"Lvl {level}/{maximum} · {WithoutLevelPrefix(descriptionAtLevel(level))}";
        GameObject nowRow = now.transform.parent.gameObject;
        GameObject nextRow = next.transform.parent.gameObject;
        RectTransform nowRect = nowRow.GetComponent<RectTransform>();
        if (maxed)
        {
            nextRow.SetActive(true);
            nowRect.anchorMin = new Vector2(0f, .5f);
            next.text = "Fully upgraded";
            buy.GetComponentInChildren<TMP_Text>().text = "MAX";
            buy.transform.Find("Currency icon").gameObject.SetActive(false);
            buy.image.color = new Color32(238, 233, 240, 255);
            buy.interactable = false;
        }
        else
        {
            nextRow.SetActive(true);
            nowRect.anchorMin = new Vector2(0f, .5f);
            next.text = $"Next: {level + 1} · {WithoutLevelPrefix(descriptionAtLevel(level + 1))}";
            buy.GetComponentInChildren<TMP_Text>().text = "+ " + cost;
            buy.transform.Find("Currency icon").gameObject.SetActive(true);
            bool affordable = wallet >= cost;
            buy.image.color = affordable ? new Color32(240, 166, 195, 255) : new Color32(199, 191, 201, 255);
            buy.interactable = affordable;
        }
    }

    private static void SetCardState(Button card, bool unlocked, bool picked, Color color)
    {
        card.image.color = !unlocked ? new Color32(207, 201, 213, 255) :
            picked ? Color.Lerp(Color.white, color, .35f) : Color.white;
        Outline outline = card.GetComponent<Outline>();
        if (outline)
        {
            outline.effectColor = picked ? color : new Color32(28, 28, 36, 255);
            outline.effectDistance = picked ? new Vector2(8f, -8f) : new Vector2(ThinBorder, -ThinBorder);
            outline.useGraphicAlpha = false;
        }
        CanvasGroup group = card.GetComponent<CanvasGroup>();
        if (group) group.alpha = 1f;
    }

    private void RefreshPickedChips()
    {
        for (int i = pickedChips.childCount - 1; i >= 0; i--)
        {
            GameObject child = pickedChips.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        float x = -570f;
        AddPickedChip(hero, heroColor, ref x);
        AddPickedChip(weapon, weaponColor, ref x);
        AddPickedChip(passiveItem, passiveColor, ref x);
        AddPickedChip(passiveItemSlot3, passiveColor, ref x);
    }

    private void AddPickedChip(string value, Color color, ref float x)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        float width = Mathf.Max(110f, 30f + value.Length * 13f);
        GameObject chip = Rect("Picked " + value, pickedChips, new Vector2(x + width * .5f, 0f),
            new Vector2(width, 42f));
        StylePanel(chip, color, ThinBorder);
        TMP_Text label = Text(value.ToUpperInvariant(), chip.transform, Vector2.zero,
            new Vector2(width - 18f, 36f), 20f, new Color32(28, 28, 36, 255));
        label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = false;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Overflow;
        width = Mathf.Max(width, Mathf.Ceil(label.preferredWidth) + 30f);
        chip.GetComponent<RectTransform>().sizeDelta = new Vector2(width, 42f);
        chip.GetComponent<RectTransform>().anchoredPosition = new Vector2(x + width * .5f, 0f);
        label.rectTransform.sizeDelta = new Vector2(width - 18f, 36f);
        x += width + 10f;
    }

    private void LayoutFooter(bool showItems)
    {
        itemSlotsBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(387f, 0f);
    }

    private void LayoutColumns(bool showItems)
    {
        if (showItems)
        {
            float width = (1828f - 32f) / 3f;
            SetColumn(heroPanel, new Vector2(-width - 16f, 48f), new Vector2(width, 928f));
            SetColumn(weaponPanel, new Vector2(0f, 48f), new Vector2(width, 928f));
            SetColumn(passivePanel, new Vector2(width + 16f, 48f), new Vector2(width, 928f));
        }
        else
        {
            float width = (1828f - 16f) / 2f;
            SetColumn(heroPanel, new Vector2(-(width + 16f) * .5f, 48f), new Vector2(width, 928f));
            SetColumn(weaponPanel, new Vector2((width + 16f) * .5f, 48f), new Vector2(width, 928f));
        }
    }

    private static void SetColumn(GameObject column, Vector2 position, Vector2 size)
    {
        RectTransform rect = column.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        ScrollRect scroll = column.GetComponent<ScrollRect>();
        if (!scroll || !scroll.content) return;
        foreach (RectTransform card in scroll.content)
            card.sizeDelta = new Vector2(size.x - 70f, CardHeight);
    }

    private static void RelayoutVisibleCards(GameObject column)
    {
        ScrollRect scroll = column.GetComponent<ScrollRect>();
        if (!scroll || !scroll.content) return;
        float y = -12f;
        foreach (RectTransform card in scroll.content)
        {
            if (!card.gameObject.activeSelf) continue;
            card.anchoredPosition = new Vector2(0f, y);
            y -= card.sizeDelta.y + 12f;
        }
        scroll.content.sizeDelta = new Vector2(0f, Mathf.Max(0f, -y));
    }

    private static void PutUnlockedCardsFirst(Button[] cards, Func<int, bool> isUnlocked)
    {
        int sibling = 0;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < cards.Length; i++)
                if (isUnlocked(i) == (pass == 0))
                    cards[i].transform.SetSiblingIndex(sibling++);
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

    private static void FadeLockedCard(Button button, bool unlocked)
    {
        CanvasGroup group = button.GetComponent<CanvasGroup>();
        if (!group)
            group = button.gameObject.AddComponent<CanvasGroup>();
        group.alpha = unlocked ? 1f : .45f;
    }

    public static SoundEffect SoundForWeapon(string item)
    {
        switch (item)
        {
            case Loadout.DogLauncher: return SoundEffect.DruidAttack;
            case Loadout.Laser: return SoundEffect.DibeblosAttack;
            case Loadout.PlasmaGrenade: return SoundEffect.PlasmaGrenadeBlast;
            default: return SoundEffect.NormalAttack;
        }
    }

    public static SoundEffect SoundForHeroPick() => SoundEffect.MenuClick;

    private static TMP_Text MakeScrollableColumn(GameObject panel, string title, Color titleColor,
        Button[] cards)
    {
        StylePanel(panel, Color.white);
        GameObject heading = Rect(title + " heading", panel.transform, Vector2.zero, Vector2.zero);
        RectTransform headingRect = heading.GetComponent<RectTransform>();
        headingRect.anchorMin = new Vector2(0f, 1f);
        headingRect.anchorMax = new Vector2(1f, 1f);
        headingRect.pivot = new Vector2(.5f, 1f);
        headingRect.offsetMin = new Vector2(0f, -64f);
        headingRect.offsetMax = Vector2.zero;
        heading.AddComponent<Image>().color = titleColor;
        TMP_Text headingText = Text(title, heading.transform, Vector2.zero, Vector2.zero, 30,
            new Color32(28, 28, 36, 255));
        RectTransform textRect = headingText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(16f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
        headingText.fontStyle = FontStyles.Bold;
        headingText.alignment = TextAlignmentOptions.MidlineLeft;

        GameObject viewportObject = Rect("Viewport", panel.transform, Vector2.zero, Vector2.zero);
        RectTransform viewport = viewportObject.GetComponent<RectTransform>();
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(12f, 12f);
        viewport.offsetMax = new Vector2(-34f, -68f);
        viewportObject.AddComponent<RectMask2D>();

        GameObject contentObject = Rect("Cards", viewport, Vector2.zero, Vector2.zero);
        RectTransform content = contentObject.GetComponent<RectTransform>();
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(.5f, 1f);
        content.offsetMin = Vector2.zero;
        content.offsetMax = Vector2.zero;
        foreach (Button card in cards)
        {
            card.transform.SetParent(content, false);
            RectTransform rect = card.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, 1f);
            rect.sizeDelta = new Vector2(200f, CardHeight);
            Image image = card.image;
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            Outline outline = card.GetComponent<Outline>();
            if (!outline) outline = card.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color32(28, 28, 36, 255);
            outline.effectDistance = new Vector2(ThinBorder, -ThinBorder);
            outline.useGraphicAlpha = false;
        }
        ScrollRect scroll = panel.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.inertia = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        scroll.verticalScrollbar = CreateScrollbar(panel.transform, titleColor);
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        scroll.verticalScrollbarSpacing = 4f;
        return headingText;
    }

    private static Scrollbar CreateScrollbar(Transform parent, Color color)
    {
        GameObject track = Rect("Scrollbar", parent, Vector2.zero, Vector2.zero);
        RectTransform trackRect = track.GetComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(1f, 0f);
        trackRect.anchorMax = Vector2.one;
        trackRect.pivot = new Vector2(1f, .5f);
        trackRect.offsetMin = new Vector2(-22f, 12f);
        trackRect.offsetMax = new Vector2(0f, -68f);
        track.AddComponent<Image>().color = new Color32(216, 210, 220, 255);

        GameObject sliding = Rect("Sliding area", track.transform, Vector2.zero, Vector2.zero);
        RectTransform slidingRect = sliding.GetComponent<RectTransform>();
        slidingRect.anchorMin = Vector2.zero;
        slidingRect.anchorMax = Vector2.one;
        slidingRect.offsetMin = new Vector2(2f, 2f);
        slidingRect.offsetMax = new Vector2(-2f, -2f);

        GameObject handle = Rect("Handle", sliding.transform, Vector2.zero, Vector2.zero);
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = Vector2.zero;
        handleRect.anchorMax = Vector2.one;
        handleRect.offsetMin = handleRect.offsetMax = Vector2.zero;
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = color;

        Scrollbar scrollbar = track.AddComponent<Scrollbar>();
        scrollbar.handleRect = handleRect;
        scrollbar.targetGraphic = handleImage;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.size = .3f;
        return scrollbar;
    }

    private static void StylePanel(GameObject panel, Color color, float borderWidth = 4f)
    {
        Image image = panel.GetComponent<Image>();
        if (!image) image = panel.AddComponent<Image>();
        image.color = color;
        image.sprite = null;
        image.type = Image.Type.Simple;
        Outline outline = panel.GetComponent<Outline>();
        if (!outline) outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color32(28, 28, 36, 255);
        outline.effectDistance = new Vector2(borderWidth, -borderWidth);
        outline.useGraphicAlpha = false;
    }

    private static TMP_Text LabelBox(string objectName, Transform parent, Vector2 position,
        Vector2 size, Color color, float fontSize)
    {
        GameObject box = Rect(objectName, parent, position, size);
        StylePanel(box, color);
        TMP_Text label = Text(string.Empty, box.transform, Vector2.zero,
            size - new Vector2(6f, 4f), fontSize, new Color32(28, 28, 36, 255));
        label.fontStyle = FontStyles.Bold;
        return label;
    }

    private static void CreateLevelStrip(Transform card, string name, UnityEngine.Events.UnityAction buy,
        out Button button, out TMP_Text now, out TMP_Text next)
    {
        GameObject strip = Rect("Level strip", card, Vector2.zero, Vector2.zero);
        RectTransform stripRect = strip.GetComponent<RectTransform>();
        stripRect.anchorMin = Vector2.zero;
        stripRect.anchorMax = new Vector2(1f, 0f);
        stripRect.pivot = new Vector2(.5f, 0f);
        stripRect.offsetMin = Vector2.zero;
        stripRect.offsetMax = new Vector2(0f, LevelHeight);
        strip.AddComponent<Image>().color = new Color32(251, 231, 239, 255);

        GameObject nowRow = Rect("NOW", strip.transform, Vector2.zero, Vector2.zero);
        RectTransform nowRect = nowRow.GetComponent<RectTransform>();
        nowRect.anchorMin = new Vector2(0f, .5f);
        nowRect.anchorMax = new Vector2(1f, 1f);
        nowRect.offsetMin = Vector2.zero;
        nowRect.offsetMax = new Vector2(-96f, 0f);
        nowRow.AddComponent<Image>().color = new Color32(251, 231, 239, 255);
        now = Text(string.Empty, nowRow.transform, Vector2.zero, Vector2.zero, 17f,
            new Color32(42, 45, 58, 255));
        Stretch(now.rectTransform, 14f, 8f, 2f, 2f);
        now.alignment = TextAlignmentOptions.MidlineLeft;
        now.enableWordWrapping = false;
        now.overflowMode = TextOverflowModes.Overflow;
        now.enableAutoSizing = false;
        now.fontStyle = FontStyles.Normal;

        GameObject nextRow = Rect("NEXT", strip.transform, Vector2.zero, Vector2.zero);
        RectTransform nextRect = nextRow.GetComponent<RectTransform>();
        nextRect.anchorMin = Vector2.zero;
        nextRect.anchorMax = new Vector2(1f, .5f);
        nextRect.offsetMin = Vector2.zero;
        nextRect.offsetMax = new Vector2(-96f, 0f);
        nextRow.AddComponent<Image>().color = new Color32(239, 191, 209, 255);
        next = Text(string.Empty, nextRow.transform, Vector2.zero, Vector2.zero, 17f,
            new Color32(92, 83, 108, 255));
        next.gameObject.name = "Upgrade effect";
        Stretch(next.rectTransform, 14f, 8f, 2f, 2f);
        next.alignment = TextAlignmentOptions.MidlineLeft;
        next.enableWordWrapping = false;
        next.overflowMode = TextOverflowModes.Overflow;
        next.enableAutoSizing = false;
        next.fontStyle = FontStyles.Normal;

        button = CreateButton(string.Empty, strip.transform, Vector2.zero, Vector2.zero,
            new Color32(240, 166, 195, 255), new Color32(28, 28, 36, 255));
        button.name = "Level up " + name;
        RectTransform buttonRect = button.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1f, 0f);
        buttonRect.anchorMax = Vector2.one;
        buttonRect.pivot = new Vector2(1f, .5f);
        buttonRect.offsetMin = new Vector2(-96f, 0f);
        buttonRect.offsetMax = Vector2.zero;
        button.onClick.AddListener(buy);
        Outline buyOutline = button.gameObject.AddComponent<Outline>();
        buyOutline.effectColor = new Color32(28, 28, 36, 255);
        buyOutline.effectDistance = new Vector2(ThinBorder, -ThinBorder);
        buyOutline.useGraphicAlpha = false;
        CreateCurrencyIcon(button.transform, new Vector2(29f, 0f), 12f);
        TMP_Text buyText = button.GetComponentInChildren<TMP_Text>();
        Stretch(buyText.rectTransform, 3f, 3f, 3f, 3f);
        buyText.fontStyle = FontStyles.Bold;
        buyText.enableAutoSizing = false;
        buyText.fontSize = 20f;
    }

    private static void CreateCurrencyIcon(Transform parent, Vector2 position, float size)
    {
        GameObject icon = Rect("Currency icon", parent, position, new Vector2(size, size));
        icon.AddComponent<Image>().color = new Color32(28, 28, 36, 255);
        icon.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
    }

    private static GameObject CreateModelBox(Transform card, GameObject artwork,
        bool preserveHeroScale = false)
    {
        GameObject box = Rect("Model box", card, Vector2.zero, Vector2.zero);
        RectTransform boxRect = box.GetComponent<RectTransform>();
        boxRect.anchorMin = boxRect.anchorMax = boxRect.pivot = new Vector2(0f, 1f);
        boxRect.anchoredPosition = new Vector2(12f, -12f);
        boxRect.sizeDelta = new Vector2(ModelSize, ModelSize);
        StylePanel(box, new Color32(238, 240, 245, 255), ThinBorder);
        box.AddComponent<RectMask2D>();

        RectTransform artworkRect = artwork.GetComponent<RectTransform>();
        Vector2 heroSize = artworkRect.sizeDelta;
        Vector3 heroScale = artworkRect.localScale;
        artwork.transform.SetParent(box.transform, false);
        if (preserveHeroScale)
        {
            artworkRect.anchorMin = artworkRect.anchorMax = artworkRect.pivot = new Vector2(.5f, .5f);
            artworkRect.anchoredPosition = Vector2.zero;
            artworkRect.sizeDelta = heroSize;
            artworkRect.localScale = heroScale * HeroModelScale;
        }
        else
        {
            artwork.transform.localScale = Vector3.one;
            Stretch(artworkRect, 4f, 4f, 4f, 4f);
        }
        RawImage rawArtwork = artwork.GetComponent<RawImage>();
        if (rawArtwork && rawArtwork.texture)
            rawArtwork.texture.filterMode = FilterMode.Point;
        Image imageArtwork = artwork.GetComponent<Image>();
        if (imageArtwork)
        {
            imageArtwork.preserveAspect = true;
            imageArtwork.useSpriteMesh = true;
            if (imageArtwork.mainTexture)
                imageArtwork.mainTexture.filterMode = FilterMode.Point;
        }
        TMP_Text question = Text("?", box.transform, Vector2.zero, Vector2.zero, 60f,
            new Color32(73, 65, 81, 255));
        question.gameObject.name = "Question";
        Stretch(question.rectTransform, 0f, 0f, 0f, 0f);
        question.fontStyle = FontStyles.Bold;
        return question.gameObject;
    }

    private static void SetModelState(GameObject artwork, GameObject question, bool unlocked)
    {
        artwork.SetActive(unlocked);
        question.SetActive(!unlocked);
        Image background = artwork.transform.parent.GetComponent<Image>();
        if (background)
            background.color = unlocked ? new Color32(238, 240, 245, 255) : new Color32(170, 162, 177, 255);
    }

    private static void LayoutAboutStack(Transform card, TMP_Text name, TMP_Text description,
        Transform detail = null, TMP_Text inlineJoke = null)
    {
        GameObject stack = Rect("About text", card, Vector2.zero, Vector2.zero);
        RectTransform stackRect = stack.GetComponent<RectTransform>();
        stackRect.anchorMin = new Vector2(0f, 1f);
        stackRect.anchorMax = new Vector2(1f, 1f);
        stackRect.pivot = new Vector2(.5f, 1f);
        stackRect.offsetMin = new Vector2(126f, -12f);
        stackRect.offsetMax = new Vector2(-16f, -12f);

        VerticalLayoutGroup layout = stack.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 4f;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        ContentSizeFitter fitter = stack.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Transform nameParent = stack.transform;
        if (inlineJoke)
        {
            GameObject title = Rect("Title", stack.transform, Vector2.zero, Vector2.zero);
            LayoutElement titleLayout = title.AddComponent<LayoutElement>();
            titleLayout.preferredHeight = 32f;
            HorizontalLayoutGroup titleFlow = title.AddComponent<HorizontalLayoutGroup>();
            titleFlow.spacing = 12f;
            titleFlow.childAlignment = TextAnchor.MiddleLeft;
            titleFlow.childControlWidth = true;
            titleFlow.childControlHeight = true;
            titleFlow.childForceExpandWidth = false;
            titleFlow.childForceExpandHeight = false;
            nameParent = title.transform;
        }

        name.transform.SetParent(nameParent, false);
        name.alignment = TextAlignmentOptions.MidlineLeft;
        name.fontStyle = FontStyles.Bold;
        name.enableWordWrapping = false;
        name.overflowMode = TextOverflowModes.Overflow;
        name.fontSize = 24f;
        name.enableAutoSizing = false;
        LayoutElement nameLayout = name.gameObject.AddComponent<LayoutElement>();
        nameLayout.preferredHeight = 32f;

        if (inlineJoke)
        {
            inlineJoke.transform.SetParent(nameParent, false);
            inlineJoke.alignment = TextAlignmentOptions.MidlineLeft;
            inlineJoke.fontSize = 17f;
            inlineJoke.enableAutoSizing = false;
            inlineJoke.enableWordWrapping = false;
            inlineJoke.overflowMode = TextOverflowModes.Overflow;
            LayoutElement jokeLayout = inlineJoke.gameObject.AddComponent<LayoutElement>();
            jokeLayout.preferredHeight = 24f;
        }

        description.transform.SetParent(stack.transform, false);
        description.alignment = TextAlignmentOptions.TopLeft;
        description.enableWordWrapping = true;
        description.overflowMode = TextOverflowModes.Overflow;
        description.fontSize = 20f;
        description.enableAutoSizing = false;

        if (!detail) return;
        detail.SetParent(stack.transform, false);
        TMP_Text detailText = detail.GetComponent<TMP_Text>();
        if (detailText)
        {
            detailText.fontSize = 17f;
            detailText.enableAutoSizing = false;
            detailText.enableWordWrapping = false;
            detailText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement detailLayout = detail.gameObject.AddComponent<LayoutElement>();
            detailLayout.preferredHeight = 24f;
        }
    }

    private static GameObject CreateSchoolRow(Transform card, HeroCalibration hero,
        out TMP_Text home, out TMP_Text banned)
    {
        GameObject row = Rect("Schools", card, Vector2.zero, Vector2.zero);
        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.preferredHeight = 30f;
        HorizontalLayoutGroup flow = row.AddComponent<HorizontalLayoutGroup>();
        flow.spacing = 6f;
        flow.childAlignment = TextAnchor.MiddleLeft;
        flow.childControlWidth = true;
        flow.childControlHeight = true;
        flow.childForceExpandWidth = false;
        flow.childForceExpandHeight = false;

        TMP_Text homeLabel = SchoolText("HOME", row.transform, 14f,
            new Color32(92, 83, 108, 255));
        homeLabel.gameObject.name = "HOME";
        homeLabel.fontStyle = FontStyles.Bold;
        SetIntrinsicWidth(homeLabel);
        home = SchoolChip("Home school", hero.homeSchool, row.transform);
        TMP_Text bannedLabel = SchoolText("BANNED", row.transform, 14f,
            new Color32(92, 83, 108, 255));
        bannedLabel.gameObject.name = "BANNED";
        bannedLabel.fontStyle = FontStyles.Bold;
        SetIntrinsicWidth(bannedLabel);
        banned = SchoolChip("Banned school", hero.bannedSchool, row.transform);
        return row;
    }

    private static TMP_Text SchoolChip(string name, string school, Transform parent)
    {
        GameObject chip = Rect(name + " chip", parent, Vector2.zero, Vector2.zero);
        StylePanel(chip, SchoolColor(school), ThinBorder);
        TMP_Text text = Text(school.ToUpperInvariant(), chip.transform, Vector2.zero, Vector2.zero,
            14f, Color.white);
        Stretch(text.rectTransform, 6f, 6f, 0f, 0f);
        text.gameObject.name = name;
        text.fontStyle = FontStyles.Bold;
        text.enableAutoSizing = false;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        LayoutElement chipLayout = chip.AddComponent<LayoutElement>();
        chipLayout.preferredWidth = Mathf.Ceil(text.preferredWidth) + 16f;
        chipLayout.preferredHeight = 28f;
        chip.GetComponent<RectTransform>().sizeDelta = new Vector2(chipLayout.preferredWidth, 28f);
        return text;
    }

    private static TMP_Text SchoolText(string value, Transform parent, float size, Color color)
    {
        TMP_Text text = Text(value, parent, Vector2.zero, Vector2.zero, size, color);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    private static void SetIntrinsicWidth(TMP_Text text, float height = 24f)
    {
        LayoutElement layout = text.GetComponent<LayoutElement>();
        if (!layout) layout = text.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = Mathf.Ceil(text.preferredWidth) + 1f;
        layout.preferredHeight = height;
        text.rectTransform.sizeDelta = new Vector2(layout.preferredWidth, height);
    }

    private static Color SchoolColor(string school)
    {
        PerkSchool parsed;
        return Enum.TryParse(school, true, out parsed)
            ? PerkSchoolVisuals.SchoolColor(parsed)
            : new Color32(110, 127, 140, 255);
    }

    private static void AnchorToTop(RectTransform rect, float left, float right, float top, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.offsetMin = new Vector2(left, -top - height);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static GameObject LockLabel(Transform card, string text)
    {
        GameObject box = Rect("Lock", card, Vector2.zero, Vector2.zero);
        RectTransform rect = box.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(.5f, 0f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = new Vector2(0f, LevelHeight);
        StylePanel(box, new Color32(184, 176, 191, 255), ThinBorder);
        TMP_Text label = Text(text.ToUpperInvariant(), box.transform, Vector2.zero,
            Vector2.zero, 17f, new Color32(73, 65, 81, 255));
        Stretch(label.rectTransform, 14f, 14f, 4f, 4f);
        label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = false;
        return box;
    }

    private static void Stretch(RectTransform rect, float left, float right, float bottom, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static GameObject Rect(string objectName, Transform parent, Vector2 position, Vector2 size)
    {
        GameObject gameObject = new GameObject(objectName, typeof(RectTransform));
        gameObject.layer = 5;
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return gameObject;
    }

    private static TMP_Text Text(string value, Transform parent, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        GameObject gameObject = Rect(value, parent, position, size);
        TextMeshProUGUI text = gameObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(string label, Transform parent, Vector2 position, Vector2 size, Color background, Color foreground)
    {
        GameObject gameObject = Rect(label, parent, position, size);
        Image image = gameObject.AddComponent<Image>();
        image.color = background;
        Button button = gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Text(label, gameObject.transform, Vector2.zero, size - new Vector2(12, 8), 15, foreground);
        return button;
    }

    private static Sprite ProjectileSprite(GameObject prefab)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return renderer ? renderer.sprite : null;
    }

    private static Color ProjectileColor(GameObject prefab)
    {
        SpriteRenderer renderer = prefab ? prefab.GetComponent<SpriteRenderer>() : null;
        return renderer ? renderer.color : Color.white;
    }

    private static GameObject ProjectilePreview(Transform parent, Sprite sprite, Color color)
    {
        GameObject preview = Rect("Projectile", parent, new Vector2(0, 25), new Vector2(65, 65));
        Image image = preview.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return preview;
    }

    private static void FitBeamPreview(GameObject preview)
    {
        RectTransform rect = preview.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(64f, 64f);
        Image image = preview.GetComponent<Image>();
        image.preserveAspect = true;
        Outline outline = preview.GetComponent<Outline>();
        if (!outline) outline = preview.AddComponent<Outline>();
        outline.effectColor = new Color32(28, 28, 36, 255);
        outline.effectDistance = new Vector2(ThinBorder, -ThinBorder);
        outline.useGraphicAlpha = false;
    }
}
