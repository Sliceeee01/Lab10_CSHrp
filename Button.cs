using System;
namespace lab10.Models
{
    public class Button
    {
        public event Action OnClick;
        public void Click() => OnClick?.Invoke();
    }
}