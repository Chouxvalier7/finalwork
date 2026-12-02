using SurvivalGame.UI;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace SurvivalGame
{
public class Player : MonoBehaviour
{
    public CharacterController m_PlayerController;

    public Camera m_MainCamera;

    public float m_MovementSpeed;

    [HideInInspector]
    public float m_Health;

    [HideInInspector]
    public int m_WeaponInHand;

    [HideInInspector]
    public int m_SwordHits = 0;
    [HideInInspector]
    public int m_HammerHits = 0;

    public GameObject[] m_WeaponModels;

    [HideInInspector]
    public bool m_CanHit;
    [HideInInspector]
    public bool isNearWorkbench;
    [HideInInspector]
    public bool m_CanMove;

    public Transform m_HitPoint;

    public static Player m_Current;

    public Animator m_Animator;
    [HideInInspector]
    public float m_AnimatorMoveSpeed = 0;

    public GameObject m_HitParticlePrefab;

    private void Awake()
    {
        m_Current = this; 
    }

    // Start is called before the first frame update
    void Start()
    {
        isNearWorkbench = false;
        m_CanMove = true;
        m_CanHit = true;
        m_WeaponInHand = 0;
        m_Health = 100;
        GameControl.m_Current.m_Data.m_Weapons[0] = 1;
        SelectWeapon(0);
    }

    // Update is called once per frame
    void Update()
    {

        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");
 
 // Use InputControl for movement if joystick is active
    if (InputControl.m_Main != null && Joystick.m_Main != null)
    {
        horizontal = InputControl.m_Main.m_Movement.x;
        vertical = InputControl.m_Main.m_Movement.z;
    }
      

        Vector3 movementDirection = horizontal * m_MainCamera.transform.right + vertical * m_MainCamera.transform.forward;
        Vector3 rotation = horizontal * m_MainCamera.transform.right + vertical * m_MainCamera.transform.forward;

        movementDirection.y = 0;
        movementDirection.Normalize();
        rotation.y = 0;
        rotation.Normalize();

        m_AnimatorMoveSpeed = Mathf.Lerp(m_AnimatorMoveSpeed, movementDirection.magnitude, 10 * Time.deltaTime);
        m_Animator.SetFloat("move-blend", m_AnimatorMoveSpeed);


        Vector3 TotalMovement = new Vector3(0, -10, 0);
        if (movementDirection.magnitude > .1f)
        {
            if(m_CanMove)
            {
                TotalMovement += movementDirection * m_MovementSpeed;
            }
            
        }
        m_PlayerController.Move(TotalMovement * Time.deltaTime);

        if (movementDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(rotation, Vector3.up), 10 * Time.deltaTime);
        }
        
        if(Input.GetKeyDown("e"))
        {
            if(isNearWorkbench)
            {
                if (InGameUI.Current.Panel_Crafting.activeSelf)
                {
                    InGameUI.Current.Panel_Crafting.SetActive(false);
                    m_CanMove = true;
                }
                else
                {
                    InGameUI.Current.Panel_Crafting.SetActive(true);
                    m_CanMove = false;
                }
            } 
        }

        if(Input.GetKeyDown("space")|| (InputControl.m_Main != null && InputControl.m_Main.m_Fire))
        {
            StartCoroutine(Co_Attack());

        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchToDeafultWeapon();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (GameControl.m_Current.m_Data.m_Weapons[1] > 0)
            {
                SelectWeapon(1);
                m_WeaponInHand = 1;
                InGameUI.Current.Btn_SelectItem(1);
            }  
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (GameControl.m_Current.m_Data.m_Weapons[2] > 0)
            {
                SelectWeapon(2);
                m_WeaponInHand = 2;
                InGameUI.Current.Btn_SelectItem(2);
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (GameControl.m_Current.m_Data.m_Weapons[3] > 0)
            {
                SelectWeapon(3);
                m_WeaponInHand = 3;
                InGameUI.Current.Btn_SelectItem(3);
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            if (GameControl.m_Current.m_Data.m_Weapons[4] > 0)
            {
                SelectWeapon(4);
                m_WeaponInHand = 4;
                InGameUI.Current.Btn_SelectItem(4);
            }
        }

        if(m_WeaponInHand > 0)
        {
            if (GameControl.m_Current.m_Data.m_Weapons[m_WeaponInHand] <= 0)
            {
                SwitchToDeafultWeapon();
            }
        }

        //-------------use health items
        if (Input.GetKeyDown (KeyCode.R))
        {
            if (GameControl.m_Current.m_Data.m_Resources[2]>0)
            {
                GameControl.m_Current.m_Data.m_Resources[2] -= 1;
                m_Health += 40;
            }
        }
        else if (Input.GetKeyDown(KeyCode.T))
        {
            if (GameControl.m_Current.m_Data.m_Resources[3] > 0)
            {
                GameControl.m_Current.m_Data.m_Resources[3] -= 1;
                m_Health += 10;
            }
        }
        //-------------------

        HandleHealth();
    }

    IEnumerator Co_Attack()
    {
        if (m_CanHit)
        {
            
            m_CanHit = false;
            
            switch (m_WeaponInHand)
            {
                case 0:
                    m_Animator.Play("hit-1");
                    yield return new WaitForSeconds(.3f);
                    CheckHit(GameControl.m_Current.m_Contents.m_Equipment[0].m_Damage);
                    break;
                case 1:
                    m_Animator.Play("hit-1");
                    yield return new WaitForSeconds(.3f);
                    CheckHit(GameControl.m_Current.m_Contents.m_Equipment[1].m_Damage);
                    m_SwordHits++;
                    if(m_SwordHits >= GameControl.m_Current.m_Contents.m_Equipment[1].m_Durability)
                    {
                        Invoke("SwitchToDeafultWeapon", .5f);
                        GameControl.m_Current.m_Data.m_Weapons[1]--;
                        m_SwordHits = 0;
                    }
                    break;
                case 2:
                    m_Animator.Play("hit-1");
                    yield return new WaitForSeconds(.3f);
                    CheckHit(GameControl.m_Current.m_Contents.m_Equipment[2].m_Damage);
                    m_HammerHits++;
                    if (m_HammerHits >= GameControl.m_Current.m_Contents.m_Equipment[2].m_Durability)
                    {
                        Invoke("SwitchToDeafultWeapon", .5f);
                        GameControl.m_Current.m_Data.m_Weapons[2]--;
                        m_HammerHits = 0;
                    }
                    break;
                case 3:
                    GameObject obj = Instantiate(GameControl.m_Current.m_Contents.m_Equipment[3].m_Prefab);
                    obj.transform.position = transform.position;
                    GameControl.m_Current.m_Data.m_Weapons[3]--;
                    break;

                case 4:
                    m_Animator.Play("hit-1");
                    yield return new WaitForSeconds(.2f);
                    GameObject obj1 = Instantiate(GameControl.m_Current.m_Contents.m_Equipment[4].m_Prefab);
                    obj1.transform.position = m_HitPoint.position;
                    Rigidbody body = obj1.GetComponent<Rigidbody>();
                    body.AddForce(4 * transform.forward + new Vector3(0, 6, 0), ForceMode.VelocityChange);
                    body.angularVelocity = obj1.transform.rotation * new Vector3(20, 0, 0);
                    GameControl.m_Current.m_Data.m_Weapons[4]--;
                    break;

            }

            yield return new WaitForSeconds(.2f);
            m_CanHit = true;
        }

        
        //Invoke("EnableCanHit", 1.5f);

    }

    public void SelectWeapon(int num)
    {
        foreach (GameObject obj in m_WeaponModels)
        {
            obj.SetActive(false);
        }

        m_WeaponModels[num].SetActive(true);
    }
    public void CheckHit(float damage)
    {
        Collider[] hammerHit = Physics.OverlapSphere(m_HitPoint.position, 1);
        foreach (Collider c in hammerHit)
        {
            switch (c.gameObject.tag)
            {
                case "Resource":
                    c.gameObject.GetComponent<Resource>().m_Health -= damage;
                    c.gameObject.GetComponent<Resource>().HandleHit();
                    CreateHitParticle();
                    break;
                case "NormalEnemy":
                    c.gameObject.GetComponent<NormalEnemy>().m_Health -= damage;
                    CreateHitParticle();
                    break;
            }
        }
    }

    public void HandleHealth()
    {
        if(m_Health <= 0)
        {
            UISystem.ShowUI("lose-ui");
            gameObject.SetActive(false);
            //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void CreateHitParticle()
    {
        GameObject obj = Instantiate(m_HitParticlePrefab);
        obj.transform.position = m_HitPoint.position;
        Destroy(obj,3);
    }

    public void EnableCanHit()
    {
        m_CanHit = true;
    }

    public void SwitchToDeafultWeapon()
    {
        SelectWeapon(0);
        m_WeaponInHand = 0;
        InGameUI.Current.Btn_SelectItem(0);
    }

    public void HitImpulse(Vector3 dir)
    {
        m_PlayerController.Move(dir);
    }

}
}