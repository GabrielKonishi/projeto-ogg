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
    const float BarStreetDoor = 0f;
    static readonly float[] OtherDoors = { -16f, -8f, 8f };

    enum Interaction { None, Door, BarDoor, Wait }
    SliceDialogue dialogue;
    Sprite bar, seatedAdam;
    SpriteRenderer[] churchLayers;
    SpriteRenderer bettor;
    GameState state;
    bool inBar => state.Location == GameState.Place.Bar;
    bool outdoors => state.Outdoors;
    float distance, thoughtUntil;
    string thought;
    float Door => outdoors ? StreetDoor : ChurchDoor;

    void Start()
    {
        state = GameState.Load();
        dialogue = new SliceDialogue(state);
        bar = LoadSprite("M1BarPlaceholder", new Vector2(.5f,.5f));
        bettor = new GameObject("PROVISIONAL Bettor").AddComponent<SpriteRenderer>();
        bettor.sprite = LoadSprite("PROVISIONAL_Bettor", new Vector2(.5f,0));
        bettor.sharedMaterial = player.sharedMaterial;
        backdrop.sortingOrder = player.sortingOrder - 3;
        LoadChurchBlockout();
        ApplyLocation();
        if (dialogue.Opening) player.sprite = seatedAdam;
        float streetEntrance = state.StreetFromBar ? BarStreetDoor : StreetDoor;
        player.transform.position = new Vector3(outdoors ? streetEntrance : inBar ? ChurchDoor : -2.2f, Floor, 0);
        player.transform.localScale = new Vector3(1.12f, 1.12f, 1f);
        player.flipX = true;
        UpdateView();
    }

    static Sprite LoadSprite(string name, Vector2 pivot)
    {
        var texture = Resources.Load<Texture2D>(name);
        return Sprite.Create(texture, new Rect(0,0,texture.width,texture.height), pivot, 60);
    }

    void LoadChurchBlockout()
    {
        const string folder = "MercyChurch/";
        var center = new Vector2(.5f, .5f);
        church = LoadSprite(folder + "Nave", center);
        seatedAdam = LoadSprite(folder + "AdamSeated", new Vector2(.5f, 0));
        churchLayers = new[]
        {
            CreateChurchLayer(folder + "Furnishings", backdrop.sortingOrder + 1),
            CreateChurchLayer(folder + "Light", backdrop.sortingOrder + 2),
            CreateChurchLayer(folder + "Foreground", player.sortingOrder + 2)
        };
        bettor.sortingOrder = player.sortingOrder;
        player.sortingOrder++;
        hint.sortingOrder = player.sortingOrder + 2;
    }

    SpriteRenderer CreateChurchLayer(string resource, int sortingOrder)
    {
        var layer = new GameObject(System.IO.Path.GetFileName(resource)).AddComponent<SpriteRenderer>();
        layer.transform.SetParent(backdrop.transform, false);
        layer.sprite = LoadSprite(resource, new Vector2(.5f, .5f));
        layer.sharedMaterial = backdrop.sharedMaterial;
        layer.sortingOrder = sortingOrder;
        return layer;
    }

    void ApplyLocation()
    {
        backdrop.sprite = outdoors ? street : inBar ? bar : church;
        foreach (var layer in churchLayers)
            layer.enabled = state.Location == GameState.Place.Church;
        ApplyBettor();
    }

    void ApplyBettor()
    {
        bettor.enabled = dialogue.Opening || (inBar && state.FrankRoute != GameState.Route.Dead);
        bettor.transform.position = new Vector3(inBar ? 1.37f : BettorX, Floor, 0);
    }

    Interaction At(float x)
    {
        if (Mathf.Abs(x - Door) <= Reach) return Interaction.Door;
        if (inBar) return Interaction.None;
        if (!outdoors) return Mathf.Abs(x - Altar) <= .55f ? Interaction.Wait : Interaction.None;
        if (Mathf.Abs(x-BarStreetDoor) <= Reach) return Interaction.BarDoor;
        foreach (float door in OtherDoors)
            if (Mathf.Abs(x - door) <= Reach) return Interaction.Wait;
        return Interaction.None;
    }

    void Update()
    {
        bool wasOpen = dialogue.IsOpen;
        dialogue.Update(player.transform.position.x);
        ApplyBettor();
        if (wasOpen || dialogue.IsOpen)
        {
            player.sprite = dialogue.Opening ? seatedAdam : frames[0];
            UpdateView();
            return;
        }

        int axis = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                 - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float x = player.transform.position.x;
        float next = Mathf.Clamp(x + axis * Speed * Time.deltaTime,
            outdoors ? -StreetLimit : ChurchLeft, outdoors ? StreetLimit : ChurchDoor);
        var action = Input.GetKeyDown(KeyCode.E) ? At(x) : Interaction.None;
        switch (action)
        {
            case Interaction.Wait:
                Think("Not now.");
                break;
            case Interaction.Door:
            case Interaction.BarDoor:
                bool leavingBar = inBar;
                bool leavingChurch = !outdoors && !inBar;
                var destination = action == Interaction.BarDoor ? GameState.Place.Bar
                    : outdoors ? GameState.Place.Church : GameState.Place.Street;
                state.GoTo(destination);
                bool playStreetThought = leavingChurch && state.MarkChurchExit();
                state.Save();
                ApplyLocation();
                next = leavingBar ? BarStreetDoor : Door;
                thoughtUntil = 0;
                TraceLocation(destination.ToString());
                if (playStreetThought) Think(dialogue.StreetThought);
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

        player.transform.position = new Vector3(next, Floor, 0);
        UpdateView();
    }

    void Think(string text)
    {
        thought = text;
        thoughtUntil = Time.unscaledTime + 6f;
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
        hint.enabled = near && !dialogue.IsOpen && !inBar;
        hint.sprite = outdoors ? enter : exit;
        float room = Mathf.Max(0, view.orthographicSize * view.aspect - hint.bounds.extents.x - 0.3f);
        hint.transform.position = new Vector3(Mathf.Clamp(Door, centre - room, centre + room), 1.1f, 0);
    }

    void OnGUI()
    {
        if (dialogue == null) return;
        Interaction action = At(player.transform.position.x);
        string prompt = action == Interaction.BarDoor ? "E  ENTER BAR · FREE"
            : action == Interaction.Door && inBar ? "E  EXIT · FREE"
            : action == Interaction.Wait ? "E  LOOK · FREE" : dialogue.NearbyPrompt(player.transform.position.x);
        dialogue.Draw(prompt, Time.unscaledTime < thoughtUntil ? thought : null);
    }

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void TraceLocation(string name) => Debug.Log($"OGG location: {name}");

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void TraceThought(string text) => Debug.Log($"OGG thought: {text}");
}
