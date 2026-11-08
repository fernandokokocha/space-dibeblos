using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    public event Action<string, string, string, string> OnLoadoutConfirmed;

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
    private readonly Color upgradeColor = new Color32(107, 232, 144, 255);
    private readonly Color passiveColor = new Color32(199, 126, 255, 255);

    private string hero;
    private string weapon;
    private string passiveItem;
    private string passiveItemSlot3;
    private string previewHero;
    private string previewWeapon;
    private bool initialized;
    private bool dockOpen;
    private AudioSource audio;
    private GameObject heroPanel;
    private GameObject weaponPanel;
    private GameObject upgradesPanelObject;
    private GameObject passivePanel;
    private GameObject statsDock;
    private StatsView statsView;
    private UpgradesPanel upgradesPanel;
    private Button rightButton;
    private Button[] heroButtons;
    private Button[] heroLevelButtons;
    private TMP_Text[] heroLevelButtonTexts;
    private TMP_Text[] heroNameTexts;
    private TMP_Text[] heroDescriptionTexts;
    private GameObject[] heroPortraits;
    private Button[] weaponButtons;
    private Button[] weaponLevelButtons;
    private TMP_Text[] weaponLevelButtonTexts;
    private TMP_Text[] weaponNameTexts;
    private Button[] passiveButtons;
    private Button[] passiveLevelButtons;
    private TMP_Text[] passiveLevelButtonTexts;
    private TMP_Text[] passiveNameTexts;
    private TMP_Text[] passiveSlotLabels;
    private GameObject[] weaponLockLabels;
    private GameObject[] passiveLockLabels;
    private GameObject[] weaponPreviews;
    private GameObject[] passiveIcons;
    private GameObject[] passiveDescriptions;
    private TMP_Text passiveHeading;
    private TMP_Text walletText;
    private TMP_Text selectedHeroText;
    private TMP_Text selectedWeaponText;
    private TMP_Text selectedItemsText;

    public void Setup(AudioSource audioSource)
    {
        audio = audioSource;
        InitializeUi();
    }

    private void Start() => InitializeUi();

    private void Update()
    {
        if (!initialized) return;
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            dockOpen = !dockOpen;
            statsDock.SetActive(dockOpen);
        }
    }

    public void Pick(string klass)
    {
        InitializeUi();
        if (!upgradesPanel.gameSetup.IsHeroUnlocked(klass)) return;
        hero = klass;
        previewHero = null;
        if (!CanEquip(weapon)) weapon = null;
        RefreshUi();
    }

    public void SelectWeapon(string item)
    {
        InitializeUi();
        if (!CanEquip(item)) return;
        weapon = item;
        previewWeapon = null;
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
        ConfigureHeroPanel();
        CreateWeaponPanel();
        CreatePassivePanel();
        CreateChrome();
        CreateStatsDock();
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
        passiveDescriptions = new GameObject[Loadout.PassiveItems.Length];
        for (int i = 0; i < Loadout.PassiveItems.Length; i++)
        {
            string item = Loadout.PassiveItems[i];
            Vector2 position = new Vector2(i % 2 == 0 ? -117 : 117, 118 - (i / 2) * 118);
            Button button = CreateButton(string.Empty, passivePanel.transform, position,
                new Vector2(220, 108), Color.white, Color.black);
            button.name = "Button " + item;
            button.onClick.AddListener(() => SelectPassive(item));

            GameObject iconObject = Rect("Icon", button.transform, new Vector2(-72, 0), new Vector2(76, 76));
            Image icon = iconObject.AddComponent<Image>();
            icon.sprite = Resources.Load<Sprite>(Loadout.PassiveIcon(item));
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            passiveIcons[i] = iconObject;

            TMP_Text name = Text(item.ToUpperInvariant(), button.transform, new Vector2(35, 29),
                new Vector2(132, 30), 14, Color.black);
            name.alignment = TextAlignmentOptions.MidlineLeft;
            name.enableAutoSizing = true;
            name.fontSizeMin = 10;
            name.fontSizeMax = 14;
            passiveNameTexts[i] = name;
            TMP_Text description = Text(Loadout.PassiveDescription(item), button.transform,
                new Vector2(35, 3), new Vector2(132, 30), 10, new Color32(42, 45, 58, 255));
            description.alignment = TextAlignmentOptions.MidlineLeft;
            description.enableWordWrapping = true;
            passiveDescriptions[i] = description.gameObject;
            Button levelButton = CreateButton(string.Empty, button.transform, new Vector2(35, -34),
                new Vector2(132, 32), upgradeColor, Color.black);
            levelButton.name = "Level up " + item;
            levelButton.onClick.AddListener(() => LevelItem(item));
            TMP_Text levelText = levelButton.GetComponentInChildren<TMP_Text>();
            levelText.fontSize = 9;
            levelText.enableAutoSizing = true;
            levelText.fontSizeMin = 6;
            passiveLevelButtons[i] = levelButton;
            passiveLevelButtonTexts[i] = levelText;
            TMP_Text locked = Text("LOCKED", button.transform, Vector2.zero, new Vector2(190, 48), 19,
                new Color32(255, 235, 135, 255));
            locked.fontStyle = FontStyles.Bold;
            TMP_Text slot = Text(string.Empty, button.transform, new Vector2(87, 39), new Vector2(28, 24),
                14, Color.black);
            slot.fontStyle = FontStyles.Bold;
            passiveSlotLabels[i] = slot;
            passiveLockLabels[i] = locked.gameObject;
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
        heroPortraits = new GameObject[heroes.Length];
        Transform template = heroPanel.transform.Find("Button Virus");
        for (int i = 0; i < heroes.Length; i++)
        {
            string captured = heroes[i].name;
            Transform card = heroPanel.transform.Find("Button " + captured);
            if (!card)
            {
                card = Instantiate(template.gameObject, heroPanel.transform).transform;
                card.name = "Button " + captured;
            }
            heroButtons[i] = card.GetComponent<Button>();
            heroButtons[i].onClick.RemoveAllListeners();
            heroButtons[i].onClick.AddListener(() => Pick(captured));
            RectTransform rect = card.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(239, 128);

            RectTransform portrait = card.Find("Pic").GetComponent<RectTransform>();
            heroPortraits[i] = portrait.gameObject;
            portrait.anchorMin = portrait.anchorMax = portrait.pivot = new Vector2(.5f, .5f);
            portrait.anchoredPosition = new Vector2(-76f, 12f);
            portrait.sizeDelta = new Vector2(82f, 82f);
            GameObject appearancePrefab = AppearancePrefab(captured);
            SpriteRenderer appearanceRenderer = appearancePrefab
                ? appearancePrefab.GetComponent<SpriteRenderer>()
                : null;
            if (appearanceRenderer)
                ApplyPortrait(portrait, appearanceRenderer.sprite);

            TMP_Text heroName = card.Find("Class").GetComponent<TMP_Text>();
            heroNameTexts[i] = heroName;
            RectTransform nameRect = heroName.rectTransform;
            nameRect.anchorMin = nameRect.anchorMax = nameRect.pivot = new Vector2(.5f, .5f);
            nameRect.anchoredPosition = new Vector2(38f, 44f);
            nameRect.sizeDelta = new Vector2(140f, 28f);
            heroName.fontSize = 18f;
            heroName.enableAutoSizing = true;
            heroName.fontSizeMin = 14f;
            heroName.fontSizeMax = 18f;
            heroName.alignment = TextAlignmentOptions.Center;

            Transform tagline = card.Find("Desc");
            if (tagline)
            {
                HeroCalibration values = heroes[i];
                TMP_Text text = tagline.GetComponent<TMP_Text>();
                heroDescriptionTexts[i] = text;
                text.text = HeroKitText(values);
                text.fontSize = 12f;
                text.enableAutoSizing = true;
                text.fontSizeMin = 10f;
                text.fontSizeMax = 12f;
                text.fontStyle = FontStyles.Normal;
                text.alignment = TextAlignmentOptions.TopLeft;
                text.lineSpacing = 2f;
                text.enableWordWrapping = true;
                text.color = new Color32(35, 38, 50, 255);
                RectTransform taglineRect = tagline.GetComponent<RectTransform>();
                taglineRect.anchorMin = taglineRect.anchorMax = taglineRect.pivot = new Vector2(.5f, .5f);
                taglineRect.anchoredPosition = new Vector2(38f, 5f);
                taglineRect.sizeDelta = new Vector2(140f, 50f);
                tagline.gameObject.SetActive(true);
            }
            Button levelButton = CreateButton(string.Empty, card, new Vector2(38f, -43f),
                new Vector2(140f, 34f), new Color32(107, 232, 144, 255), Color.black);
            levelButton.name = "Level up " + captured;
            levelButton.onClick.AddListener(() => LevelHero(captured));
            heroLevelButtons[i] = levelButton;
            heroLevelButtonTexts[i] = levelButton.GetComponentInChildren<TMP_Text>();
            heroLevelButtonTexts[i].fontSize = 11f;
            heroLevelButtonTexts[i].enableAutoSizing = true;
            heroLevelButtonTexts[i].fontSizeMin = 8f;
            AddHover(card.gameObject, () => { previewHero = upgradesPanel.gameSetup.IsHeroUnlocked(captured) ? captured : null; RefreshDock(); },
                () => { previewHero = null; RefreshDock(); });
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
        return $"<b>HOME</b>  {hero.homeSchool} +{bonus}%\n" +
            $"<b>BANNED</b>  {hero.bannedSchool} — {hero.jokeLine}\n" +
            $"<b>HERO PERK</b>  {perk}";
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
        weaponLockLabels = new GameObject[items.Length];
        weaponPreviews = new GameObject[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            int index = i;
            Vector2 position = new Vector2(i % 2 == 0 ? -117 : 117, i < 2 ? 82 : -108);
            Button button = CreateButton(items[i].ToUpperInvariant(), weaponPanel.transform, position,
                new Vector2(220, 178), Color.white, Color.black);
            button.name = "Button " + items[i];
            TMP_Text weaponName = button.GetComponentInChildren<TMP_Text>();
            weaponName.fontSize = 18;
            weaponNameTexts[i] = weaponName;
            weaponPreviews[i] = ProjectilePreview(button.transform, ProjectileSprite(projectiles[i]),
                items[i] == Loadout.Laser ? (Color)new Color32(0, 225, 255, 255) : ProjectileColor(projectiles[i]));
            weaponName.rectTransform.anchoredPosition = new Vector2(0, 61);
            weaponName.rectTransform.sizeDelta = new Vector2(160, 30);
            weaponName.enableAutoSizing = true;
            weaponName.fontSizeMin = 12f;
            weaponName.fontSizeMax = 18f;
            button.onClick.AddListener(() => SelectWeapon(items[index]));
            string captured = items[i];
            AddHover(button.gameObject, () => { previewWeapon = upgradesPanel.gameSetup.IsItemUnlocked(captured) ? captured : null; RefreshDock(); },
                () => { previewWeapon = null; RefreshDock(); });
            weaponButtons[i] = button;
            Button levelButton = CreateButton(string.Empty, button.transform, new Vector2(0, -60),
                new Vector2(160, 42), upgradeColor, Color.black);
            levelButton.name = "Level up " + captured;
            levelButton.onClick.AddListener(() => LevelWeapon(captured));
            weaponLevelButtons[i] = levelButton;
            weaponLevelButtonTexts[i] = levelButton.GetComponentInChildren<TMP_Text>();
            weaponLevelButtonTexts[i].fontSize = 10;
            weaponLevelButtonTexts[i].enableAutoSizing = true;
            weaponLevelButtonTexts[i].fontSizeMin = 7;
            TMP_Text locked = Text("LOCKED", button.transform, new Vector2(0, -48), new Vector2(175, 38),
                18, new Color32(255, 235, 135, 255));
            locked.fontStyle = FontStyles.Bold;
            weaponLockLabels[i] = locked.gameObject;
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
        GameObject top = Rect("Loadout header", transform, new Vector2(0, 242), new Vector2(708, 76));
        StylePanel(top, Color.white);
        TMP_Text title = Text("PICK YOUR LOADOUT", top.transform, new Vector2(-220, 0),
            new Vector2(250, 50), 30, new Color32(28, 28, 36, 255));
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.MidlineLeft;
        GameObject walletBox = Rect("Upgrade wallet", top.transform, new Vector2(220, 0),
            new Vector2(235, 48));
        StylePanel(walletBox, new Color32(255, 215, 232, 255));
        walletText = Text(string.Empty, walletBox.transform, Vector2.zero,
            new Vector2(227, 44), 18, new Color32(28, 28, 36, 255));
        walletText.fontStyle = FontStyles.Bold;
        walletText.alignment = TextAlignmentOptions.Center;

        GameObject footer = Rect("Loadout footer", transform, new Vector2(0, -232), new Vector2(708, 80));
        StylePanel(footer, Color.white);
        Text("SELECTED", footer.transform, new Vector2(-314, 0), new Vector2(70, 32), 12,
            new Color32(28, 28, 36, 255)).fontStyle = FontStyles.Bold;
        selectedHeroText = Chip("Selected hero", footer.transform, new Vector2(-230, 0), new Vector2(92, 42), heroColor);
        selectedWeaponText = Chip("Selected weapon", footer.transform, new Vector2(-126, 0), new Vector2(108, 42), weaponColor);
        selectedItemsText = Chip("Selected items", footer.transform, new Vector2(-2, 0), new Vector2(126, 42), passiveColor);

        Button statsButton = CreateButton("VIEW STATS", footer.transform, new Vector2(132, 0),
            new Vector2(120, 46), new Color32(235, 238, 245, 255), new Color32(28, 28, 36, 255));
        statsButton.onClick.AddListener(ToggleStats);
        rightButton = CreateButton("START RUN", footer.transform, new Vector2(274, 0), new Vector2(145, 50),
            new Color32(250, 205, 72, 255), Color.black);
        rightButton.onClick.AddListener(NextStep);
    }

    private void ToggleStats()
    {
        dockOpen = !dockOpen;
        statsDock.SetActive(dockOpen);
    }

    private void CreateStatsDock()
    {
        statsView = StatsView.Create(transform, () =>
        {
            dockOpen = false;
            statsDock.SetActive(false);
        });
        statsDock = statsView.gameObject;
        statsDock.SetActive(false);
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
        walletText.text = "AVAILABLE UPGRADES\n" + upgradesPanel.gameSetup.upgrades + " currency";
        HeroCalibration[] heroes = Calibration.Current.heroes;
        for (int i = 0; i < heroButtons.Length; i++)
        {
            string heroName = heroes[i].name;
            bool unlocked = upgradesPanel.gameSetup.IsHeroUnlocked(heroName);
            if (!unlocked && hero == heroName) hero = null;
            heroButtons[i].interactable = unlocked;
            heroButtons[i].image.color = unlocked && heroName == hero ? heroColor : Color.white;
            int level = upgradesPanel.gameSetup.LevelOf(HeroLevels.Kind, heroName);
            heroNameTexts[i].text = Concealed(heroName.ToUpperInvariant() + "  ·  LEVEL " + level, unlocked);
            if (heroDescriptionTexts[i])
                heroDescriptionTexts[i].text = unlocked ? HeroKitText(heroes[i]) : "Held by Solbebid";
            if (heroPortraits[i]) heroPortraits[i].SetActive(unlocked);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            heroLevelButtons[i].gameObject.SetActive(unlocked);
            heroLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost &&
                upgradesPanel.gameSetup.CanLevel(HeroLevels.Kind, heroName);
            heroLevelButtonTexts[i].text = maxed ? "MAX LEVEL" :
                HeroLevels.NextDescription(heroName, level + 1) + $"  ·  {cost} currency";
            FadeLockedCard(heroButtons[i], unlocked);
        }
        string[] items = { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade };
        for (int i = 0; i < weaponButtons.Length; i++)
        {
            weaponButtons[i].interactable = CanEquip(items[i]);
            weaponButtons[i].image.color = items[i] == weapon ? weaponColor : Color.white;
            bool unlocked = upgradesPanel.gameSetup.IsItemUnlocked(items[i]);
            weaponButtons[i].gameObject.SetActive(unlocked);
            int level = upgradesPanel.gameSetup.LevelOf(WeaponLevels.Kind, items[i]);
            weaponNameTexts[i].text = Concealed(items[i].ToUpperInvariant() + "  ·  LEVEL " + level, unlocked);
            weaponPreviews[i].SetActive(unlocked);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            weaponLevelButtons[i].gameObject.SetActive(unlocked);
            weaponLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost;
            weaponLevelButtonTexts[i].text = maxed ? "MAX LEVEL" :
                WeaponLevels.NextDescription(items[i], level + 1) + $"  ·  {cost} currency";
            weaponLockLabels[i].SetActive(!unlocked);
            FadeLockedCard(weaponButtons[i], unlocked);
        }
        for (int i = 0; i < passiveButtons.Length; i++)
        {
            string passive = Loadout.PassiveItems[i];
            bool unlocked = upgradesPanel.gameSetup.IsItemUnlocked(passive);
            passiveButtons[i].gameObject.SetActive(unlocked);
            passiveButtons[i].interactable = unlocked;
            bool inSlot2 = passive == passiveItem;
            bool inSlot3 = passive == passiveItemSlot3;
            passiveButtons[i].image.color = inSlot2 ? passiveColor :
                inSlot3 ? heroColor : Color.white;
            passiveSlotLabels[i].text = inSlot2 ? "2" : inSlot3 ? "3" : string.Empty;
            bool levelledItem = ItemLevels.IsSupported(passive);
            int level = upgradesPanel.gameSetup.LevelOf(ItemLevels.Kind, passive);
            passiveNameTexts[i].text = Concealed(passive.ToUpperInvariant() +
                (levelledItem ? "  ·  LEVEL " + level : string.Empty), unlocked);
            passiveIcons[i].SetActive(unlocked);
            passiveDescriptions[i].SetActive(unlocked);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            passiveLevelButtons[i].gameObject.SetActive(unlocked && levelledItem);
            passiveLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost;
            passiveLevelButtonTexts[i].text = maxed ? "MAX LEVEL" :
                ItemLevels.NextDescription(passive, level + 1) + $"  ·  {cost} currency";
            passiveLockLabels[i].SetActive(!unlocked);
            FadeLockedCard(passiveButtons[i], unlocked);
        }
        RelayoutVisibleCards(heroPanel);
        RelayoutVisibleCards(weaponPanel);
        RelayoutVisibleCards(passivePanel);
        bool slot3Unlocked = upgradesPanel.gameSetup.IsThirdPassiveSlotUnlocked;
        if (!slot3Unlocked) passiveItemSlot3 = null;
        int selectedCount = (string.IsNullOrEmpty(passiveItem) ? 0 : 1) +
            (string.IsNullOrEmpty(passiveItemSlot3) ? 0 : 1);
        int slotCount = slot3Unlocked ? 2 : 1;
        passiveHeading.text = $"ITEMS · {selectedCount} / {slotCount}";
        selectedHeroText.text = string.IsNullOrEmpty(hero) ? "HERO —" : hero.ToUpperInvariant();
        selectedWeaponText.text = string.IsNullOrEmpty(weapon) ? "WEAPON —" : weapon.ToUpperInvariant();
        selectedItemsText.text = selectedCount == 0 ? "ITEMS —" : selectedCount + " / " + slotCount + " ITEMS";
        RefreshDock();
    }

    public static bool HasUnlockedItemsStep(GameSetup setup)
    {
        if (!setup) return false;
        foreach (string item in Loadout.PassiveItems)
            if (setup.IsItemUnlocked(item)) return true;
        return false;
    }

    private void LayoutColumns(bool showItems)
    {
        if (showItems)
        {
            SetColumn(heroPanel, new Vector2(-224, 8), new Vector2(259, 367));
            SetColumn(weaponPanel, new Vector2(17, 8), new Vector2(191, 367));
            SetColumn(passivePanel, new Vector2(242, 8), new Vector2(225, 367));
        }
        else
        {
            SetColumn(heroPanel, new Vector2(-178, 8), new Vector2(352, 367));
            SetColumn(weaponPanel, new Vector2(186, 8), new Vector2(340, 367));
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
            card.sizeDelta = new Vector2(size.x - 20f, card.sizeDelta.y);
    }

    private static void RelayoutVisibleCards(GameObject column)
    {
        ScrollRect scroll = column.GetComponent<ScrollRect>();
        if (!scroll || !scroll.content) return;
        float y = -8f;
        foreach (RectTransform card in scroll.content)
        {
            if (!card.gameObject.activeSelf) continue;
            card.anchoredPosition = new Vector2(0f, y);
            y -= card.sizeDelta.y + 10f;
        }
        scroll.content.sizeDelta = new Vector2(0f, Mathf.Max(0f, -y));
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

    private void RefreshDock()
    {
        if (!initialized || statsDock == null) return;
        string shownHero = previewHero ?? hero;
        string shownWeapon = previewWeapon ?? weapon;
        statsView.Render(StatsViewData.ForLoadout(upgradesPanel.gameSetup, shownHero, shownWeapon,
            passiveItem, passiveItemSlot3));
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

    private static void AddHover(GameObject target, Action enter, Action exit)
    {
        EventTrigger trigger = target.AddComponent<EventTrigger>();
        var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEntry.callback.AddListener(_ => enter());
        trigger.triggers.Add(enterEntry);
        var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback.AddListener(_ => exit());
        trigger.triggers.Add(exitEntry);
    }

    private static TMP_Text MakeScrollableColumn(GameObject panel, string title, Color titleColor,
        Button[] cards)
    {
        StylePanel(panel, Color.white);
        GameObject heading = Rect(title + " heading", panel.transform, Vector2.zero, Vector2.zero);
        RectTransform headingRect = heading.GetComponent<RectTransform>();
        headingRect.anchorMin = new Vector2(0f, 1f);
        headingRect.anchorMax = new Vector2(1f, 1f);
        headingRect.pivot = new Vector2(.5f, 1f);
        headingRect.offsetMin = new Vector2(0f, -52f);
        headingRect.offsetMax = Vector2.zero;
        heading.AddComponent<Image>().color = titleColor;
        TMP_Text headingText = Text(title, heading.transform, Vector2.zero, Vector2.zero, 20,
            new Color32(28, 28, 36, 255));
        RectTransform textRect = headingText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-8f, 0f);
        headingText.fontStyle = FontStyles.Bold;
        headingText.alignment = TextAlignmentOptions.MidlineLeft;

        GameObject viewportObject = Rect("Viewport", panel.transform, Vector2.zero, Vector2.zero);
        RectTransform viewport = viewportObject.GetComponent<RectTransform>();
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(6f, 6f);
        viewport.offsetMax = new Vector2(-6f, -58f);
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
            float height = title == "WEAPON" ? 160f : title == "HERO" ? 128f : 108f;
            rect.sizeDelta = new Vector2(200f, height);
            Image image = card.image;
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            if (!card.GetComponent<Outline>())
            {
                Outline outline = card.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color32(28, 28, 36, 255);
                outline.effectDistance = new Vector2(3f, -3f);
            }
        }
        ScrollRect scroll = panel.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 24f;
        return headingText;
    }

    private static void StylePanel(GameObject panel, Color color)
    {
        Image image = panel.GetComponent<Image>();
        if (!image) image = panel.AddComponent<Image>();
        image.color = color;
        image.sprite = null;
        image.type = Image.Type.Simple;
        Outline outline = panel.GetComponent<Outline>();
        if (!outline) outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color32(28, 28, 36, 255);
        outline.effectDistance = new Vector2(4f, -4f);
    }

    private static TMP_Text Chip(string objectName, Transform parent, Vector2 position, Vector2 size,
        Color color)
    {
        GameObject chip = Rect(objectName, parent, position, size);
        StylePanel(chip, color);
        TMP_Text label = Text(string.Empty, chip.transform, Vector2.zero, size - new Vector2(8f, 4f),
            12, new Color32(28, 28, 36, 255));
        label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = true;
        label.fontSizeMin = 8f;
        label.fontSizeMax = 12f;
        return label;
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
        TMP_Text label = parent.GetComponentInChildren<TMP_Text>();
        label.rectTransform.anchoredPosition = new Vector2(0, -52);
        label.rectTransform.sizeDelta = new Vector2(205, 48);
        return preview;
    }
}
