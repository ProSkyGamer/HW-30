#region

using System;
using System.Collections.Generic;
using System.Linq;

#endregion

namespace Bank
{
    public class Bank
    {
        private readonly Dictionary<CurrencyType, int> _storedCurrency = new();
        private readonly Dictionary<CurrencyType, Action<int>> _currencyChangeActions = new();

        public int this[CurrencyType type] => _storedCurrency.TryGetValue(type, out int value) ? value : 0;

        public void AddCurrency(CurrencyType type, int amount)
        {
            _storedCurrency[type] = _storedCurrency.TryGetValue(type, out int stored) ? stored + amount : amount;

            if (_currencyChangeActions.TryGetValue(type, out Action<int> actionOnChange))
                actionOnChange?.Invoke(_storedCurrency[type]);
        }

        public bool TrySpendCurrency(CurrencyType type, int amount)
        {
            if (_storedCurrency.TryGetValue(type, out int storedAmount))
                if (storedAmount >= amount)
                {
                    _storedCurrency[type] -= amount;

                    if (_currencyChangeActions.TryGetValue(type, out Action<int> actionOnChange))
                        actionOnChange?.Invoke(_storedCurrency[type]);

                    return true;
                }

            return false;
        }

        public void Subscribe(CurrencyType type, Action<int> onChangeAction)
        {
            if (_currencyChangeActions.TryAdd(type, onChangeAction) == false)
                _currencyChangeActions[type] += onChangeAction;
        }

        public void Unsubscribe(CurrencyType type, Action<int> action)
        {
            if (_currencyChangeActions.TryGetValue(type, out Action<int> savedAction) == false)
                return;

            savedAction -= action;

            if (savedAction == null)
                _currencyChangeActions.Remove(type);
            else
                _currencyChangeActions[type] = savedAction;
        }

        public List<CurrencyType> GetAllStoredCurrencyTypes()
        {
            return _storedCurrency.Keys.ToList();
        }
    }
}