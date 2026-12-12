using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    [SerializeField]
    private TMP_Text notiText;
    public TMP_Text NotiText { get { return notiText; } set { notiText = value; } }

    [SerializeField]
    private TMP_Text yesText;

    [SerializeField]
    private TMP_Text noText;

    [SerializeField]
    private Button btnYes;

    [SerializeField]
    private Button btnNo;

    [SerializeField]
    private Button btnOkay;

    [SerializeField]
    private TMP_Text okayText;

    [SerializeField]
    private Image charImage;

    [Header("Combat Dialog")]

    //Attacker
    [SerializeField]
    private Image attackerFactionImage;

    [SerializeField]
    private Image[] attackerImage;

    [SerializeField]
    private TMP_Text[] attackerNameText;

    [SerializeField]
    private TMP_Text[] attackerStrText;

    //Defender
    [SerializeField]
    private Image defenderFactionImage;

    [SerializeField]
    private Image[] defenderImage;

    [SerializeField]
    private TMP_Text[] defenderNameText;

    [SerializeField]
    private TMP_Text[] defenderStrText;

    private DialogManager dialogMgr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogMgr = DialogManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyTheme(ColonialUiTheme theme, Sprite portrait, string heading)
    {
        var root = (RectTransform)transform;
        var background = GetComponent<Image>();
        ColonialUiTheme.Apply(background, theme.panel, Color.white);

        root.sizeDelta = new Vector2(1200, 630);
        var title = ColonialUiTheme.Label(root, "Dialogue heading", heading, 45, ColonialUiTheme.Gold);
        ColonialUiTheme.Place(title.rectTransform, .34f, .76f, .94f, .91f);
        title.alignment = TextAlignmentOptions.Left;

        if (charImage == null)
            charImage = ColonialUiTheme.Picture(root, "Dialogue portrait", portrait, true);
        else
            charImage.rectTransform.SetParent(root, false);

        charImage.preserveAspect = true;
        charImage.raycastTarget = false;
        ColonialUiTheme.Place(charImage.rectTransform, .035f, .09f, .32f, .90f);

        if (notiText != null)
        {
            notiText.rectTransform.SetParent(root, false);
            ColonialUiTheme.Place(notiText.rectTransform, .34f, .29f, .94f, .75f);
            notiText.color = ColonialUiTheme.Cream;
            notiText.enableAutoSizing = true;
            notiText.fontSizeMin = 21;
            notiText.fontSizeMax = 33;
            notiText.alignment = TextAlignmentOptions.TopLeft;
            notiText.margin = Vector4.zero;
        }

        foreach (Transform child in root)
        {
            if ((child.name == "NotiPanel" || child.name == "AnswerPanel") && child.TryGetComponent<Image>(out var legacy))
                legacy.enabled = false;
        }

        PlaceChoice(theme, btnYes, .34f, .62f, true);
        PlaceChoice(theme, btnNo, .65f, .94f, false);
        PlaceChoice(theme, btnOkay, .34f, .66f, true);
    }

    private void PlaceChoice(ColonialUiTheme theme, Button choice, float left, float right, bool primary)
    {
        if (choice == null)
            return;

        var rect = (RectTransform)choice.transform;
        rect.SetParent(transform, false);
        ColonialUiTheme.Place(rect, left, .10f, right, .24f);
        theme.SkinButton(choice, primary);
        TMP_Text label = choice.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            ColonialUiTheme.Place(label.rectTransform, .05f, .06f, .95f, .94f);
            label.alignment = TextAlignmentOptions.Center;
            label.margin = Vector4.zero;
        }
    }

    public void DialogGoToEuropeInit(DialogData data)
    {
        if (notiText != null)
            notiText.text = data.question;

        if (yesText != null)
            yesText.text = data.answers[0];

        if (noText != null)
            noText.text = data.answers[1];
    }

    public void DialogCombatAnalysisInit(Unit attacker, Unit defender)
    {
        //Debug.Log(attackerFactionImage);
        attackerFactionImage.sprite = attacker.Faction.ShieldIcon;
        attackerImage[0].sprite = attacker.UnitSprite.sprite;
        attackerNameText[0].text = attacker.UnitName;
        attackerStrText[0].text = attacker.Strength.ToString();

        defenderFactionImage.sprite = defender.Faction.ShieldIcon;
        defenderImage[0].sprite = defender.UnitSprite.sprite;
        defenderNameText[0].text = defender.UnitName;
        defenderStrText[0].text = defender.Strength.ToString();
    }

    public void DialogCombatResultInit(Unit winner, Unit loser)
    {
        if (notiText != null)
            notiText.text =
                ($"<color=yellow>{winner.Faction.Nation} {winner.UnitName}</color> defeats " +
                $"<color=yellow>{loser.Faction.Nation} {loser.UnitName}</color> ");

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleArmyDialog(false));
        }
    }

    public void DialogFactionIntroInit(Faction faction)
    {
        if (charImage != null && faction.LeaderSprite != null)
            charImage.sprite = faction.LeaderSprite;

        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"Greetings and welcome to <color=yellow>New {faction.Nation}</color>. " +
                    $"We have justly claimed all of this land in the name of King of " +
                    $"<color=yellow>{faction.Nation}</color>. Please do not interfere with us. " +
                    $"We propose a <color=yellow>peace treaty</color>. Do you agree?");
            else
                notiText.text =
                    ($"{faction.LeaderName} welcomes you on behalf of the " +
                    $"<color=yellow>{faction.Nation}</color> nation. " +
                    "We propose peace and trade between our communities. Will you accept?");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void ShowNotiText(string s)
    {
        notiText.text = s;

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void ThisMeansWar(Faction faction)
    {
        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"This means you are at war with <color=yellow>{faction.Nation}</color> already. " +
                    $"See you on the battlefield!");
            else
                notiText.text =
                    ($"My tribe, <color=yellow>{faction.Nation}</color> tribe will kill all of you. " +
                    $"Prepare to Die!!!");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.AttackAfterDeclareWar());
        }
    }

    public void ToDeclareWarQuestion(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"We are currently at peace with <color=yellow>{faction.Nation}</color>. " +
                $"Do you really want to attack?");
        }

        if (yesText != null)
            yesText.text = ($"Yes, let's declare WAR on them!!!");

        if (noText != null)
            noText.text = ($"No, call off the attack.");

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void YouHaveDeclaredWarByAttack(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"You are now at war with <color=yellow>{faction.Nation}</color>.");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void PriceInEuropeChange(string productName, string newPrice)
    {
        if (notiText != null)
        {
            notiText.text = 
                $"<color=yellow>{productName}</color> price in Europe changes to <color=yellow>{newPrice}</color>.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleTradeDialog(false));
        }
    }

    public void NotifyAboutImmigrantsWaiting(string unitName)
    {
        if (notiText != null)
        {
            notiText.text =
                $"Due to religious unrest, <color=yellow>{unitName}</color> wants to immigrate to the new world. " +
                $"They are waiting at your Europe home port. Press <color=yellow>E</color>.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleReligiousDialog(false));
        }
    }

    public void NotifyAboutMakingLandFall()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Press <color=yellow>Tab</color> to select other <color=yellow>Land Units</color>. " +
                $"Then right click on land to make landfall.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
        }
    }

    public void NotifyAboutBuildingSettlement()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Find a suitable clear land and press <color=yellow>B</color> to build a settlement. " +
                $"You can press <color=yellow>P</color> to cut trees.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleColonyDialog(false));
        }
    }
}
