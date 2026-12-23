using UnityEngine;

public sealed class Exploration : MonoBehaviour
{
    public Camera view;
    public SpriteRenderer backdrop, player, hint;
    public Sprite church, street, enter, exit, walk;
    public Sprite[] frames;

    // Origin at the backdrop centre, with 60 art pixels per world unit.
    const float ChurchDoor = 5.5f, StreetDoor = 16f;
    const float Altar = -2.65f, BettorX = -1f, Floor = -170f / 60f;
    const float ChurchLeft = -2.6f, StreetLimit = 19.6f;
    const float Reach = 1.35f, Speed = 3.5f, Stride = 1.8f;
    static readonly float[] OtherDoors = { -16f, -8f, 0f, 8f };

    enum Interaction { None, Talk, Door, Wait }
    ChurchDialogue dialogue;
    SpriteRenderer bettor;
    readonly GameState state = new GameState();
    bool outdoors => state.Outdoors;
    float distance, thoughtUntil;
    string thought;
    float Door => outdoors ? StreetDoor : ChurchDoor;

    void Start()
    {
        dialogue = new ChurchDialogue(state);
        backdrop.sprite = church;
        bettor = new GameObject("PROVISIONAL Bettor").AddComponent<SpriteRenderer>();
        var texture = Resources.Load<Texture2D>("PROVISIONAL_Bettor");
        bettor.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0), 60);
        bettor.sharedMaterial = player.sharedMaterial;
        backdrop.sortingOrder = player.sortingOrder - 2;
        bettor.sortingOrder = player.sortingOrder - 1;
        bettor.transform.position = new Vector3(BettorX, Floor, 0);
        player.transform.position = new Vector3(-2.2f, Floor, 0);
        player.transform.localScale = new Vector3(1.12f, 1.12f, 1f);
        player.flipX = true;
        UpdateView();
    }

    Interaction At(float x)
    {
        if (Mathf.Abs(x - Door) <= Reach) return Interaction.Door;
        if (!outdoors)
        {
            if (Mathf.Abs(x - BettorX) <= Reach) return Interaction.Talk;
            return Mathf.Abs(x - Altar) <= Reach ? Interaction.Wait : Interaction.None;
        }
        foreach (float door in OtherDoors)
            if (Mathf.Abs(x - door) <= Reach) return Interaction.Wait;
        return Interaction.None;
    }

    void Update()
    {
        if (dialogue.IsOpen)
        {
            if (dialogue.Update()) Think("Money. From where? The jeweller, maybe.");
            UpdateView();
            return;
        }

        int axis = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                 - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float x = player.transform.position.x;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        if (!outdoors && At(x) == Interaction.Wait && Input.GetKeyDown(KeyCode.R))
        {
            WaitOneBlock();
            return;
        }
#endif
        float next = Mathf.Clamp(x + axis * Speed * Time.deltaTime,
            outdoors ? -StreetLimit : ChurchLeft, outdoors ? StreetLimit : ChurchDoor);
        var action = Input.GetKeyDown(KeyCode.E) ? At(x) : Interaction.None;
        switch (action)
        {
            case Interaction.Talk:
                thoughtUntil = 0;
                player.sprite = frames[0];
                dialogue.Open();
                break;
            case Interaction.Wait:
                Think("Not now.");
                break;
            case Interaction.Door:
                state.ChangeLocation();
                backdrop.sprite = outdoors ? street : church;
                next = Door;
                bettor.enabled = !outdoors;
                TraceLocation(outdoors ? "Street" : "Church");
                player.flipX = true;
                player.sprite = frames[0];
                break;
            default:
                if (next != x)
                {
                    player.flipX = next < x;
                    distance = Mathf.Repeat(distance + Mathf.Abs(next - x), Stride);
                    int step = (int)(distance / Stride * (frames.Length - 1));
                    player.sprite = frames[1 + step];
                }
                else player.sprite = frames[0];
                break;
        }

        if (action != Interaction.Talk) player.transform.position = new Vector3(next, Floor, 0);
        UpdateView();
    }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
    void WaitOneBlock()
    {
        bool spent = state.TrySpendBlock();
        int left = state.BlocksRemaining;
        if (spent) Debug.Log($"OGG clock: {left}/{GameState.AvailableBlocks}");
        else Debug.Log("OGG clock: blocked");
        string remaining = left == 1 ? "One block left." : $"{left} blocks left.";
        Think(left == 0 ? "July 2, 8 PM. I'm out of time."
            : $"{remaining} July 2, 8 PM. That's the deadline.");
    }
#endif

    void Think(string text)
    {
        thought = text;
        thoughtUntil = Time.unscaledTime + 4f;
        TraceThought(text);
    }

    void UpdateView()
    {
        float x = player.transform.position.x;
        float halfWidth = backdrop.sprite.bounds.extents.x;
        view.orthographicSize = Mathf.Max(5f, 8f / view.aspect);
        float travel = Mathf.Max(0, halfWidth - view.orthographicSize * view.aspect);
        float centre = outdoors ? Mathf.Clamp(x, -travel, travel) : 0;
        view.transform.position = new Vector3(centre, 0, -10);

        bool near = At(x) == Interaction.Door;
        hint.enabled = near && !dialogue.IsOpen;
        hint.sprite = outdoors ? enter : exit;
        float room = Mathf.Max(0, view.orthographicSize * view.aspect - hint.bounds.extents.x - 0.3f);
        hint.transform.position = new Vector3(Mathf.Clamp(Door, centre - room, centre + room), 1.1f, 0);
    }

    void OnGUI()
    {
        if (dialogue == null) return;
        Interaction action = At(player.transform.position.x);
        string prompt = action == Interaction.Talk ? "E  TALK · FREE"
            : action == Interaction.Wait ? "E  LOOK · FREE" : null;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        if (!outdoors && action == Interaction.Wait)
            prompt += state.BlocksRemaining > 0 ? "     R  WAIT · 1 block" : "     No blocks left";
#endif
        dialogue.Draw(prompt, Time.unscaledTime < thoughtUntil ? thought : null);
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void TraceLocation(string name) => Debug.Log($"OGG location: {name}");

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void TraceThought(string text) => Debug.Log($"OGG thought: {text}");
}
