public abstract class EnemyState
{
    protected EnemyController enemy;
    protected StateMachine stateMachine;

    protected EnemyState(EnemyController enemy, StateMachine sm)
    {
        this.enemy = enemy;
        this.stateMachine = sm;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void Exit() { }
}
