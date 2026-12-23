using UnityEngine;

internal sealed class ChurchDialogue
{
    [System.Serializable]
    sealed class Lines
    {
        public string opening, question, answer, reminder;
    }

    enum Page { Closed, Opening, Answer, Reminder }

    readonly Lines lines = JsonUtility.FromJson<Lines>(
        Resources.Load<TextAsset>("ChurchDialogue").text);
    readonly Texture2D bettorPortrait = Resources.Load<Texture2D>("PROVISIONAL_BettorPortrait");
    readonly Texture2D playerPortrait = Resources.Load<Texture2D>("PROVISIONAL_PlayerPortrait");
    Page page;
    readonly GameState state;

    internal ChurchDialogue(GameState state) => this.state = state;
    internal bool IsOpen => page != Page.Closed;

    internal void Open()
    {
        page = state.HeardDemand ? Page.Reminder : Page.Opening;
        Trace();
    }

    internal bool Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Alpha2)
            || (page != Page.Opening && Input.GetKeyDown(KeyCode.E)))
        {
            page = Page.Closed;
            Trace();
            return true;
        }
        else if (page == Page.Opening && Input.GetKeyDown(KeyCode.Alpha1))
        {
            state.HearDemand();
            page = Page.Answer;
            Trace();
        }
        return false;
    }

    internal void Draw(string prompt, string thought)
    {
        if (!IsOpen && prompt == null && thought == null) return;

        float scale = Mathf.Clamp(Screen.width / 960f, 0.55f, 1.5f);
        var previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;
        if (!IsOpen && thought == null)
        {
            float promptWidth = Mathf.Min(width - 24, 320);
            GUI.Box(new Rect((width - promptWidth) / 2, 16, promptWidth, 36), prompt);
        }
        else
        {
            float panelWidth = Mathf.Min(width - 32, 680);
            float left = (width - panelWidth) / 2;
            const float top = 16, panelHeight = 112;
            var previousColor = GUI.color;
            GUI.color = new Color(0.06f, 0.11f, 0.15f, 0.97f);
            GUI.DrawTexture(new Rect(left, top, panelWidth, panelHeight), Texture2D.whiteTexture);
            GUI.color = previousColor;
            var text = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            GUI.DrawTexture(new Rect(left + 9, top + 12, 76, 76), playerPortrait, ScaleMode.ScaleToFit);
            if (IsOpen)
                GUI.DrawTexture(new Rect(left + panelWidth - 85, top + 12, 76, 76),
                    bettorPortrait, ScaleMode.ScaleToFit);
            float contentWidth = panelWidth - (IsOpen ? 188 : 108);
            float contentLeft = left + 94;
            string speech = !IsOpen ? thought : page == Page.Opening ? lines.opening
                : page == Page.Answer ? lines.answer : lines.reminder;
            GUI.Label(new Rect(contentLeft, top + 8, contentWidth, 24),
                IsOpen ? "BETTOR" : "THOUGHT", text);
            GUI.Label(new Rect(contentLeft, top + 32, contentWidth, 48), speech, text);
            string controls = !IsOpen ? prompt : page == Page.Opening
                ? lines.question + "      2  Leave" : "E  Close";
            if (controls != null)
                GUI.Label(new Rect(contentLeft, top + 79, contentWidth, 30), controls, text);
        }
        GUI.matrix = previous;
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    void Trace() => Debug.Log($"OGG dialogue: {page}");
}
