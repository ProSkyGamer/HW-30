#region

using Bank;
using UnityEngine;

#endregion

namespace DefaultNamespace
{
    public class BankTest : MonoBehaviour
    {
        [SerializeField] private BankUI _bankUIPrefab;
        [SerializeField] private Transform _spawnPosition;
        [SerializeField] private Transform _container;
        private ReactBank _reactBank;
        private BankUI _bankUI;

        private void Awake()
        {
            _reactBank = new();

            _bankUI = Instantiate(_bankUIPrefab, _spawnPosition.position, Quaternion.identity, _container);
            _bankUI.Initialize(_reactBank.ObservableDict);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.W))
                _reactBank.AddCurrency(CurrencyType.Coins, 10);

            if (Input.GetKeyDown(KeyCode.S))
                _reactBank.AddCurrency(CurrencyType.Dollars, 10);

            if (Input.GetKeyDown(KeyCode.X))
                _reactBank.AddCurrency(CurrencyType.Energy, 10);
        }
    }
}