using UnityEngine;
using System.Collections.Generic;

public partial class LumenGame
{
    // A7: Prefab quai vat goc
    [SerializeField]
    private GameObject caveCreaturePrefab;

    // A8: Prefab Variant
    [SerializeField]
    private GameObject caveCreatureVariantPrefab;

    class Enemy
    {
        public Rigidbody2D body;
        public Vector2 origin;
        public float phase;
        public SpriteRenderer sr;
    }

    void EnemyAt(Vector2 p)
    {
        // Tai Prefab goc
        if (caveCreaturePrefab == null)
        {
            caveCreaturePrefab =
                Resources.Load<GameObject>(
                    "BaiTap_C6_9/Prefabs/CaveCreature"
                );
        }

        // Tai Prefab Variant
        if (caveCreatureVariantPrefab == null)
        {
            caveCreatureVariantPrefab =
                Resources.Load<GameObject>(
                    "BaiTap_C6_9/Prefabs/CaveCreatureVariant"
                );
        }

        // A8: Sinh xen ke quai vat goc va Variant
        bool useVariant = enemies.Count % 2 == 1;

        GameObject selectedPrefab =
            useVariant && caveCreatureVariantPrefab != null
                ? caveCreatureVariantPrefab
                : caveCreaturePrefab;

        if (useVariant && caveCreatureVariantPrefab == null)
        {
            Debug.LogWarning(
                "Khong tim thay CaveCreatureVariant!"
            );
        }

        // Phuong an du phong neu thieu Prefab
        if (selectedPrefab == null)
        {
            Debug.LogError(
                "Khong tim thay Prefab quai vat!"
            );

            var fallback = SpriteObj(
                "Cave creature",
                slimes[0],
                p,
                5
            );

            var fallbackBody =
                fallback.gameObject
                    .AddComponent<Rigidbody2D>();

            fallbackBody.bodyType =
                RigidbodyType2D.Kinematic;

            fallbackBody.interpolation =
                RigidbodyInterpolation2D.Interpolate;

            Trigger(
                fallback.gameObject,
                new Vector2(0.75f, 0.5f),
                "Enemy"
            );

            enemies.Add(new Enemy
            {
                body = fallbackBody,
                origin = p,
                phase = enemies.Count * 2f,
                sr = fallback
            });

            return;
        }

        // Sinh Prefab hoac Prefab Variant
        GameObject enemyObject = Instantiate(
            selectedPrefab,
            new Vector3(p.x, p.y, 0),
            Quaternion.identity,
            GroupFor("Cave creature")
        );

        // Lay cac Component ke thua tu Prefab
        SpriteRenderer sr =
            enemyObject.GetComponent<SpriteRenderer>();

        Rigidbody2D rb =
            enemyObject.GetComponent<Rigidbody2D>();

        rb.interpolation =
            RigidbodyInterpolation2D.Interpolate;

        // Dang ky quai vat vao danh sach
        enemies.Add(new Enemy
        {
            body = rb,
            origin = p,
            phase = enemies.Count * 2f,
            sr = sr
        });
    }
}