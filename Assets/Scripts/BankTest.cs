#region

using Bank;
using UnityEngine;

#endregion

namespace DefaultNamespace
{
    public class BankTest : MonoBehaviour
    {
        private ReactBank _reactBank;

        private void Awake()
        {
            _reactBank = new();

            Debug.Log($"{_reactBank.TrySpendCurrency(CurrencyType.Coins, 1)}: we spend 1 coin");
        }
    }
}