using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LockRotator : MonoBehaviour
{
    void Start()
    {
        transform.DORotate(new Vector3(0, 30, 0), .5f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.Linear)
            .SetRelative(true);
    }
}
