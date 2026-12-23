using System;
using UnityEngine;

internal sealed class SliceDialogue
{
    [Serializable]
    sealed class Text
    {
        public string[] opening, overheard, investigation, blackmail, death, afterBlackmail, afterDeath;
        public string warning, suspicious, confront, follow;
    }

    readonly Text text = JsonUtility.FromJson<Text>(Resources.Load<TextAsset>("M1Placeholder").text);
    readonly Texture2D portraits = Resources.Load<Texture2D>("M1PortraitReference");
    readonly GameState state;
    string[] lines;
    string[] speakers;
    string confirm;
    GameState.Route pendingRoute;
    int line;
    bool opening, showingConsequence;

    internal SliceDialogue(GameState state)
    {
        this.state = state;
        if (!state.HeardDemand)
        {
            opening = true;
            Show(text.opening, new[] { "MAN", "MAN", "MAN", "ADAM", "MAN" });
        }
    }

    internal bool IsOpen => lines != null;
    internal bool Opening => opening;
    internal string Thought { get; private set; }
    internal bool HasBarMenu => state.Location == GameState.Place.Bar;

    void Show(string[] content, string[] roles = null)
    {
        lines = content;
        speakers = roles;
        line = 0;
        Thought = null;
    }

    internal void Update()
    {
        if (IsOpen)
        {
            if (confirm != null)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) Close();
                else if (Input.GetKeyDown(KeyCode.E)) CommitRoute();
                return;
            }
            if (Input.GetKeyDown(KeyCode.E) && ++line >= lines.Length)
            {
                Close();
                if (showingConsequence)
                {
                    showingConsequence = false;
                    state.SeeConsequence();
                    Save("slice complete FREE");
                }
                if (opening)
                {
                    opening = false;
                    state.HearDemand();
                    Save("opening complete");
                    Thought = "*July 2nd. Eight o'clock. I should start at the bar.*";
                }
            }
            return;
        }
        if (!HasBarMenu) return;
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (state.Overhear())
            {
                Save("overheard FREE");
                int window = state.BarVisits == 1 ? 0 : 1;
                Show(new[] { text.overheard[window], "*Frankie. July 2nd.*" },
                    new[] { "VOICES", "ADAM" });
            }
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && state.FrankRoute == GameState.Route.Undecided)
        {
            if (state.Investigate())
            {
                Save("investigated 1 block");
                Show(text.investigation);
            }
            else if (state.HasEvidence) Show(text.investigation);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) && state.FrankRoute == GameState.Route.Undecided)
        {
            if (!state.BarSuspects)
            {
                state.AskAround();
                Save("BAR_DESCONFIA");
            }
            Show(new[] { text.suspicious });
        }
        else if (state.HasEvidence && state.FrankRoute == GameState.Route.Undecided
            && state.BlocksRemaining > 0)
        {
            if (Input.GetKeyDown(KeyCode.Alpha4))
                Prepare(GameState.Route.CounterBlackmail, text.confront);
            else if (Input.GetKeyDown(KeyCode.Alpha5))
                Prepare(GameState.Route.Dead, text.follow);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6) && state.FrankRoute != GameState.Route.Undecided)
        {
            showingConsequence = true;
            if (state.FrankRoute == GameState.Route.CounterBlackmail) Show(text.afterBlackmail);
            else Show(text.afterDeath);
        }
    }

    void Prepare(GameState.Route route, string setup)
    {
        pendingRoute = route;
        Show(new[] { setup });
        confirm = "E  Confirm · 1 block       Esc  Back · FREE";
    }

    void CommitRoute()
    {
        Close();
        if (!state.Choose(pendingRoute)) return;
        bool blackmail = pendingRoute == GameState.Route.CounterBlackmail;
        Save(blackmail ? "FRANK_CONTRA_CHANTAGEADO" : "FRANK_MORTO");
        if (blackmail)
            Show(text.blackmail, new[] { "ADAM", "FRANKIE", "ADAM" });
        else Show(text.death);
    }

    void Close()
    {
        lines = null;
        speakers = null;
        confirm = null;
    }

    void Save(string change)
    {
        state.Save();
        Trace(change, state.BlocksRemaining);
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void Trace(string change, int blocks) => Debug.Log($"OGG M1: {change}; remaining={blocks}");

    string BarMenu()
    {
        if (state.FrankRoute != GameState.Route.Undecided)
        {
            string time = state.FrankAbsence == GameState.AbsenceStage.Explainable
                ? "Tonight. Frank's chair is empty."
                : state.FrankRoute == GameState.Route.Dead ? "Morning. Someone is asking after Frank."
                : "Back at the bar. Frank is still here.";
            return time + (state.ConsequenceSeen
                ? "\n6  Revisit consequence · FREE     |     End of slice"
                : "\n6  Take in the room · FREE");
        }

        string listen = state.CanOverhear ? "1  Listen · FREE\n" : "";
        string investigate = state.HasEvidence ? "2  Review evidence · FREE" : state.BlocksRemaining > 0
            ? "2  Investigate back room · 1 block" : "Out of blocks";
        string choice = state.HasEvidence && state.BlocksRemaining > 0
            ? "\n4  Confront Frank · 1 block    5  Follow Frank · 1 block"
            : "\n*I need something I can use.*";
        string suspect = state.BarSuspects ? "\nThe room has gone quiet." : "\n" + text.warning;
        return listen + investigate + "    3  Press for answers · FREE" + choice + suspect;
    }

    internal void Draw(string hint, string thought)
    {
        if (!IsOpen && !HasBarMenu && hint == null && thought == null && Thought == null) return;
        float scale = Mathf.Clamp(Screen.width / 960f, .5f, 1.5f);
        Matrix4x4 matrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;
        float panelWidth = Mathf.Min(width - 28, 760);
        float x = (width - panelWidth) / 2;
        const float y = 15;

        if (IsOpen)
        {
            string speech = lines[line];
            string speaker = speakers != null ? speakers[line] : speech.StartsWith("*")
                ? "ADAM" : "PLACEHOLDER";
            bool frank = speaker == "MAN" || speaker == "FRANKIE";
            bool face = frank || speaker == "ADAM";
            Box(new Rect(x, y, panelWidth, 126));
            if (face)
            {
                Rect uv = frank ? new Rect(.72f, .515f, .24f, .445f)
                    : new Rect(.25f, .515f, .25f, .445f);
                GUI.DrawTextureWithTexCoords(new Rect(x+12,y+11,85,101), portraits, uv);
            }
            float inset = face ? 112 : 14;
            float body = panelWidth - inset - 16;
            Label(new Rect(x+inset,y+6,body,22), speaker + "  ·  PLACEHOLDER", 13);
            Label(new Rect(x+inset,y+32,body,55), speech, 17);
            Label(new Rect(x+inset,y+94,body,25), confirm ?? "E  Continue · FREE", 15);
        }
        else
        {
            string display = HasBarMenu ? BarMenu() + (hint == null ? "" : "\n" + hint) : thought ?? Thought ?? hint;
            if (!HasBarMenu && hint != null && display != hint) display += "\n" + hint;
            float height = HasBarMenu ? 134 : display.Contains("\n") ? 63 : 42;
            Box(new Rect(x,y,panelWidth,height));
            Label(new Rect(x+14,y+8,panelWidth-28,height-12),display,16);
        }
        GUI.matrix = matrix;
    }

    static void Box(Rect rect)
    {
        Color color = GUI.color;
        GUI.color = new Color(.06f,.10f,.13f,.96f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = color;
    }

    static void Label(Rect rect, string value, int size)
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = size, wordWrap = true };
        GUI.Label(rect, value, style);
    }
}
