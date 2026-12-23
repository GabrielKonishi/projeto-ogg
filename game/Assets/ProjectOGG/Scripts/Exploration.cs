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
    bool outdoors;
    float distance;
    float Door => outdoors ? StreetDoor : ChurchDoor;

    void Start()
    {
        backdrop.sprite = church;
        UpdateView();
    }

    void Update()
    {
        int axis = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                 - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float x = player.transform.position.x;
        float limit = backdrop.sprite.bounds.extents.x - 0.75f;
        float next = Mathf.Clamp(x + axis * Speed * Time.deltaTime, -limit, limit);
        if (Input.GetKeyDown(KeyCode.E) && Mathf.Abs(x - Door) <= Reach)
        {
            outdoors = !outdoors;
            backdrop.sprite = outdoors ? street : church;
            next = Door;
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
        hint.enabled = near || (!outdoors && Mathf.Abs(x + 2) < 0.4f);
        hint.sprite = near ? (outdoors ? enter : exit) : walk;
        hint.transform.position = new Vector3(near ? Door : -2, 1.1f, 0);
    }
}
