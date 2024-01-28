namespace Assets.Scripts.DamageableSystem
{
    public interface IDamageable
    {
        public abstract void GetDamage(float amount, bool heavyDamage = false);
    }
}