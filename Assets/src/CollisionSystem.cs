using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central collision detection. "Pixel-perfect" hits are approximated with
/// accurate 2D overlap tests (tight Box/Circle Collider2D). If true
/// sprite-alpha collision is required, swap checkPixelPerfect for a
/// texture-read implementation.
/// </summary>
public class CollisionSystem : MonoBehaviour
{
    /// <summary>Overlap test used for "pixel-perfect" hit registration.</summary>
    public bool checkPixelPerfect(Collider2D a, Collider2D b)
    {
        if (a == null || b == null) return false;
        return a.IsTouching(b);
    }

    public bool bulletHitsEnemy(Bullet bullet, Enemy enemy) =>
        bullet.owner == Bullet.Owner.Player && checkPixelPerfect(bullet.GetComponent<Collider2D>(), enemy.GetComponent<Collider2D>());

    public bool bulletHitsPlayer(Bullet bullet, Player player) =>
        bullet.owner == Bullet.Owner.Enemy && checkPixelPerfect(bullet.GetComponent<Collider2D>(), player.GetComponent<Collider2D>());

    public bool playerHitsEnemy(Player player, Enemy enemy) =>
        checkPixelPerfect(player.GetComponent<Collider2D>(), enemy.GetComponent<Collider2D>());

    /// <summary>Called by Game each frame: resolves all bullet-entity collisions.</summary>
    public void resolveCollisions(List<Bullet> bullets, List<Enemy> enemies, Player player, List<Echo> echoes = null)
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Bullet b = bullets[i];

            if (b.owner == Bullet.Owner.Player)
            {
                foreach (Enemy e in enemies)
                {
                    if (e != null && e.isAlive )
                    {
                        if (bulletHitsEnemy(b, e))
                        {
                            e.takeDamage(b.getDamage());             // US-005: effect + health reduction
                            destroyEntity(b.gameObject);
                            bullets.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
            else if (b.owner == Bullet.Owner.Enemy)
            {
                // US-024: enemy bullets hit the echo first — it is a valid decoy
                // target and hits on it never damage the player.
                Echo echo = findEchoHit(b, echoes);
                if (echo != null)
                {
                    echo.TryAbsorbHit();                             // consume a decoy charge
                    destroyEntity(b.gameObject);
                    bullets.RemoveAt(i);
                    if (echo.decoyHits <= 0)
                    {
                        Debug.Log("[Echo] Absorbed an enemy bullet and was destroyed (decoy spent).");
                        destroyEntity(echo.gameObject);              // one hit destroys it (more with Echo Shield)
                    }
                    else
                    {
                        Debug.Log("[Echo] Absorbed an enemy bullet; " + echo.decoyHits
                                  + " shield charge(s) left, still flying.");
                    }
                    continue;
                }

                if (player != null && player.state == Player.PlayerState.Alive && bulletHitsPlayer(b, player))
                {
                    player.takeDamage(b.getDamage());
                    destroyEntity(b.gameObject);
                    bullets.RemoveAt(i);
                }
            }
        }

        // Player takes damage on direct collision with enemy
        if (player != null && player.state == Player.PlayerState.Alive)
        {
            foreach (Enemy e in enemies)
            {
                if (e != null && e.isAlive && playerHitsEnemy(player, e))
                {
                    player.takeDamage(1);
                    break;
                }
            }
        }
    }

    /// <summary>US-024: returns the first echo hit by the enemy bullet, or null.</summary>
    private Echo findEchoHit(Bullet bullet, List<Echo> echoes)
    {
        if (echoes == null) return null;

        foreach (Echo echo in echoes)
        {
            if (echo == null) continue;

            Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
            Collider2D echoCollider = echo.GetComponent<Collider2D>();
            if (bulletCollider != null && echoCollider != null)
            {
                if (checkPixelPerfect(bulletCollider, echoCollider)) return echo;
            }
            else if (Vector2.Distance(bullet.position, echo.position) <= Echo.DECOY_HIT_RADIUS)
            {
                return echo;                                 // no colliders: distance fallback
            }
        }
        return null;
    }

    /// <summary>
    /// Destroy is not allowed outside Play mode (edit-mode unit tests);
    /// DestroyImmediate is only used there so tests can exercise collision logic.
    /// </summary>
    private static void destroyEntity(GameObject entity)
    {
        if (Application.isPlaying) Destroy(entity);
        else DestroyImmediate(entity);
    }
}