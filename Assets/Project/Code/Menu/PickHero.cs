using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PickHero : MonoBehaviour
{
    private const float PreviewCenterX = -60f;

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
    private readonly Color upgradeColor = new Color32(240, 166, 195, 255);
    private readonly Color passiveColor = new Color32(199, 126, 255, 255);

    private string hero;
    private string weapon;
    private string passiveItem;
    private string passiveItemSlot3;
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
    private TMP_Text[] heroUpgradeTexts;
    private GameObject[] heroPortraits;
    private Button[] weaponButtons;
    private Button[] weaponLevelButtons;
    private TMP_Text[] weaponLevelButtonTexts;
    private TMP_Text[] weaponNameTexts;
    private TMP_Text[] weaponDescriptionTexts;
    private TMP_Text[] weaponUpgradeTexts;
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
    private TMP_Text passiveHeading;
    private TMP_Text walletText;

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
        passiveDescriptions = new TMP_Text[Loadout.PassiveItems.Length];
        for (int i = 0; i < Loadout.PassiveItems.Length; i++)
        {
            string item = Loadout.PassiveItems[i];
            Vector2 position = new Vector2(i % 2 == 0 ? -117 : 117, 118 - (i / 2) * 118);
            Button button = CreateButton(string.Empty, passivePanel.transform, position,
                new Vector2(220, 108), Color.white, Color.black);
            button.name = "Button " + item;
            button.onClick.AddListener(() => SelectPassive(item));

            GameObject iconObject = Rect("Icon", button.transform, new Vector2(-63, 2), new Vector2(62, 62));
            Image icon = iconObject.AddComponent<Image>();
            icon.sprite = Resources.Load<Sprite>(Loadout.PassiveIcon(item));
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            passiveIcons[i] = iconObject;

            TMP_Text name = Text(item.ToUpperInvariant(), button.transform, new Vector2(30, 43),
                new Vector2(120, 25), 14, Color.black);
            name.gameObject.name = "Name";
            name.alignment = TextAlignmentOptions.MidlineLeft;
            name.enableAutoSizing = true;
            name.fontSizeMin = 10;
            name.fontSizeMax = 14;
            passiveNameTexts[i] = name;
            TMP_Text description = Text(string.Empty, button.transform,
                new Vector2(30, 10), new Vector2(120, 42), 10, new Color32(42, 45, 58, 255));
            description.gameObject.name = "Effect";
            description.alignment = TextAlignmentOptions.MidlineLeft;
            description.enableWordWrapping = true;
            description.enableAutoSizing = true;
            description.fontSizeMin = 8;
            description.fontSizeMax = 10;
            passiveDescriptions[i] = description;
            TMP_Text levelText = LabelBox("Level", button.transform, new Vector2(12, -43),
                new Vector2(84, 30), upgradeColor, 9);
            Button levelButton = CreateButton("+", button.transform, new Vector2(74, -43),
                new Vector2(34, 30), upgradeColor, Color.black);
            levelButton.name = "Level up " + item;
            levelButton.onClick.AddListener(() => LevelItem(item));
            levelText.enableAutoSizing = true;
            levelText.fontSizeMin = 6;
            passiveLevelButtons[i] = levelButton;
            passiveLevelButtonTexts[i] = levelText;
            TMP_Text locked = Text("LOCKED", button.transform, Vector2.zero, new Vector2(190, 48), 19,
                new Color32(255, 235, 135, 255));
            locked.fontStyle = FontStyles.Bold;
            TMP_Text slot = Text(string.Empty, button.transform, new Vector2(88, 50), new Vector2(24, 22),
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
        heroUpgradeTexts = new TMP_Text[heroes.Length];
        heroPortraits = new GameObject[heroes.Length];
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
            rect.sizeDelta = new Vector2(239, 220);

            RectTransform portrait = card.Find("Pic").GetComponent<RectTransform>();
            heroPortraits[i] = portrait.gameObject;
            portrait.anchorMin = portrait.anchorMax = portrait.pivot = new Vector2(.5f, .5f);
            portrait.anchoredPosition = new Vector2(PreviewCenterX, 24f);
            portrait.sizeDelta = new Vector2(72f, 72f);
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
            RectTransform nameRect = heroName.rectTransform;
            nameRect.anchorMin = nameRect.anchorMax = nameRect.pivot = new Vector2(.5f, .5f);
            nameRect.anchoredPosition = new Vector2(30f, 91f);
            nameRect.sizeDelta = new Vector2(120f, 28f);
            heroName.fontSize = 18f;
            heroName.enableAutoSizing = true;
            heroName.fontSizeMin = 14f;
            heroName.fontSizeMax = 18f;
            heroName.alignment = TextAlignmentOptions.MidlineLeft;

            Transform tagline = card.Find("Desc") ?? card.Find("Effect");
            if (tagline)
            {
                TMP_Text text = tagline.GetComponent<TMP_Text>();
                tagline.gameObject.name = "Effect";
                heroDescriptionTexts[i] = text;
                text.text = string.Empty;
                text.fontSize = 11f;
                text.enableAutoSizing = true;
                text.fontSizeMin = 7f;
                text.fontSizeMax = 11f;
                text.fontStyle = FontStyles.Normal;
                text.alignment = TextAlignmentOptions.TopLeft;
                text.lineSpacing = 2f;
                text.enableWordWrapping = true;
                text.color = new Color32(35, 38, 50, 255);
                RectTransform taglineRect = tagline.GetComponent<RectTransform>();
                taglineRect.anchorMin = taglineRect.anchorMax = taglineRect.pivot = new Vector2(.5f, .5f);
                taglineRect.anchoredPosition = new Vector2(30f, 27f);
                taglineRect.sizeDelta = new Vector2(120f, 100f);
                tagline.gameObject.SetActive(true);
            }
            TMP_Text levelText = LabelBox("Level", card, new Vector2(30f, -42f),
                new Vector2(120f, 32f), upgradeColor, 10f);
            Button levelButton = CreateButton("+", card, new Vector2(-76f, -83f),
                new Vector2(34f, 34f), upgradeColor, Color.black);
            levelButton.name = "Level up " + captured;
            levelButton.onClick.AddListener(() => LevelHero(captured));
            heroLevelButtons[i] = levelButton;
            heroLevelButtonTexts[i] = levelText;
            heroLevelButtonTexts[i].enableAutoSizing = true;
            heroLevelButtonTexts[i].fontSizeMin = 8f;
            TMP_Text upgrade = Text(string.Empty, card, new Vector2(22f, -83f),
                new Vector2(145f, 40f), 9f, new Color32(42, 45, 58, 255));
            upgrade.gameObject.name = "Upgrade effect";
            upgrade.alignment = TextAlignmentOptions.MidlineLeft;
            upgrade.enableWordWrapping = true;
            upgrade.enableAutoSizing = true;
            upgrade.fontSizeMin = 7f;
            upgrade.fontSizeMax = 9f;
            heroUpgradeTexts[i] = upgrade;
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
            weaponName.gameObject.name = "Name";
            weaponName.fontSize = 18;
            weaponNameTexts[i] = weaponName;
            weaponPreviews[i] = ProjectilePreview(button.transform, ProjectileSprite(projectiles[i]),
                items[i] == Loadout.Laser ? (Color)new Color32(0, 225, 255, 255) : ProjectileColor(projectiles[i]));
            RectTransform preview = weaponPreviews[i].GetComponent<RectTransform>();
            preview.anchoredPosition = new Vector2(PreviewCenterX, 22);
            preview.sizeDelta = new Vector2(72, 72);
            weaponName.rectTransform.anchoredPosition = new Vector2(30, 72);
            weaponName.rectTransform.sizeDelta = new Vector2(120, 28);
            weaponName.enableAutoSizing = true;
            weaponName.fontSizeMin = 12f;
            weaponName.fontSizeMax = 18f;
            TMP_Text description = Text(string.Empty, button.transform, new Vector2(30, 31),
                new Vector2(120, 54), 10, new Color32(42, 45, 58, 255));
            description.gameObject.name = "Effect";
            description.alignment = TextAlignmentOptions.MidlineLeft;
            description.enableWordWrapping = true;
            description.enableAutoSizing = true;
            description.fontSizeMin = 8;
            description.fontSizeMax = 10;
            weaponDescriptionTexts[i] = description;
            button.onClick.AddListener(() => SelectWeapon(items[index]));
            string captured = items[i];
            weaponButtons[i] = button;
            TMP_Text levelText = LabelBox("Level", button.transform, new Vector2(30, -17),
                new Vector2(120, 32), upgradeColor, 10);
            Button levelButton = CreateButton("+", button.transform, new Vector2(-76, -62),
                new Vector2(34, 34), upgradeColor, Color.black);
            levelButton.name = "Level up " + captured;
            levelButton.onClick.AddListener(() => LevelWeapon(captured));
            weaponLevelButtons[i] = levelButton;
            weaponLevelButtonTexts[i] = levelText;
            weaponLevelButtonTexts[i].enableAutoSizing = true;
            weaponLevelButtonTexts[i].fontSizeMin = 8;
            TMP_Text upgrade = Text(string.Empty, button.transform, new Vector2(22, -62),
                new Vector2(145, 40), 9, new Color32(42, 45, 58, 255));
            upgrade.gameObject.name = "Upgrade effect";
            upgrade.alignment = TextAlignmentOptions.MidlineLeft;
            upgrade.enableWordWrapping = true;
            upgrade.enableAutoSizing = true;
            upgrade.fontSizeMin = 7;
            upgrade.fontSizeMax = 9;
            weaponUpgradeTexts[i] = upgrade;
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
        GameObject footer = Rect("Loadout footer", transform, new Vector2(0, -232), new Vector2(708, 80));
        StylePanel(footer, Color.white);
        GameObject walletBox = Rect("Upgrade wallet", footer.transform, new Vector2(-258, 0),
            new Vector2(176, 48));
        StylePanel(walletBox, upgradeColor);
        walletText = Text(string.Empty, walletBox.transform, Vector2.zero,
            new Vector2(168, 44), 16, new Color32(28, 28, 36, 255));
        walletText.fontStyle = FontStyles.Bold;
        walletText.alignment = TextAlignmentOptions.Center;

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
        walletText.text = upgradesPanel.gameSetup.upgrades + " CURRENCY";
        HeroCalibration[] heroes = Calibration.Current.heroes;
        for (int i = 0; i < heroButtons.Length; i++)
        {
            string heroName = heroes[i].name;
            bool unlocked = upgradesPanel.gameSetup.IsHeroUnlocked(heroName);
            if (!unlocked && hero == heroName) hero = null;
            heroButtons[i].interactable = unlocked;
            heroButtons[i].image.color = unlocked && heroName == hero ? heroColor : Color.white;
            int level = upgradesPanel.gameSetup.LevelOf(HeroLevels.Kind, heroName);
            heroNameTexts[i].text = Concealed(heroName.ToUpperInvariant(), unlocked);
            if (heroDescriptionTexts[i])
                heroDescriptionTexts[i].text = unlocked ? HeroKitText(heroes[i]) : "Held by Solbebid";
            heroUpgradeTexts[i].gameObject.SetActive(unlocked);
            heroUpgradeTexts[i].text = UpgradeText(
                value => HeroLevels.NextDescription(heroName, value), level);
            if (heroPortraits[i]) heroPortraits[i].SetActive(unlocked);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            heroLevelButtons[i].gameObject.SetActive(unlocked);
            heroLevelButtonTexts[i].transform.parent.gameObject.SetActive(unlocked);
            heroLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost &&
                upgradesPanel.gameSetup.CanLevel(HeroLevels.Kind, heroName);
            heroLevelButtonTexts[i].text = LevelBadge(level);
            FadeLockedCard(heroButtons[i], unlocked);
        }
        string[] items = { Loadout.Beam, Loadout.DogLauncher, Loadout.Laser, Loadout.PlasmaGrenade };
        for (int i = 0; i < weaponButtons.Length; i++)
        {
            weaponButtons[i].interactable = CanEquip(items[i]);
            weaponButtons[i].image.color = items[i] == weapon ? weaponColor : Color.white;
            bool unlocked = upgradesPanel.gameSetup.IsItemUnlocked(items[i]);
            weaponButtons[i].gameObject.SetActive(true);
            int level = upgradesPanel.gameSetup.LevelOf(WeaponLevels.Kind, items[i]);
            weaponNameTexts[i].text = Concealed(items[i].ToUpperInvariant(), unlocked);
            weaponDescriptionTexts[i].text = unlocked
                ? WithoutLevelPrefix(WeaponLevels.NextDescription(items[i], level))
                : "Still hiding in a chest.";
            weaponUpgradeTexts[i].gameObject.SetActive(unlocked);
            weaponUpgradeTexts[i].text = UpgradeText(
                value => WeaponLevels.NextDescription(items[i], value), level);
            weaponPreviews[i].SetActive(unlocked);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            weaponLevelButtons[i].gameObject.SetActive(unlocked);
            weaponLevelButtonTexts[i].transform.parent.gameObject.SetActive(unlocked);
            weaponLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost;
            weaponLevelButtonTexts[i].text = LevelBadge(level);
            weaponLockLabels[i].SetActive(false);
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
            passiveNameTexts[i].text = Concealed(passive.ToUpperInvariant(), unlocked);
            passiveIcons[i].SetActive(unlocked);
            passiveDescriptions[i].gameObject.SetActive(unlocked);
            passiveDescriptions[i].text = levelledItem
                ? ProgressionText(value => ItemLevels.NextDescription(passive, value), level)
                : Loadout.PassiveDescription(passive);
            bool maxed = level >= Calibration.Current.levels.maximum;
            int cost = HeroLevels.CostForLevel(level);
            passiveLevelButtons[i].gameObject.SetActive(unlocked && levelledItem);
            passiveLevelButtonTexts[i].transform.parent.gameObject.SetActive(unlocked && levelledItem);
            passiveLevelButtons[i].interactable = !maxed && upgradesPanel.gameSetup.upgrades >= cost;
            passiveLevelButtonTexts[i].text = LevelBadge(level);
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
            SetColumn(heroPanel, new Vector2(-241, 53), new Vector2(225, 455));
            SetColumn(weaponPanel, new Vector2(0, 53), new Vector2(225, 455));
            SetColumn(passivePanel, new Vector2(241, 53), new Vector2(225, 455));
        }
        else
        {
            SetColumn(heroPanel, new Vector2(-181, 53), new Vector2(346, 455));
            SetColumn(weaponPanel, new Vector2(181, 53), new Vector2(346, 455));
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

    private void RefreshDock()
    {
        if (!initialized || statsDock == null) return;
        statsView.Render(StatsViewData.ForLoadout(upgradesPanel.gameSetup, hero, weapon,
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
        viewport.offsetMax = new Vector2(-20f, -58f);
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
            float height = title == "HERO" ? 220f : title == "WEAPON" ? 190f : 128f;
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
        scroll.inertia = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 24f;
        scroll.verticalScrollbar = CreateScrollbar(panel.transform);
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        scroll.verticalScrollbarSpacing = 4f;
        return headingText;
    }

    private static Scrollbar CreateScrollbar(Transform parent)
    {
        GameObject track = Rect("Scrollbar", parent, Vector2.zero, Vector2.zero);
        RectTransform trackRect = track.GetComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(1f, 0f);
        trackRect.anchorMax = Vector2.one;
        trackRect.pivot = new Vector2(1f, .5f);
        trackRect.offsetMin = new Vector2(-16f, 6f);
        trackRect.offsetMax = new Vector2(-4f, -58f);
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
        handleImage.color = new Color32(110, 101, 130, 255);

        Scrollbar scrollbar = track.AddComponent<Scrollbar>();
        scrollbar.handleRect = handleRect;
        scrollbar.targetGraphic = handleImage;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;
        scrollbar.size = .3f;
        return scrollbar;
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
        return preview;
    }
}
