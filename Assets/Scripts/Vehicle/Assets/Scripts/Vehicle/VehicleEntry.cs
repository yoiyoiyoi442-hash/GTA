// Unity 2022+, C#, Vehicle entry/exit
// Attach ke kendaraan

using UnityEngine;

public class VehicleEntry : MonoBehaviour
{
    public Transform driverSeat;
    public VehicleController vehicle;
    public float enterRadius = 2.5f;

    private GameObject player;
    private PlayerController playerCtrl;
    private bool playerInside = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerCtrl = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        float dist = Vector3.Distance(player.transform.position, transform.position);
        if (dist < enterRadius && !playerInside)
            UIManager.Instance?.ShowEnterPrompt(true);
        else
            UIManager.Instance?.ShowEnterPrompt(false);
    }

    public void EnterExit()
    {
        if (!playerInside)
        {
            playerInside = true;
            playerCtrl.enabled = false;
            player.transform.SetParent(driverSeat);
            player.transform.localPosition = Vector3.zero;
            player.transform.localRotation = Quaternion.identity;
            vehicle.SetOccupied(true);
        }
        else
        {
            playerInside = false;
            playerCtrl.enabled = true;
            player.transform.SetParent(null);
            player.transform.position = transform.position + transform.right * 2f;
            vehicle.SetOccupied(false);
        }
    }
}
