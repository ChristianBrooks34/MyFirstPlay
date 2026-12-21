public class RangedAttack<TData> : BaseAttack<TData> where TData : RangeAttackData
{
    public Projectile Projectile { get; protected set; }
}
