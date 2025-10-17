using UnityEngine;

public class MarkObjectAnim : MarkObject
{
    [SerializeField] float _timeMove;
    [SerializeField] LeanTweenType _ease;

    protected override void UpdateTransform()
    {
        transform.LeanMoveLocal(Vector3.zero, _timeMove).setEase(_ease);
    }
}
