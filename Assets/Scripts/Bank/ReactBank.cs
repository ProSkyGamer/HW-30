#region

using System;
using System.Collections.Generic;
using System.Linq;
using Rects;

#endregion

namespace Bank
{
    public class ReactBank
    {
        // просто чет решил проэксперементировать и вынести словари в отедльный класс
        // и как-то даже больше мне это решение нравится, прошлое чисто на всякий случай оставил

        private readonly ObservableDict<CurrencyType, int> _observableDict = new();

        public int this[CurrencyType key] => _observableDict[key];

        public void Subscribe(CurrencyType type, Action<int> action)
        {
            _observableDict.Subscribe(type, action);
        }

        public void Unsubscribe(CurrencyType type, Action<int> action)
        {
            _observableDict.Unsubscribe(type, action);
        }

        public bool IsEnoughCurrency(CurrencyType currencyType, int amount)
        {
            return _observableDict[currencyType] >= amount;
        }

        public bool TrySpendCurrency(CurrencyType currencyType, int amount)
        {
            if (IsEnoughCurrency(currencyType, amount) == false)
                return false;

            _observableDict[currencyType] -= amount;

            return true;
        }

        public void AddCurrency(CurrencyType currencyType, int amount)
        {
            _observableDict[currencyType] += amount;
        }

        public List<CurrencyType> GetAllStoredCurrencyTypes()
        {
            return _observableDict.Keys.ToList();
        }
    }
}