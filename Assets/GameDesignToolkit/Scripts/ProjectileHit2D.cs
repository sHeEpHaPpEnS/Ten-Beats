using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class ProjectileHit2D : MonoBehaviour
{
    [Tooltip("Tag on the enemy GameObject. Put it on the root that should be deactivated.")]
    [SerializeField] private string enemyTag = "Enemy";

    [Tooltip("Solid colliders on these layers absorb the projectile.")]
    [SerializeField] private LayerMask blockingLayers = ~0;

    private bool spent;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || !isActiveAndEnabled)
            return;

        GameObject target = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        // A bullet can overlap the player at the spawn point.
        if (target.CompareTag("Player"))
            return;

        bool hitEnemy = target.tag == enemyTag;
        bool hitWall = !other.isTrigger && (blockingLayers.value & (1 << other.gameObject.layer)) != 0;

        if (!hitEnemy && !hitWall)
            return;

        spent = true;

        if (hitEnemy) 
        { 
            other.GetComponent<Enemy>().TakeDamage(2);
            Destroy(gameObject);
        }
    }
}
