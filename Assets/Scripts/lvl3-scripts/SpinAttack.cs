using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpinAttack : MonoBehaviour
{
    public float duration = 3f;
    public float cooldown = 10f;
    public float damageInterval = 0.5f;
    public float damageAmount = 25f;
    public float radius = 1.5f;
    public LayerMask enemyLayer;

    public GameObject spinEffectObject;
    
    [SerializeField] private Image manaBar;
    [SerializeField] private string manaBarName = "SpinAttackManaBar";

    private bool isAttacking = false;
    private bool isOnCooldown = false;
    private float cooldownTimer = 0f;

    void Start()
    {
        if (spinEffectObject != null)
            spinEffectObject.SetActive(false);
            
        FindManaBar();
    }

    void Update()
    {
        if (manaBar == null)
            FindManaBar();
            
        if (Input.GetKeyDown(KeyCode.Q) && !isAttacking && !isOnCooldown)
        {
            StartCoroutine(PerformSpinAttack());
        }
        
        if (isOnCooldown && !isAttacking && manaBar != null)
        {
            cooldownTimer += Time.deltaTime;
            manaBar.fillAmount = cooldownTimer / cooldown;
        }
    }
    
    private void FindManaBar()
    {
        if (manaBar != null)
            return;
            
        GameObject manaBarObject = GameObject.Find(manaBarName);
        if (manaBarObject != null)
        {
            manaBar = manaBarObject.GetComponent<Image>();
            if (manaBar != null)
                manaBar.fillAmount = 1f;
        }
    }

    IEnumerator PerformSpinAttack()
    {
        isAttacking = true;
        isOnCooldown = true;
        
        if (manaBar != null)
            manaBar.fillAmount = 0f;

        if (spinEffectObject != null)
        {
            Debug.Log("Spin effect ON");
            spinEffectObject.SetActive(true);
        }

        float timer = 0f;

        while (timer < duration)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);

            foreach (Collider2D enemy in enemies)
            {
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.TakeDamage(damageAmount);
                }
            }

            yield return new WaitForSeconds(damageInterval);
            timer += damageInterval;
        }

        if (spinEffectObject != null)
        {
            Debug.Log("Spin effect OFF");
            spinEffectObject.SetActive(false);
        }

        isAttacking = false;
        cooldownTimer = 0f;

        yield return new WaitForSeconds(cooldown);
        isOnCooldown = false;
        
        if (manaBar != null)
            manaBar.fillAmount = 1f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}