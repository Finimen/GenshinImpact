using UnityEngine.InputSystem;

namespace Assets.Scripts.InputSystem
{
    public class AccelerationProcessor : InputProcessor<float>
    {
        public float accelerationFactor = 1.0f;

        public override float Process(float value, InputControl control)
        {
            //float timeHeld = control.ReadValue<float>(); // ѕолучаем врем€ удержани€ клавиши
            //return value * (1 + accelerationFactor * timeHeld); // »змен€ем значение с учетом времени удержани€
            
            return 0;
        }
    }
}