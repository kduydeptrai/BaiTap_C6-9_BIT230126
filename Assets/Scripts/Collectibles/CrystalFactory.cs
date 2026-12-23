
using UnityEngine;

public partial class LumenGame
{
    [SerializeField]
    private GameObject crystalPrefab;

    class Item
    {
        public GameObject go;
        public Vector2 origin;
        public SpriteRenderer sr;
        public Animator animator;
        public bool cycleSprites;
    }

    public bool CrystalAnimationPlaying =>
        started &&
        !paused &&
        !won &&
        !lost &&
        !IsTransitioning &&
        !loadingPresentation;

    void Gem(Vector2 p, bool bonus = false)
    {
        if (crystalPrefab == null)
        {
            crystalPrefab = Resources.Load<GameObject>(
                "BaiTap_C6_9/Prefabs/Crystal"
            );
        }

        GameObject go;

        if (crystalPrefab != null)
        {
            go = Instantiate(
                crystalPrefab,
                p,
                Quaternion.identity,
                GroupFor("Crystal")
            );
        }
        else
        {
            go = SpriteObj(
                "Crystal",
                gems[0],
                p,
                6
            ).gameObject;
        }

        go.name = bonus ? "Secret Crystal" : "Crystal";

        if (bonus)
        {
            go.transform.localScale *= 1.15f;
        }

        Transform visual = go.transform.Find("Visual");

        SpriteRenderer sr = null;
        Animator crystalAnimator = null;

        if (visual != null)
        {
            sr = visual.GetComponent<SpriteRenderer>();

            crystalAnimator =
                visual.GetComponent<Animator>();
        }

        if (sr == null)
        {
            sr = go.GetComponent<SpriteRenderer>();

            if (sr == null)
            {
                sr = go.AddComponent<SpriteRenderer>();
            }
        }

        bool cycleSprites =
            sr.sprite == null ||
            sr.sprite == gems[0] ||
            sr.sprite == gems[1];

        if (sr.sprite == null)
        {
            sr.sprite = gems[0];
        }

        sr.sortingOrder = 6;

        BoxCollider2D box =
            go.GetComponent<BoxCollider2D>();

        if (box == null)
        {
            box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.42f, 0.6f);
        }

        box.isTrigger = true;

        LumenMarker marker =
            go.GetComponent<LumenMarker>();

        if (marker == null)
        {
            marker = go.AddComponent<LumenMarker>();
        }

        marker.kind = bonus ? "SecretGem" : "Gem";

        if (crystalAnimator != null &&
            crystalAnimator.runtimeAnimatorController != null)
        {
            crystalAnimator.applyRootMotion = false;
            crystalAnimator.enabled = true;

            var playback = crystalAnimator
                .GetComponent<CrystalAnimationPlayback>();

            if (playback == null)
            {
                playback = crystalAnimator.gameObject
                    .AddComponent<CrystalAnimationPlayback>();
            }

            playback.Bind(this, crystalAnimator);
        }
        else
        {
            crystalAnimator = null;
        }

        items.Add(new Item
        {
            go = go,
            origin = p,
            sr = sr,
            animator = crystalAnimator,
            cycleSprites = cycleSprites
        });
    }
}
