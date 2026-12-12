using TMPro;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;

    [SerializeField] private FactionData[] nationProfiles;
    [SerializeField] private RectTransform profilePanel;
    private TMP_Text profileText;
    [SerializeField] private ColonialUiTheme theme;
    private Toggle[] nationToggles;
    private readonly TMP_Text[] briefingBodies = new TMP_Text[3];
    private readonly Image[] briefingPortraits = new Image[3];

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;

    private void Start()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
            theme.SkinButton(button, button.name == "StartGameButton");

        StyleNationCards();
        for (int i = 0; i < panels.Length; i++)
            CreateBriefing(i);

        profileText = ColonialUiTheme.Label(profilePanel, "Nation profile", "", 31, ColonialUiTheme.Cream);
        profileText.margin = new Vector4(36, 44, 36, 30);
        profileText.alignment = TextAlignmentOptions.TopLeft;
        SelectEuropeNation(index);
    }

    public void SelectEuropeNation(int i)
    {
        index = i;
        Settings.playerNationId = index;

        if (leaderSprites[index] != null)
            leaderImage.sprite = leaderSprites[index];

        FactionData profile = nationProfiles[index];
        if (nationToggles[index] != null)
            nationToggles[index].SetIsOnWithoutNotify(true);
        string unitName = System.Text.RegularExpressions.Regex.Replace(
            profile.expeditionUnit.ToString(), "(?<!^)([A-Z])", " $1");
        string movement = profile.openingMoveBonus > 0
            ? $"\nOpening ship movement  +{profile.openingMoveBonus}"
            : "";
        profileText.text = $"<size=135%>{NationDisplayName(profile.nation)}</size>\n{profile.leaderName}\n\n" +
            $"{profile.leaderSummary}\n\n<size=115%>Expedition</size>\n" +
            $"Starting gold  +{profile.startingGoldBonus}{movement}\nStarting specialist  {unitName}";
    }

    private static string NationDisplayName(Nation nation)
    {
        return nation == Nation.Netherland ? "Netherlands" : nation.ToString();
    }

    private void StyleNationCards()
    {
        nationToggles = new Toggle[nationProfiles.Length];
        foreach (Toggle toggle in GetComponentsInChildren<Toggle>(true))
        {
            TMP_Text name = toggle.GetComponentInChildren<TMP_Text>(true);
            if (name == null)
                continue;

            for (int i = 0; i < nationProfiles.Length; i++)
            {
                FactionData profile = nationProfiles[i];
                if (name.text.Trim() != profile.nation.ToString())
                    continue;

                nationToggles[i] = toggle;
                name.text = NationDisplayName(profile.nation);
                name.color = ColonialUiTheme.Cream;
                name.enableAutoSizing = true;
                name.fontSizeMin = 19;
                name.fontSizeMax = 29;
                if (toggle.targetGraphic is Image background)
                    ColonialUiTheme.Apply(background, theme.button, Color.white);
                if (toggle.graphic is Image selected)
                    ColonialUiTheme.Apply(selected, theme.primaryButton, new Color(1, 1, 1, .36f));
                foreach (Image child in toggle.GetComponentsInChildren<Image>(true))
                {
                    if (child.name == "LeaderImage")
                        ColonialUiTheme.Apply(child, profile.leaderSprite, Color.white, true);
                    else if (child.name == "FlagImage")
                        ColonialUiTheme.Apply(child, profile.flagIcon, Color.white, true);
                }
                break;
            }
        }

        foreach (ScrollRect scroll in GetComponentsInChildren<ScrollRect>(true))
        {
            scroll.horizontal = false;
            if (scroll.horizontalScrollbar != null)
                scroll.horizontalScrollbar.gameObject.SetActive(false);
        }
    }

    private void CreateBriefing(int step)
    {
        RectTransform root = (RectTransform)panels[step].transform;
        var backdrop = root.GetChild(0).GetComponent<Image>();
        ColonialUiTheme.Place(backdrop.rectTransform, 0, 0, 1, 1);
        ColonialUiTheme.Apply(backdrop, step == 2 ? theme.map : theme.harbor, new Color(.54f, .50f, .41f));
        backdrop.raycastTarget = false;

        Button next = root.GetComponentInChildren<Button>(true);
        Image card = ColonialUiTheme.Picture(root, "Expedition briefing", theme.panel);
        ColonialUiTheme.Place(card.rectTransform, .09f, .11f, .91f, .39f);
        string title = step == 0 ? "Expedition Orders" : step == 1 ? "Prepare to Sail" : "Departure";
        TMP_Text header = ColonialUiTheme.Label(card.rectTransform, "Briefing title", title, 45, ColonialUiTheme.Gold);
        header.alignment = TextAlignmentOptions.Left;
        ColonialUiTheme.Place(header.rectTransform, .055f, .69f, .94f, .94f);

        TMP_Text body = ColonialUiTheme.Label(card.rectTransform, "Briefing text", "", 31, ColonialUiTheme.Cream);
        body.alignment = TextAlignmentOptions.TopLeft;
        ColonialUiTheme.Place(body.rectTransform, .055f, .32f, .92f, .68f);
        briefingBodies[step] = body;

        Sprite portrait = step == 0 ? null : theme.dialoguePortraits[0];
        Image figure = ColonialUiTheme.Picture(root, "Briefing portrait", portrait, true);
        ColonialUiTheme.Place(figure.rectTransform, .65f, .39f, .89f, .91f);
        briefingPortraits[step] = figure;

        var rect = (RectTransform)next.transform;
        rect.SetParent(card.rectTransform, false);
        ColonialUiTheme.Place(rect, .055f, .08f, .28f, .27f);
        theme.SkinButton(next, true);
        TMP_Text label = next.GetComponentInChildren<TMP_Text>(true);
        label.text = step == 2 ? "Begin Voyage" : "Continue";
        label.alignment = TextAlignmentOptions.Center;
        ColonialUiTheme.Place(label.rectTransform, .05f, .06f, .95f, .94f);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        FactionData profile = nationProfiles[index];
        string nation = profile.nation == Nation.Netherland ? "the Netherlands" : profile.nation.ToString();
        briefingBodies[0].text = $"{profile.leaderName}, lead the expedition for {nation}. Find a sheltered landing site, establish a colony, and begin trade with Europe.";
        briefingBodies[1].text = $"Your crew is ready to sail for {nation}. Supply the expedition and follow the coast until you find a suitable landing site.";
        briefingBodies[2].text = "Your expedition has left port. Select a ship and right-click an adjacent hex to sail. Open the Europe market with E.";
        briefingPortraits[0].sprite = profile.leaderSprite;
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
