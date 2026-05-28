using UnityEngine;

public class RandomAnimationOffset : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();

        // Método 1: cambiar el tiempo inicial
        anim.Play(anim.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, Random.Range(0f, 1f));
    }
}
