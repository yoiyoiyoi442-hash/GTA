// Unity 2022+, C#, Combat controller
// Attach ke GameObject "Player"

using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public WeaponSystem weaponSystem;
    public bool isInVehicle = false;

    public void OnShootButton()
    {
        if (!isInVehicle)
            weaponSystem.Shoot();
    }

    public void SwitchWeapon(int index)
    {
        weaponSystem.SwitchWeapon(index);
    }
}
