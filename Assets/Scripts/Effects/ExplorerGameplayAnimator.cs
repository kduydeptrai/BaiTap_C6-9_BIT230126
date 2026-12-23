
using UnityEngine;

public class ExplorerGameplayAnimator : MonoBehaviour
{
    private SpriteRenderer original;
    private SpriteRenderer artwork;
    private Animator animator;

    public static ExplorerGameplayAnimator Create(
        SpriteRenderer original)
    {
        var controller =
            Resources.Load<RuntimeAnimatorController>(
                "BaiTap_C6_9/ExplorerAnimationDemo");

        if (controller == null)
        {
            Debug.LogWarning("Animator Controller not found");
            return null;
        }

        var go = new GameObject("Atlas Animator Artwork");
        go.transform.SetParent(original.transform, false);

        // Bu chenh lech Pivot cua Sprite
        go.transform.localPosition =
            new Vector3(0, -0.625f, 0);

        var script =
            go.AddComponent<ExplorerGameplayAnimator>();

        script.original = original;

        script.artwork = go.AddComponent<SpriteRenderer>();
        script.artwork.sharedMaterial = original.sharedMaterial;
        script.artwork.sortingLayerID = original.sortingLayerID;
        script.artwork.sortingOrder = original.sortingOrder;
        script.artwork.enabled = false;

        script.animator = go.AddComponent<Animator>();
        script.animator.runtimeAnimatorController = controller;
        script.animator.enabled = false;

        return script;
    }

    public void Apply(bool useAnimator, bool running)
    {
        animator.enabled = useAnimator;

        if (!useAnimator)
        {
            artwork.enabled = false;
            return;
        }

        animator.SetBool("IsRunning", running);

        artwork.flipX = original.flipX;
        artwork.enabled = original.enabled;
        original.enabled = false;
    }

    public void OnFootstep()
    {
        Debug.Log("Atlas Footstep");
    }
}
