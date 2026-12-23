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
    Page page;
    bool heardDemand;
    internal bool IsOpen => page != Page.Closed;

    internal void Open()
    {
        page = heardDemand ? Page.Reminder : Page.Opening;
        Trace();
    }

    internal void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Alpha2)
            || (page != Page.Opening && Input.GetKeyDown(KeyCode.E)))
        {
            page = Page.Closed;
            Trace();
        }
        else if (page == Page.Opening && Input.GetKeyDown(KeyCode.Alpha1))
        {
            heardDemand = true;
            page = Page.Answer;
            Trace();
        }
    }

    internal void Draw(bool canTalk)
    {
        if (!IsOpen && !canTalk) return;

        float scale = Mathf.Clamp(Screen.width / 960f, 0.55f, 1.5f);
        var previous = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;
        float height = Screen.height / scale;
        if (!IsOpen)
        {
            GUI.Box(new Rect((width - 184) / 2, 16, 184, 36), "E  TALK · FREE");
        }
        else
        {
            float panelWidth = Mathf.Min(width - 32, 590);
            float left = (width - panelWidth) / 2;
            float top = height - 134;
            var panel = new Rect(left, top, panelWidth, 118);
            var previousColor = GUI.color;
            GUI.color = new Color(0.06f, 0.11f, 0.15f, 0.97f);
            GUI.DrawTexture(panel, Texture2D.whiteTexture);
            GUI.color = previousColor;
            var text = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
            string speech = page == Page.Opening ? lines.opening
                : page == Page.Answer ? lines.answer : lines.reminder;
            GUI.Label(new Rect(left + 14, top + 8, panelWidth - 28, 24), "BETTOR", text);
            GUI.Label(new Rect(left + 14, top + 35, panelWidth - 28, 48), speech, text);
            string controls = page == Page.Opening ? lines.question + "      2  Leave" : "E  Close";
            GUI.Label(new Rect(left + 14, top + 87, panelWidth - 28, 25), controls, text);
        }
        GUI.matrix = previous;
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    void Trace() => Debug.Log($"OGG dialogue: {page}");
}
