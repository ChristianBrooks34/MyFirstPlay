public class RangedAttack<TData> : BaseAttack<TData> where TData : RangeAttackData
{
    public float DistanceAttack;
    public Projectile Projectile { get; protected set; }
}
