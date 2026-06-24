using System.ComponentModel;

namespace _2025._05._14_Yesodot_Y1
{
    class Bottle
    {
        private double currentAmount;
        private double capacity;
        private bool isOpen;
        public Bottle(double currentAmount, double capacity, bool isOpen)
        {
            this.currentAmount = currentAmount;
            this.capacity = capacity;
            this.isOpen = isOpen;
        }
        public double GetCurrentAmount()
        {
            return currentAmount;
        }
        public double GetCapacity()
        {
            return capacity;
        }
        public bool IsOpen()
        {
            return isOpen;
        }
        public void SetCurrentAmount(double currentAmount)
        {
            this.currentAmount = currentAmount;
        }
        public void SetCapacity(double capacity)
        {
            this.capacity = capacity;
        }
        public void SetIsOpen(bool isOpen)
        {
            this.isOpen = isOpen;
        }

        public bool HasMoreAmount(Bottle otherBottle)
        {
            return this.currentAmount > otherBottle.GetCurrentAmount();
        }
    }
}
