using UnityEngine;

public class StunState : BaseState
{
    [SerializeField] string _animName;
    bool _onDone = true;

    protected override void Awake()
    {
        base.Awake();
        _stateName = StateMachine.SelfieState;
        _nextStates = new string[] { StateMachine.IdleState };
    }

    public override void EnterState()
    {

    }

    public override string Execute(float dt)
    {
        if (!_onDone) return StateName;

        return StateMachine.IdleState;
    }

    public override void ExitState()
    {

    }

    public override bool IsSuitable()
    {
        return true;
    }

    public float shakeThreshold = 2.0f;

    public float shakeCheckInterval = 0.1f;

    private Vector3 lastAcceleration;
    private float shakeTimer = 0f;

    void Start()
    {
        lastAcceleration = Input.acceleration;
    }

    void Update()
    {
        shakeTimer += Time.deltaTime;

        if (shakeTimer >= shakeCheckInterval)
        {
            DetectShake();
            shakeTimer = 0f;
        }
    }

    void DetectShake()
    {
        Vector3 currentAcceleration = Input.acceleration;

        float deltaX = Mathf.Abs(currentAcceleration.x - lastAcceleration.x);

        if (deltaX > shakeThreshold)
        {

        }

        lastAcceleration = currentAcceleration;
    }
}
