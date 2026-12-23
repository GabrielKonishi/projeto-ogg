using System;
using UnityEngine;

internal sealed class SliceDialogue
{
    [Serializable]
    sealed class Text
    {
        public string[] opening, overheard, investigation, blackmail, death, afterBlackmail, afterDeath;
        public string[] watchLead, loanLead, process;
        public string warning, suspicious, confront, streetThought, investigationPrompt;
    }

    readonly Text text = JsonUtility.FromJson<Text>(Resources.Load<TextAsset>("M1Placeholder").text);
    readonly Texture2D portraits = Resources.Load<Texture2D>("M1PortraitReference");
    readonly GameState state;
    string[] lines;
    string[] speakers;
    string confirm;
    bool confirmingInvestigation;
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
    internal string StreetThought => text.streetThought;
    internal bool HasBarMenu => state.Location == GameState.Place.Bar;

    void Show(string[] content, string[] roles = null)
    {
        lines = content;
        speakers = roles;
        line = 0;
    }

    internal string NearbyPrompt(float x)
    {
        if (!HasBarMenu || state.FrankRoute != GameState.Route.Undecided) return null;
        if (!state.HasEvidence)
        {
            if (!state.WatchLead && Near(x,-3f)) return "E  Listen at the counter · FREE";
            if (!state.LoanLead && Near(x,3.1f)) return "E  Read the collection slip · FREE";
            return null;
        }
        if (state.BlocksRemaining == 0) return null;
        if (state.FrankApproach == GameState.Approach.None && Near(x,-3f))
            return "E  Look where the counter ends · FREE";
        if (state.FrankApproach == GameState.Approach.Means && Near(x,0f))
            return "E  Watch Frank rise · FREE";
        if (state.FrankApproach == GameState.Approach.Opportunity && Near(x,3.1f))
            return "E  Go through with it · 1 block";
        return null;
    }

    static bool Near(float x, float target) => Mathf.Abs(x - target) < .7f;

    internal void Update(float x)
    {
        if (IsOpen)
        {
            if (confirm != null)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) Close();
                else if (Input.GetKeyDown(KeyCode.E)) CommitAction();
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
                }
            }
            return;
        }
        if (!HasBarMenu) return;
        if (state.FrankApproach != GameState.Approach.None && Input.GetKeyDown(KeyCode.Escape))
        {
            state.CancelApproach();
            Save("approach abandoned FREE");
            return;
        }
        if (Input.GetKeyDown(KeyCode.E) && NearbyPrompt(x) != null)
        {
            InteractNearby(x);
            return;
        }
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
            if (state.HasEvidence) Show(text.investigation);
            else if (state.CanInvestigate)
            {
                Show(new[] { text.investigationPrompt });
                confirmingInvestigation = true;
                confirm = "E  Confirm · 1 block       Esc  Back · FREE";
            }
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
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6) && state.FrankRoute != GameState.Route.Undecided)
        {
            showingConsequence = true;
            if (state.FrankRoute == GameState.Route.CounterBlackmail)
                Show(text.afterBlackmail, new[] { "MAN AT THE COUNTER", "ADAM" });
            else Show(text.afterDeath, new[] { "MAN AT THE COUNTER", "NEXT MORNING", "ADAM" });
        }
    }

    void InteractNearby(float x)
    {
        if (!state.HasEvidence)
        {
            if (Near(x,-3f) && state.FindWatchLead())
            {
                Save("watch lead FREE");
                Show(text.watchLead, new[] { "BARTENDER", "ADAM" });
            }
            if (Near(x,3.1f) && state.FindLoanLead())
            {
                Save("loan lead FREE");
                Show(text.loanLead, new[] { "COLLECTION SLIP", "ADAM" });
            }
            return;
        }
        if (state.FrankApproach == GameState.Approach.Opportunity)
        {
            Prepare(GameState.Route.Dead, text.process[2]);
            return;
        }
        if (state.AdvanceApproach())
        {
            int step = (int)state.FrankApproach;
            Save(step == 1 ? "means FREE" : "opportunity FREE");
            Show(new[] { text.process[step-1] });
        }
    }

    void Prepare(GameState.Route route, string setup)
    {
        pendingRoute = route;
        Show(new[] { setup });
        confirm = "E  Confirm · 1 block       Esc  Back · FREE";
    }

    void CommitAction()
    {
        bool investigate = confirmingInvestigation;
        Close();
        if (investigate)
        {
            if (state.Investigate())
            {
                Save("investigated 1 block");
                Show(text.investigation, new[] { "LEDGER", "BARTENDER", "ADAM", "LOAN PAPERS", "ADAM" });
            }
            return;
        }
        if (!state.Choose(pendingRoute)) return;
        bool blackmail = pendingRoute == GameState.Route.CounterBlackmail;
        Save(blackmail ? "FRANK_CONTRA_CHANTAGEADO" : "FRANK_MORTO");
        if (blackmail)
            Show(text.blackmail, new[] { "ADAM", "FRANKIE", "ADAM" });
        else Show(text.death, new[] { "LATER", "ADAM", "ADAM" });
    }

    void Close()
    {
        lines = null;
        speakers = null;
        confirm = null;
        confirmingInvestigation = false;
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
        string investigate = state.HasEvidence ? "2  Review evidence · FREE" : state.CanInvestigate
            ? "2  Confirm both leads · 1 block" : state.BlocksRemaining == 0
            ? "Out of blocks" : "*The counter and the betting room. I should look at both.*";
        string choice = state.HasEvidence && state.BlocksRemaining > 0
            ? "\n4  Confront Frank · 1 block" : "";
        if (state.FrankApproach != GameState.Approach.None)
            choice += "\nEsc  Walk away · FREE";
        string suspect = state.BarSuspects ? "\nThe room has gone quiet."
            : state.BarAttention ? "\nSomeone at the counter keeps looking over." : "\n" + text.warning;
        return listen + investigate + "\n3  Press for answers · FREE" + choice + suspect;
    }

    internal void Draw(string hint, string thought)
    {
        if (!IsOpen && !HasBarMenu && hint == null && thought == null) return;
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
                ? "ADAM" : "ROOM";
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
            Label(new Rect(x+inset,y+30,body,61), speech, 18);
            Label(new Rect(x+inset,y+94,body,25), confirm ?? "E  Continue · FREE", 15);
        }
        else
        {
            string display = HasBarMenu ? BarMenu() + (hint == null ? "" : "\n" + hint) : thought ?? hint;
            if (!HasBarMenu && hint != null && display != hint) display += "\n" + hint;
            float height = HasBarMenu ? 163 : display.Contains("\n") ? 63 : 42;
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
