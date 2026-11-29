using System;
using UnityEngine;

namespace EgyptBetweenWorlds.Economy
{
    public sealed class PlayerWallet : MonoBehaviour
    {
        [SerializeField, Min(0)] private int startingCash = 500;
        public int Balance { get; private set; }
        public event Action<int> BalanceChanged;

        private void Awake() { Balance = startingCash; }
        public bool CanAfford(int amount) { return amount >= 0 && Balance >= amount; }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Balance < amount) return false;
            Balance -= amount;
            BalanceChanged?.Invoke(Balance);
            return true;
        }

        public void AddMoney(int amount)
        {
            if (amount <= 0) return;
            checked { Balance += amount; }
            BalanceChanged?.Invoke(Balance);
        }

        public void SetBalance(int amount)
        {
            Balance = Mathf.Max(0, amount);
            BalanceChanged?.Invoke(Balance);
        }
    }
}
