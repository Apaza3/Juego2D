using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("Configuración de Texto")]
    public TextMeshProUGUI textDisplay;
    [TextArea(3, 10)] public string[] sentences;
    public float typingSpeed = 0.04f;
    public float autoAdvanceDelay = 2f;

    [Header("Referencias de Escena")]
    public Image blackScreen;
    public RectTransform uiContainer;
    public Transform leftWall, rightWall;
    public PlayerController player;
    public PlayerParry parryScript;
    public MiniBossAI boss;
    public SpriteRenderer guideRenderer;

    [Header("UI Dinámica")]
    public GameObject choicePanel;
    public Button[] choiceButtons; 
    public TextMeshProUGUI bossHPText;
    public GameObject playerBarsContainer; // Arrastra 'ContenedorBarrasUI' aquí

    private int index = 0;
    private bool isTyping = false, isChoosing = false;
    private int selectedButtonIndex = 0;
    private bool waitingForA = false, waitingForD = false, waitingForDash = false, waitingForParry = false;
    private Vector3 lWallTarget, rWallTarget;
    private Vector2 uiTarget;
    private GameObject tutorialProjectile; 
    private Coroutine currentDialogueJob;

    void Awake()
    {
        lWallTarget = leftWall.position; 
        rWallTarget = rightWall.position;
        uiTarget = uiContainer.anchoredPosition;

        // APAGADO INICIAL DE UI DINÁMICA
        if (choicePanel != null) choicePanel.SetActive(false);
        if (bossHPText != null) bossHPText.gameObject.SetActive(false);
        if (playerBarsContainer != null) playerBarsContainer.SetActive(false); // Oculta vida/escudo jugador
        
        leftWall.position += Vector3.left * 20f; 
        rightWall.position += Vector3.right * 20f;
    }

    void Start() { StartCoroutine(StartTutorialFade()); }

    IEnumerator StartTutorialFade()
    {
        yield return new WaitForSeconds(1f);
        float t = 1;
        while (t > 0) { 
            t -= Time.deltaTime; 
            blackScreen.color = new Color(0,0,0,t); 
            yield return null; 
        }
        uiContainer.anchoredPosition = uiTarget; 
        currentDialogueJob = StartCoroutine(TypeSentence());
    }

    void Update()
    {
        if (isChoosing) {
            if (Input.GetKeyDown(KeyCode.A)) UpdateChoiceUI(0);
            if (Input.GetKeyDown(KeyCode.D)) UpdateChoiceUI(1);
            if (Input.GetKeyDown(KeyCode.Space)) {
                choiceButtons[selectedButtonIndex].onClick.Invoke(); 
            }
            return;
        }

        HandleTutorialInputs();

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (boss.isCombatActive || isChoosing) return;

            if (isTyping) {
                StopCoroutine(currentDialogueJob);
                textDisplay.text = sentences[index];
                isTyping = false;
                StartCoroutine(WaitToAdvance());
            } 
            else if (!IsActionRequiredIndex()) {
                NextSentence();
            }
        }
    }

    IEnumerator WaitToAdvance() {
        yield return new WaitForSecondsRealtime(0.2f);
        CheckPostTypingEvents();
    }

    void UpdateChoiceUI(int targetIndex) {
        selectedButtonIndex = targetIndex;
        for (int i = 0; i < choiceButtons.Length; i++) {
            choiceButtons[i].image.color = (i == selectedButtonIndex) ? Color.yellow : Color.white;
            choiceButtons[i].transform.localScale = (i == selectedButtonIndex) ? Vector3.one * 1.2f : Vector3.one;
        }
    }

    void HandleTutorialInputs()
    {
        if (waitingForA && Input.GetKeyDown(KeyCode.A)) { waitingForA = false; waitingForD = true; }
        else if (waitingForD && Input.GetKeyDown(KeyCode.D)) { waitingForD = false; NextSentence(); }
        else if (waitingForDash && (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) && Input.GetKeyDown(KeyCode.Space))
        { waitingForDash = false; NextSentence(); }
        else if (waitingForParry && Time.timeScale == 0f && Input.GetKeyDown(KeyCode.Space))
        { Time.timeScale = 1f; parryScript.ExecuteParry(); waitingForParry = false; NextSentence(); }
    }

    bool IsActionRequiredIndex() => index == 17 || index == 18 || index == 21 || index == 22 || index == 26 || index == 30;

    public void OnBossDefeated() { 
        boss.isCombatActive = false; 
        boss.StopAndCenter(); 
        TriggerSpecificElement(28); 
    }

    public void TriggerSpecificElement(int targetIndex) {
        index = targetIndex;
        if (currentDialogueJob != null) StopCoroutine(currentDialogueJob);
        currentDialogueJob = StartCoroutine(TypeSentence());
    }

    IEnumerator TypeSentence()
    {
        isTyping = true; textDisplay.text = "";
        foreach (char letter in sentences[index].ToCharArray()) {
            textDisplay.text += letter; yield return new WaitForSecondsRealtime(typingSpeed);
        }
        isTyping = false;
        CheckPostTypingEvents();
    }

    void CheckPostTypingEvents() {
        if (index == 26 || index == 27) {
            Invoke("ClearText", 1f);
        } else if (index == 30) {
            isChoosing = true; 
            player.canMove = false; 
            choicePanel.SetActive(true); 
            UpdateChoiceUI(0);
        } else if (!IsActionRequiredIndex()) {
            Invoke("NextSentence", autoAdvanceDelay);
        }
    }

    void ClearText() { textDisplay.text = ""; }

    public void NextSentence()
    {
        CancelInvoke("NextSentence");
        if (index < sentences.Length - 1) {
            index++; 
            CheckTriggers(); 
            if (currentDialogueJob != null) StopCoroutine(currentDialogueJob);
            currentDialogueJob = StartCoroutine(TypeSentence());
        }
    }

    void CheckTriggers()
    {
        if (index == 6) { StartCoroutine(Slide(leftWall, lWallTarget)); StartCoroutine(Slide(rightWall, rWallTarget)); }
        
        // ELEMENTO 16: ACTIVAR UI DEL JUGADOR
        if (index == 16) {
            if (playerBarsContainer != null) playerBarsContainer.SetActive(true);
        }

        if (index == 17) { player.canMove = true; waitingForA = true; }
        if (index == 18) waitingForDash = true;

        if (index == 21) { 
            if(bossHPText != null) bossHPText.gameObject.SetActive(true);
            tutorialProjectile = boss.ShootTutorialProjectile(); 
            StartCoroutine(MonitorDistance()); 
        }

        if (index == 26) { boss.isCombatActive = true; parryScript.canParry = true; }
        if (index == 31) { 
            boss.MoveSlightlyDown(); 
            if (guideRenderer != null) guideRenderer.color = Color.black; 
        }
    }

    IEnumerator MonitorDistance() {
        while (tutorialProjectile != null) {
            if (Vector2.Distance(tutorialProjectile.transform.position, player.transform.position) < 4.5f) {
                Time.timeScale = 0f; waitingForParry = true; NextSentence(); yield break;
            } yield return null;
        }
    }

    public void SelectOption(string response) { 
        isChoosing = false; 
        player.canMove = true; 
        choicePanel.SetActive(false); 
        NextSentence(); 
    }

    IEnumerator Slide(Transform o, Vector3 t) { float e = 0; Vector3 s = o.position; while (e < 1) { o.position = Vector3.Lerp(s, t, e); e += Time.unscaledDeltaTime; yield return null; } o.position = t; }
    IEnumerator SlideUI(RectTransform u, Vector2 t) { float e = 0; Vector2 s = u.anchoredPosition; while (e < 1) { u.anchoredPosition = Vector2.Lerp(s, t, e); e += Time.unscaledDeltaTime; yield return null; } u.anchoredPosition = t; }
}