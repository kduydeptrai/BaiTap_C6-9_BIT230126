
using UnityEngine;

public class CrystalAnimationPlayback : MonoBehaviour
{
    private LumenGame game;
    private Animator crystalAnimator;

    public void Bind(LumenGame owner, Animator target)
    {
        game = owner;
        crystalAnimator = target;

        UpdatePlayback();
    }

    void LateUpdate()
    {
        UpdatePlayback();
    }

    void UpdatePlayback()
    {
        if (crystalAnimator == null)
            return;

        if (game == null)
        {
            crystalAnimator.speed = 0f;
            return;
        }

        crystalAnimator.speed =
            game.CrystalAnimationPlaying ? 1f : 0f;
    }
}
