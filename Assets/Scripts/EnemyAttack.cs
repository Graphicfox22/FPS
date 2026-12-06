using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    PlayerHealth target;

    [SerializeField] float damage = 40f;

    [SerializeField] private AudioClip[] attackSoundClips;

    void Start()
    {
        target = FindAnyObjectByType<PlayerHealth>();
    }

    public void AttackHitEvent()
    {
        if(target == null)
        {
            return;
        }

        //print("Ouch.");
        target.TakeDamage(damage);

        SoundFXManager.instance.PlayRandomSoundFXCLip(attackSoundClips, transform, 1f);

        target.GetComponent<DisplayDamage>().ShowDamageImpact();
    }
}
