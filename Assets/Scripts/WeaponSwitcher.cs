using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] Weapons;
    private int CurrentIndex;
    private void Start()
    {
        SelectWeapon(0);
    }
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectWeapon(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectWeapon(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectWeapon(2);
    }
    private void SelectWeapon(int index)
    {
        if (Weapons == null || Weapons.Length == 0)
        {
            return;
        }
        CurrentIndex = Mathf.Clamp(index, 0, Weapons.Length - 1);
        for (int i = 0; i < Weapons.Length; i++)
        {
            if (Weapons[i] != null)
            {
                Weapons[i].SetActive(i == CurrentIndex);
            }
        }
    }
}