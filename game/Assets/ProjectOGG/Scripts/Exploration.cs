using UnityEngine;

public sealed class Exploration : MonoBehaviour
{
    public Camera view;
    public SpriteRenderer backdrop, player, hint;
    public Sprite church, street, enter, exit, walk;
    public Sprite[] frames;

    // World origin is the centre of each backdrop. Art uses 60 pixels per unit.
    const float ChurchDoor = 5.5f, StreetDoor = 16f;
    const float Reach = 1.35f, Speed = 3.5f, Stride = 1.8f;
    // The walkable floor ends before the altar and the right-hand wall.
    const float ChurchLeft = -5.3f, ChurchRight = ChurchDoor;
    const float BettorX = 1.2f;
    ChurchDialogue dialogue;
    bool outdoors;
    float distance;
    float Door => outdoors ? StreetDoor : ChurchDoor;

    bool CanTalk => !outdoors && Mathf.Abs(player.transform.position.x - BettorX) <= Reach;

    void Start()
    {
        dialogue = new ChurchDialogue();
        backdrop.sprite = church;
        UpdateView();
    }

    void Update()
    {
        if (dialogue.IsOpen)
        {
            dialogue.Update();
            return;
        }

        if (CanTalk && Input.GetKeyDown(KeyCode.E))
        {
            player.sprite = frames[0];
            hint.enabled = false;
            dialogue.Open();
            return;
        }

        int axis = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                 - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float x = player.transform.position.x;
        float limit = backdrop.sprite.bounds.extents.x - 0.75f;
        float next = Mathf.Clamp(x + axis * Speed * Time.deltaTime,
            outdoors ? -limit : ChurchLeft, outdoors ? limit : ChurchRight);
        if (Input.GetKeyDown(KeyCode.E) && Mathf.Abs(x - Door) <= Reach)
        {
            outdoors = !outdoors;
            backdrop.sprite = outdoors ? street : church;
            next = Door;
            TraceLocation(outdoors ? "Street" : "Church");
            player.flipX = true;
            player.sprite = frames[0];
        }
        else if (next != x)
        {
            player.flipX = next < x;
            distance = Mathf.Repeat(distance + Mathf.Abs(next - x), Stride);
            int step = (int)(distance / Stride * (frames.Length - 1));
            player.sprite = frames[1 + step];
        }
        else
        {
            player.sprite = frames[0];
        }

        player.transform.position = new Vector3(next, -170f / 60f, 0);
        UpdateView();
    }

    void UpdateView()
    {
        float x = player.transform.position.x;
        float halfWidth = backdrop.sprite.bounds.extents.x;
        view.orthographicSize = Mathf.Max(5f, 8f / view.aspect);
        float travel = Mathf.Max(0, halfWidth - view.orthographicSize * view.aspect);
        float centre = outdoors ? Mathf.Clamp(x, -travel, travel) : 0;
        view.transform.position = new Vector3(centre, 0, -10);

        bool near = Mathf.Abs(x - Door) <= Reach;
        hint.enabled = near || (!CanTalk && !outdoors && Mathf.Abs(x + 2) < 0.4f);
        hint.sprite = near ? (outdoors ? enter : exit) : walk;
        float room = Mathf.Max(0, view.orthographicSize * view.aspect - hint.bounds.extents.x - 0.3f);
        float anchor = Mathf.Clamp(near ? Door : -2, centre - room, centre + room);
        hint.transform.position = new Vector3(anchor, 1.1f, 0);
    }
    void OnGUI() => dialogue?.Draw(CanTalk);

    [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
    static void TraceLocation(string name) => Debug.Log($"OGG location: {name}");
}
