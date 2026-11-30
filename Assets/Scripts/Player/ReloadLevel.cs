using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ReloadLevel : MonoBehaviour
{
    [Header("Input")]
    private PlayerInputA _playerInput;
    private PlayerInputA.PlayerDefaultActions _playerDefaultActions;

    private Transform playerStartPos;



    public void Awake()
    {
        _playerInput = new PlayerInputA();
        _playerDefaultActions = _playerInput.PlayerDefault;
        
        
    }

    private void OnEnable()
    {
        _playerDefaultActions.Enable();

        _playerDefaultActions.Reset.started += ReloadScene;

    }



    private void OnDisable()
    {
        _playerDefaultActions.Disable();
        _playerDefaultActions.Reset.started -= ReloadScene;
    }


    private void Start()
    {
        playerStartPos = PlayerMovement.Instance.transform;
    }

    private void ReloadScene(InputAction.CallbackContext obj)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        PlayerMovement.Instance.GetPlayerRigidBody().linearVelocity = Vector3.zero;
        PlayerMovement.Instance.transform.position = new Vector3(-8, -5, 50);
        Destroy(PlayerWeaponSystem.Instance.GetEquippedWeapon().gameObject);
        PlayerWeaponSystem.Instance.EquipUnarmedWeapon();
        StartCoroutine(wewomp());
    
      
        
        PlayerHealthSystem.Instance.SetCurrentHealth(PlayerHealthSystem.Instance.GetMaxHealth());
      
    }
    
    private IEnumerator wewomp()
    {
        yield return new WaitForSeconds(0.2f);
    PlayerWeaponSystem.Instance.CreateWeaponCreatorUI();
    
    }
}
