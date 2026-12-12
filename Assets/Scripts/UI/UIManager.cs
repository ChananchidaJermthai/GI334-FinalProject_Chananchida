using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private ColonialUiTheme theme;
    private RectTransform mapToolbar;
    private TMP_Text mapStatus;
    private int shownYear = -1;
    private int shownGold = -1;

    [SerializeField]
    private GameObject townPanel;
    [SerializeField] private RectTransform townBuildingPanel;
    [SerializeField] private RectTransform townHeader;
    [SerializeField] private Sprite townBackground;
    [SerializeField] private Sprite buildingSlot;
    [SerializeField] private Sprite[] townBuildingIcons;
    private TMP_Text townTitle;
    private TMP_Text distilleryStatus;
    private TMP_Text distilleryButtonLabel;
    private bool europeHeadingsCreated;
    private readonly List<Button> recruitmentButtons = new List<Button>();
    private readonly List<int> recruitmentIds = new List<int>();

    private const int DistilleryIndex = 7;
    private static readonly string[] BuildingNames =
    {
        "Armory", "Blacksmith", "Carpenter", "Church", "Docks", "Fur Trader",
        "Printing Press", "Rum Distiller", "Schoolhouse", "Stable", "Tobacconist",
        "Town Hall", "Warehouse", "Weaver", "Stockade", "Custom House"
    };
    public GameObject TownPanel { get { return townPanel; } set { townPanel = value; } }

    [SerializeField]
    private TerrainSlot centerSlot;

    [SerializeField]
    private TerrainSlot[] areaSlots;

    [SerializeField]
    private GameObject unitDragPrefab;

    [SerializeField]
    private GameObject outsideTownParent;

    [SerializeField]
    private GameObject yieldIconPrefab;
    public GameObject YieldIconPrefab { get { return yieldIconPrefab; } }

    [SerializeField]
    private List<GameObject> allUnitDrags;
    public List<GameObject> AllUnitDrags { get { return allUnitDrags; } set { allUnitDrags = value; } }

    [SerializeField]
    private TerrainSlot currentSlot;

    [SerializeField]
    private GameObject blockImage;

    [SerializeField]
    private GameObject professionPanel;

    [SerializeField]
    private TMP_Text labelQuestionText;

    [SerializeField]
    private TMP_Text[] btnYieldTexts;

    [SerializeField]
    private Transform foodParent;

    [SerializeField]
    private TMP_Text foodText;

    [SerializeField]
    private List<GameObject> foodIconList = new List<GameObject>();

    [SerializeField]
    private StockSlot[] stockSlots;

    [SerializeField]
    private CargoSlot[] cargoSlots;
    public CargoSlot[] CargoSlots { get { return cargoSlots; } }

    [SerializeField]
    private List<GameObject> allShipIcons;
    public List<GameObject> AllShipIcons { get { return allShipIcons; } set { allShipIcons = value; } }

    [SerializeField]
    private ShipInPort currentShipIcon; //current ship icon a player has selected

    [SerializeField]
    private GameObject shipInPortPrefab;

    [SerializeField]
    private GameObject portShipsParent;

    [SerializeField]
    private GameObject stockDragPrefab;
    public GameObject StockDragPrefab { get { return stockDragPrefab; } }

    [SerializeField]
    private GameObject cargoDragPrefab; //icon dragged from ship's cargo
    public GameObject CargoDragPrefab { get { return cargoDragPrefab; } }

    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text moneyEuropeText;

    [Header("Europe")]
    [SerializeField]
    private GameObject europePanel;

    [SerializeField]
    private GameObject toEuropeShipsParent;

    [SerializeField]
    private GameObject fromEuropeShipsParent;

    [SerializeField]
    private List<GameObject> allShipToEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipFromEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipInEuropeIcons;
    public List<GameObject> AllShipInEuropeIcons { get { return allShipInEuropeIcons; } }

    [SerializeField]
    private GameObject europePortShipsParent;

    [SerializeField]
    private CargoSlot[] cargoSlotsEurope; //ship's cargo hold (Europe)
    public CargoSlot[] CargoSlotsEurope { get { return cargoSlotsEurope; } }

    [SerializeField]
    private StockSlot[] stockSlotsEurope; //Europe's port slot

    [SerializeField]
    private bool inEurope;
    public bool InEurope { get { return inEurope; } }

    [SerializeField]
    private GameObject shipDragPrefab; //ship icon drag
    public GameObject ShipDragPrefab { get { return shipDragPrefab; } }

    [SerializeField]
    private GameObject purchaseShipPanel;
    public GameObject PurchaseShipPanel { get { return purchaseShipPanel; } }

    [SerializeField]
    private LandUnit curLandUnit;
    public LandUnit CurLandUnit { get { return curLandUnit; } set { curLandUnit = value; } }

    [SerializeField]
    private GameObject orderPanel;
    public GameObject OrderPanel { get { return orderPanel; } set { orderPanel = value; } }

    [SerializeField]
    private GameObject trainUnitPanel;
    public GameObject TrainUnitPanel { get { return trainUnitPanel; } }

    [SerializeField]
    private GameObject europePortUnitParent;

    [SerializeField]
    private List<GameObject> waitingLandUnitsInEuropeIcons; //icons of people waiting at the port
    public List<GameObject> WaitingLandUnitsInEuropeIcons { get { return waitingLandUnitsInEuropeIcons; } }

    [SerializeField]
    private UnitDrag curUnitIcon; //current land Unit icon a player has selected
    public UnitDrag CurUnitIcon { get { return curUnitIcon; } set { curUnitIcon = value; } }

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        ((RectTransform)townPanel.transform).localScale = Vector3.one * .94f;
        ((RectTransform)europePanel.transform).localScale = Vector3.one * .95f;
        RestylePanel(townPanel);
        var townTerrain = (RectTransform)townPanel.transform.Find("ContentPanel/TerrainPanel");
        if (townTerrain != null)
        {
            foreach (RectTransform tile in townTerrain)
            {
                tile.anchoredPosition = tile.anchoredPosition * .77f - new Vector2(0, 12);
                tile.localScale *= .77f;
            }
        }
        RestylePanel(europePanel);
        StyleBalance(moneyText);
        StyleBalance(moneyEuropeText);
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponentInChildren<TMP_Text>(true) != null)
                theme.SkinButton(button, button.name == "TrainButton" || button.name == "PurchaseButton");
        }
        BuildMapToolbar();
    }

    private void LateUpdate()
    {
        if (GameManager.instance == null || GameManager.instance.PlayerFaction == null)
            return;

        GameManager game = GameManager.instance;
        bool visible = game.PlayerTurn && !townPanel.activeInHierarchy && !europePanel.activeInHierarchy &&
            !DialogManager.instance.HasOpenDialog;
        if (mapToolbar.gameObject.activeSelf != visible)
            mapToolbar.gameObject.SetActive(visible);

        if (shownYear == game.Year && shownGold == game.PlayerFaction.Money)
            return;

        shownYear = game.Year;
        shownGold = game.PlayerFaction.Money;
        mapStatus.text = $"{game.PlayerFaction.Nation}  ·  {shownYear}  ·  {shownGold:N0} gold";
    }

    private void RestylePanel(GameObject root)
    {
        foreach (Image image in root.GetComponentsInChildren<Image>(true))
        {
            if (image.TryGetComponent<StockSlot>(out _) || image.TryGetComponent<CargoSlot>(out _))
            {
                ColonialUiTheme.Apply(image, theme.panel, Color.white);
                continue;
            }

            switch (image.name)
            {
                case "NamePanel":
                case "UnitPanel":
                case "ContentPanel":
                case "OutsidePanel":
                case "SpecialPanel":
                case "FoodPanel":
                case "TerrainPanel":
                case "InboundPanel":
                case "OutboundPanel":
                case "ProductPanel":
                case "BuildingPanel":
                case "InfoPanel":
                case "PortPanel":
                case "CargoHoldPanel":
                case "ShipPanel":
                    ColonialUiTheme.Apply(image, theme.panel, new Color(1, 1, 1, .7f));
                    break;
                case "StockSlot":
                case "CargoSlot":
                case "LabelPanel":
                case "ProfessionalPanel":
                case "SelectPanel":
                    ColonialUiTheme.Apply(image, theme.panel, Color.white);
                    break;
            }
        }
    }

    private static void StyleBalance(TMP_Text label)
    {
        label.color = ColonialUiTheme.Gold;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18;
        label.fontSizeMax = 31;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.Center;
    }

    private void BuildMapToolbar()
    {
        Image frame = ColonialUiTheme.Picture((RectTransform)transform, "Map toolbar", theme.panel);
        mapToolbar = ColonialUiTheme.Place(frame.rectTransform, .19f, .032f, .81f, .13f);
        mapStatus = ColonialUiTheme.Label(mapToolbar, "Turn status", "", 30, ColonialUiTheme.Cream);
        ColonialUiTheme.Place(mapStatus.rectTransform, .04f, .14f, .52f, .86f);
        CreateToolbarButton("Europe", .55f, .73f, false, () => GameManager.instance.EuropePanel());
        CreateToolbarButton("End Turn", .75f, .96f, true, () => GameManager.instance.Endturn());
    }

    private void CreateToolbarButton(string label, float left, float right, bool primary, UnityEngine.Events.UnityAction action)
    {
        Image image = ColonialUiTheme.Picture(mapToolbar, label, theme.button);
        image.raycastTarget = true;
        ColonialUiTheme.Place(image.rectTransform, left, .20f, right, .80f);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        ColonialUiTheme.Label(image.rectTransform, "Button text", label, 29, ColonialUiTheme.Cream);
        theme.SkinButton(button, primary);
    }

    public void SetupHexSlots(Hex centerHex, Hex[] aroundHexes)
    {
        centerSlot.HexSlotInit(centerHex);

        //Setup auto Food production on CenterSlot
        if (centerSlot.Hex.YieldID == -1)
            centerSlot.SelectYield(0); //Change to Food
        else
            centerSlot.AdjustActualYield(); //Already Food

        for (int i = 0; i < areaSlots.Length; i++)
        {
            areaSlots[i].HexSlotInit(aroundHexes[i]);
        }
    }

    public void DestroyOldUnitDrag()
    {
        if (inEurope)
        {
            foreach (GameObject obj in waitingLandUnitsInEuropeIcons)
            {
                Destroy(obj);
            }
            waitingLandUnitsInEuropeIcons.Clear();
        }
        else
        {
            foreach (GameObject obj in allUnitDrags)
            {
                Destroy(obj);
            }
            allUnitDrags.Clear();
        }
    }

    private void HideUnitWorkInTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitStatus == UnitStatus.WorkInField)
                unit.gameObject.SetActive(false);
        }
    }

    public void SetupUnitDragOutsideTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Land && unit.UnitStatus == UnitStatus.None)
            {
                GameObject unitObj = Instantiate(unitDragPrefab, outsideTownParent.transform);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)unit);
            }
        }
    }

    public void SetupUnitDragWorkingInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null)
            {
                GameObject unitObj = Instantiate(unitDragPrefab, terrainSlot.LaborParent);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)terrainSlot.Hex.Labor);

                unitDrag.IconParent = terrainSlot.LaborParent;
                unitDrag.WorkAtNewTerrainSlot(terrainSlot);
            }
        }
    }

    public void ToggleTownPanel(bool show)
    {
        if (show == false)
        {
            DestroyOldUnitDrag();
            RemoveAllYieldIcons();
            HideUnitWorkInTown(GameManager.instance.CurTown.CurHex);
            DestroyAllShipIcons();
            DisableAllCargoSlots(cargoSlots);
            DeleteAllCargoDragsInSlots(cargoSlots);
        }
        townPanel.SetActive(show);
    }

    public void SetupCurrentTown(Hex curHex, Hex[] aroundHexes)
    {
        if (townTitle == null)
            BuildTownPresentation();

        townTitle.text = $"{curHex.Town.TownName}   •   {GameManager.instance.Year}";
        //Terrain
        SetupHexSlots(curHex, aroundHexes);

        //Check passenger units arrived
        CheckShipArriveWithPassenger(curHex);

        //Available Workers
        SetupUnitDragOutsideTown(curHex);

        //Working Workers
        SetupUnitDragWorkingInTerrain();
        SetupYieldInTerrain();

        //Town Info
        UpdateTotalFoodIcons();
        SetupStockSlots(curHex);
        RefreshDistilleryStatus();

        //Ship
        SetupShipsInPort(curHex);
        SetupShipsCargoSlot(curHex);

        //Text
        UpdateMoneyText();
    }

    private void BuildTownPresentation()
    {
        Image background = townPanel.GetComponent<Image>();
        background.sprite = townBackground;
        background.color = Color.white;

        townTitle = ColonialPanelText.Add(townHeader, "Colony title", 29);
        townTitle.margin = new Vector4(320, 0, 650, 0);

        TMP_Text title = ColonialPanelText.Add(townBuildingPanel, "Buildings heading", 34);
        title.text = "Colony Buildings";
        title.rectTransform.anchorMin = new Vector2(0, .94f);
        distilleryStatus = ColonialPanelText.Add(townBuildingPanel, "Distillery status", 20);
        distilleryStatus.rectTransform.anchorMin = new Vector2(0, .87f);
        distilleryStatus.rectTransform.anchorMax = new Vector2(1, .94f);

        var grid = new GameObject("Building slots", typeof(RectTransform), typeof(GridLayoutGroup))
            .GetComponent<GridLayoutGroup>();
        var gridRect = (RectTransform)grid.transform;
        gridRect.SetParent(townBuildingPanel, false);
        gridRect.anchorMin = Vector2.zero;
        gridRect.anchorMax = new Vector2(1, .87f);
        gridRect.offsetMin = Vector2.zero;
        gridRect.offsetMax = Vector2.zero;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        grid.cellSize = new Vector2(250, 132);
        grid.spacing = new Vector2(10, 8);
        grid.childAlignment = TextAnchor.MiddleCenter;

        for (int i = 0; i < townBuildingIcons.Length && i < BuildingNames.Length; i++)
        {
            Image slot = AddPanelImage(gridRect, BuildingNames[i], buildingSlot);
            Image icon = AddPanelImage(slot.rectTransform, "Artwork", townBuildingIcons[i]);
            icon.rectTransform.anchorMin = new Vector2(.25f, .23f);
            icon.rectTransform.anchorMax = new Vector2(.75f, .97f);
            icon.preserveAspect = true;

            TMP_Text label = ColonialPanelText.Add(slot.rectTransform, "Building label", 20);
            label.rectTransform.anchorMax = new Vector2(1, .25f);
            label.text = BuildingNames[i];

            if (i == DistilleryIndex)
            {
                slot.raycastTarget = true;
                var button = slot.gameObject.AddComponent<Button>();
                button.targetGraphic = slot;
                button.onClick.AddListener(ToggleDistillery);
                distilleryButtonLabel = label;
            }
        }
    }

    private void ToggleDistillery()
    {
        Town town = GameManager.instance.CurTown;
        if (town == null)
            return;

        town.DistilleryEnabled = !town.DistilleryEnabled;
        RefreshDistilleryStatus();
    }

    public void RefreshDistilleryStatus()
    {
        if (distilleryStatus == null)
            return;

        Town town = GameManager.instance.CurTown;
        string state = town.DistilleryEnabled ? "On" : "Off";
        distilleryButtonLabel.text = $"Rum Distiller  ·  {state}";
        distilleryStatus.text = $"Sugar → Rum  •  1:1, up to {Town.DistilleryCapacity} per turn  •  " +
            $"Sugar in stock: {town.AvailableSugar}  •  Last turn: {town.RumProducedLastTurn} rum";
    }

    private static Image AddPanelImage(RectTransform parent, string objectName, Sprite sprite)
    {
        Image image = new GameObject(objectName, typeof(RectTransform)).AddComponent<Image>();
        RectTransform rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private void SetupYieldInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null && terrainSlot.Hex.YieldID != -1)
            {
                terrainSlot.AdjustActualYield();
            }
        }
    }

    public void RemoveAllYieldIcons()
    {
        centerSlot.RemoveYieldIcons();

        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot == null)
                continue;

            terrainSlot.RemoveYieldIcons();
        }
    }

    public void UpdateLabelQuestionText()
    {
        if (currentSlot == null)
            return;

        string s = string.Format("Select a profession for {0}", currentSlot.Hex.Labor.UnitName);
        labelQuestionText.text = s;
    }

    public void UpdateButtonTextsYield()
    {
        if (currentSlot == null)
            return;

        for (int i = 0; i < btnYieldTexts.Length; i++)
        {
            int id = GameManager.instance.GetIfProductIDDoubledFromExpert(currentSlot.Hex);
            int n = 0;

            if (i == id)
                n = currentSlot.NormalYield[i] * 2;
            else
                n = currentSlot.NormalYield[i];

            string s = string.Format("{0} {1}",
                n, GameManager.instance.ProductData[i].productName);

            btnYieldTexts[i].text = s;
        }
    }

    public void SelectProfession(TerrainSlot slot)
    {
        currentSlot = slot;

        UpdateLabelQuestionText();
        UpdateButtonTextsYield();

        blockImage.SetActive(true);
        professionPanel.SetActive(true);
    }

    public void SelectYield(int i)//Link to Select Profession Button on UI
    {
        Debug.Log($"Select: {i}");

        if (currentSlot != null)
            currentSlot.SelectYield(i);

        blockImage.SetActive(false);
        professionPanel.SetActive(false);

        if (currentSlot.Hex.YieldID == 0)
            UpdateTotalFoodIcons();
    }

    public void SetupParentSpacing(int n, Transform parent, int iconWidth, int parentWidth)
    {
        if (n <= 1)
            return;

        HorizontalLayoutGroup layout = parent.GetComponent<HorizontalLayoutGroup>();

        int totalWidth = iconWidth * n;
        int excessWidth = totalWidth - parentWidth;

        if (excessWidth <= 0)
            return;

        int result = excessWidth / (n - 1);
        layout.spacing = -result;
    }

    public GameObject GenerateFoodIcon()
    {
        GameObject foodObj = Instantiate(yieldIconPrefab, foodParent);
        Image iconImg = foodObj.GetComponent<Image>();

        iconImg.sprite = GameManager.instance.ProductData[0].icons[0];

        return foodObj;
    }

    public void UpdateTotalFoodIcons()
    {
        foreach (GameObject obj in foodIconList)
            Destroy(obj);

        foodIconList.Clear();

        foodText.text = GameManager.instance.CurTown.TotalYieldThisTurn[0].ToString();
        foodText.gameObject.SetActive(true);

        for (int i = 0; i < GameManager.instance.CurTown.TotalYieldThisTurn[0]; i++)
        {
            GameObject iconobj = GenerateFoodIcon();
            foodIconList.Add(iconobj);
        }
        SetupParentSpacing(GameManager.instance.CurTown.TotalYieldThisTurn[0], foodParent, 64, 300);
    }

    public void CheckActiveUIPanel()
    {
        if (townPanel.activeInHierarchy)
            ToggleTownPanel(false);

        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
    }

    public void SetupStockSlots(Hex hex)
    {
        for (int i = 0; i < stockSlots.Length; i++)
        {
            stockSlots[i].StockInit(i, hex.Town, inEurope);
        }
    }

    private void SetupShipsInPort(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, portShipsParent.transform);
                allShipIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, false);
            }
        }
    }

    public void SetupCargoSlot(NavalUnit ship, CargoSlot[] cargoSlots)
    {
        for (int i = 0; i < cargoSlots.Length; i++)
        {
            if (i < ship.CargoHoldNum)
            {
                cargoSlots[i].gameObject.SetActive(true);
                cargoSlots[i].SlotInit(ship, i);
            }
            else
                cargoSlots[i].gameObject.SetActive(false);
        }
    }

    private void SetupShipsCargoSlot(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlots);
                UpdateCargoSlots(firstShip, cargoSlots);

                break;
            }
        }
    }

    private void SetupShipsCargoSlotEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlotsEurope);
                UpdateCargoSlots(firstShip, cargoSlotsEurope);

                break;
            }
        }
    }

    public void SetupStockSlotsEurope()
    {
        for (int i = 0; i < stockSlotsEurope.Length; i++)
        {
            stockSlotsEurope[i].StockInitEurope(i);
        }
    }

    private void DestroyAllShipIcons()
    {
        foreach (GameObject obj in allShipIcons)
        {
            Destroy(obj);
        }
        allShipIcons.Clear();
    }

    private void DisableAllCargoSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }

    public void ToggleStockDragRaycast(bool flag)
    {
        foreach (StockSlot slot in stockSlots)
        {
            slot.ToggleRayCastStockDrag(flag);
        }
    }

    private void DeleteAllCargoDragsInSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            if (slot.CargoDrag != null)
            {
                Destroy(slot.CargoDrag.gameObject);
                slot.CargoDrag = null;
            }
        }
    }

    public void UpdateCargoSlots(NavalUnit ship, CargoSlot[] cargoSlots) //Update icon in ship's hold
    {
        DeleteAllCargoDragsInSlots(cargoSlots);

        for (int i = 0; i < ship.CargoList.Count; i++)
        {
            GameObject cargoDragObj =
                Instantiate(cargoDragPrefab, cargoSlots[i].transform.position, Quaternion.identity, cargoSlots[i].transform);

            CargoDrag cargoDrag = cargoDragObj.GetComponent<CargoDrag>();
            cargoSlots[i].CargoDrag = cargoDrag;

            int productId = ship.CargoList[i].ProductID;
            Sprite icon = GameManager.instance.ProductData[productId].icons[0];

            cargoDrag.CargoDragInit(ship, icon, i);
        }
    }

    public void ToggleEuropePanel(bool flag)
    {
        if (flag == false)
        {
            DestroyAllShipsEuropeIcons();
            DisableAllCargoSlots(cargoSlotsEurope);
            europePanel.SetActive(false);
            inEurope = false;
        }
        else
        {
            townPanel.SetActive(false);
            europePanel.SetActive(true);
            inEurope = true;
            SetupEuropeHeadings();

            SetupShipsToEurope(EuropeManager.instance.ShipsToEurope);
            SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);
            SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);
            SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
            DestroyOldUnitDrag();
            SetupUnitDragInEuropePort();
            SetupStockSlotsEurope();
            UpdateMoneyEuropeText();
        }
    }

    private void SetupEuropeHeadings()
    {
        if (europeHeadingsCreated)
            return;

        RectTransform panel = (RectTransform)europePanel.transform;
        AddEuropeHeading((RectTransform)panel.Find("NamePanel"), "Europe Market", 30, 0);
        AddEuropeHeading((RectTransform)panel.Find("UnitPanel/InboundPanel"), "Inbound to Europe", 23, 3);
        AddEuropeHeading((RectTransform)panel.Find("UnitPanel/OutboundPanel"), "Bound for the New World", 23, 3);
        AddEuropeHeading((RectTransform)panel.Find("UnitPanel/PortPanel"), "Ships in Port", 23, 3);
        AddEuropeHeading((RectTransform)panel.Find("UnitPanel/UnitPanel"), "Passengers", 23, 3);
        europeHeadingsCreated = true;
    }

    private static void AddEuropeHeading(RectTransform parent, string heading, float size, float inset)
    {
        if (parent == null)
            return;

        TMP_Text text = ColonialPanelText.Add(parent, heading + " heading", size);
        text.text = heading;
        text.rectTransform.anchorMin = new Vector2(0, 1);
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(0, -46 - inset);
        text.rectTransform.offsetMax = new Vector2(0, -inset);
    }

    public void CheckEuropePanel()
    {
        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
        else
            ToggleEuropePanel(true);
    }

    private void SetupShipsToEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, toEuropeShipsParent.transform);
            allShipToEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void DestroyShipIcons(List<GameObject> shipList)
    {
        foreach (GameObject obj in shipList)
        {
            Destroy(obj);
        }
        shipList.Clear();
    }

    private void DestroyAllShipsEuropeIcons()
    {
        DestroyShipIcons(allShipToEuropeIcons);
        DestroyShipIcons(allShipFromEuropeIcons);
        DestroyShipIcons(allShipInEuropeIcons);
    }

    public void SetupShipsInEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
                allShipInEuropeIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, true);
            }
        }
    }

    public void UpdateMoneyText()
    {
        moneyText.text = $"{GameManager.instance.PlayerFaction.Money:N0} gold";
    }

    public void UpdateMoneyEuropeText()
    {
        moneyEuropeText.text = $"{GameManager.instance.PlayerFaction.Money:N0} gold";
    }

    private void SetupShipsFromEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, fromEuropeShipsParent.transform);
            allShipFromEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void UpdateIconsFromEuropeToNewWorld()
    {
        DestroyShipIcons(allShipFromEuropeIcons);
        SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);

        DestroyShipIcons(AllShipInEuropeIcons);
        SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);

        DeleteAllCargoDragsInSlots(cargoSlotsEurope);
        DisableAllCargoSlots(cargoSlotsEurope);
        SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
    }

    public void ShowColonyClearLandText()
    {
        DialogManager.instance.ShowColonyClearLandText();
    }

    public void ShowColonyNotEnoughToolsText(int n)
    {
        DialogManager.instance.ShowColonyNotEnoughToolsText(n);
    }

    public void ShowColonyHasOtherTownAroundText()
    {
        DialogManager.instance.ShowColonyHasOtherTownAround();
    }

    //Setup selected ship's cargo slot in New World
    public void SetupSelectedShipsCargoSlot(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlots);
        UpdateCargoSlots(ship, cargoSlots);
    }

    //Setup selected ship's cargo slot in Europe
    public void SetupSelectedShipsCargoSlotEurope(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlotsEurope);
        UpdateCargoSlots(ship, cargoSlotsEurope);
    }

    public void TogglePurchasePanel(bool flag)
    {
        purchaseShipPanel.SetActive(flag);
    }

    public void AddNewShipInEurope(int i)
    {
        if (!GameManager.instance.CheckShipPriceAndMoney(i))
            return;

        NavalUnit ship = GameManager.instance.GenerateHiddenShip(i);
        EuropeManager.instance.ShipsInEurope.Add(ship);

        //Hide ship game object in map01
        ship.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
        allShipInEuropeIcons.Add(unitObj);

        ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
        shipIcon.UnitInit(ship, true);

        GameManager.instance.PayShipPrice(i);
        UpdateMoneyEuropeText();
        TogglePurchasePanel(false);

        SetupSelectedShipsCargoSlotEurope(ship);
    }

    public void ToggleOrderPanel(bool flag)
    {
        blockImage.SetActive(flag);
        orderPanel.SetActive(flag);
    }

    public void CheckShipArriveWithPassenger(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                NavalUnit ship = (NavalUnit)unit;
                GameManager.instance.CheckPassengerArriving(ship, hex, ship.Faction);
            }
        }
    }

    private void SwapUnitMemberInTownToTheFront(List<Unit> unitList)
    {
        if (curLandUnit == null)
            return;

        int i = unitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        Unit unit = unitList[i];

        unitList.RemoveAt(i);
        unitList.Insert(0, unit);
    }

    private void SwapUnitMemberInEuropeToTheFront(List<LandUnit> landUnitList)
    {
        if (curLandUnit == null)
            return;

        int i = landUnitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        LandUnit landUnit = landUnitList[i];

        landUnitList.RemoveAt(i);
        landUnitList.Insert(0, landUnit);
    }

    private void MoveToTheFront()
    {
        if (inEurope)
            SwapUnitMemberInEuropeToTheFront(EuropeManager.instance.LandUnitsInEurope);
        else
            SwapUnitMemberInTownToTheFront(GameManager.instance.CurTown.CurHex.UnitsInHex);
    }

    public void SetOrderForLandUnit(int i) //Map with Order Button
    {
        if (curLandUnit == null)
            return;

        switch (i)
        {
            case 0:
                curLandUnit.UnitStatus = UnitStatus.None;
                curUnitIcon.CheckStatusIcon();
                break;
            case 1:
                curLandUnit.UnitStatus = UnitStatus.ToBoard;
                curUnitIcon.CheckStatusIcon();
                break;
            case 2:
                MoveToTheFront();
                DestroyOldUnitDrag();

                if (inEurope)
                    SetupUnitDragInEuropePort();
                else
                {
                    SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex);
                    SetupUnitDragWorkingInTerrain();
                }
                break;
        }
        ToggleOrderPanel(false);
    }

    public void ToggleTrainPanel(bool flag)
    {
        if (flag)
        {
            if (recruitmentButtons.Count == 0)
                BuildRecruitmentGrid();

            for (int i = 0; i < recruitmentButtons.Count; i++)
                recruitmentButtons[i].interactable = GameManager.instance.CheckLandUnitPriceAndMoney(recruitmentIds[i]);
        }
        trainUnitPanel.SetActive(flag);
    }

    private void BuildRecruitmentGrid()
    {
        var panel = (RectTransform)trainUnitPanel.transform.Find("SelectPanel");
        for (int i = 0; i < panel.childCount; i++)
            panel.GetChild(i).gameObject.SetActive(false);

        var grid = panel.gameObject.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.cellSize = new Vector2(247, 112);
        grid.spacing = new Vector2(8, 8);

        LandUnitData[] available = GameManager.instance.LandUnitData;
        for (int id = 0; id < available.Length; id++)
        {
            LandUnitData data = available[id];
            if (data.price <= 0 || data.landUnitType == LandUnitType.PlainIndians ||
                data.landUnitType == LandUnitType.TropicalIndians)
                continue;

            Image card = AddPanelImage(panel, data.unitName, buildingSlot);
            card.raycastTarget = true;
            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card;
            int selectedId = id;
            button.onClick.AddListener(() => CreateUnitDragInEuropePort(selectedId));
            recruitmentButtons.Add(button);
            recruitmentIds.Add(id);

            Image portrait = AddPanelImage(card.rectTransform, "Unit icon", data.unitIcon);
            portrait.rectTransform.anchorMin = new Vector2(.02f, .06f);
            portrait.rectTransform.anchorMax = new Vector2(.33f, .94f);
            portrait.preserveAspect = true;

            TMP_Text label = ColonialPanelText.Add(card.rectTransform, "Recruitment price", 19);
            label.rectTransform.anchorMin = new Vector2(.34f, 0);
            label.rectTransform.anchorMax = new Vector2(.97f, 1);
            label.text = $"{data.unitName}\n{data.price} gold";
        }
    }

    public void CreateUnitDragInEuropePort(int i) //Map with Train Each Unit Button
    {
        if (!GameManager.instance.CheckLandUnitPriceAndMoney(i))
            return;

        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);

        GameManager.instance.PayUnitPrice(i);
        UpdateMoneyEuropeText();
        ToggleTrainPanel(false);
    }

    public void SetupUnitDragInEuropePort()
    {
        foreach (LandUnit unit in EuropeManager.instance.LandUnitsInEurope)
        {
            if (unit.UnitType == UnitType.Land)
            {
                if (unit.UnitStatus == UnitStatus.None || unit.UnitStatus == UnitStatus.ToBoard
                    || unit.UnitStatus == UnitStatus.Hidden)
                {
                    GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
                    waitingLandUnitsInEuropeIcons.Add(unitObj);

                    UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                    unitDrag.UnitInit(unit);
                    unitDrag.CheckStatusIcon();
                }
            }
        }
    }

    public void CreateRandomImmigrantsUnitDragInEuropePort(int i) //Create random immigrants to new world
    {
        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);
    }
}
