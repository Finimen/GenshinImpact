namespace Assets.Scripts.BuffSystem
{
    public interface IBuffable
    {
        public void AddBuff(BaseBuff buff);
        public void RemoveBuff(BaseBuff buff);
    }
}