#region

using System;
using System.Collections.Generic;
using Bank;
using Rects;
using UnityEngine;

#endregion

public class BankUI : MonoBehaviour
{
    [SerializeField] private Transform _allCurrenciesContainer;
    [SerializeField] private BankCurrencyUI _currencyUIPrefab;

    [SerializeField] private CurrencySpritesSO _currencySpritesSO;

    private readonly Dictionary<CurrencyType, BankCurrencyUI> _allCreatedCurrencyUIs = new();

    private IReadonlyObservableDict<CurrencyType, int> _bank;

    public void Initialize(IReadonlyObservableDict<CurrencyType, int> bank)
    {
        _bank = bank;

        foreach (CurrencyType currencyType in Enum.GetValues(typeof(CurrencyType)))
        {
            bank.Subscribe(currencyType, OnCurrencyChanged);
        }

        UpdateAllCurrenciesFor(_bank);
    }

    private void OnCurrencyChanged(CurrencyType currencyType, int newValue)
    {
        UpdateCurrency(currencyType, newValue);
    }

    private void UpdateAllCurrenciesFor(IReadonlyObservableDict<CurrencyType, int> bank)
    {
        foreach (CurrencyType currencyType in bank.Keys)
        {
            UpdateCurrency(currencyType, bank[currencyType]);
        }
    }

    private void UpdateCurrency(CurrencyType currencyType, int currencyAmount)
    {
        if (_allCreatedCurrencyUIs.TryGetValue(currencyType, out BankCurrencyUI currencyUI))
            currencyUI.UpdateAmount(currencyAmount);
        else
            AddCurrencyUI(currencyType, currencyAmount);
    }

    private void AddCurrencyUI(CurrencyType currencyType, int startingAmount)
    {
        BankCurrencyUI createdCurrencyUI = Instantiate(_currencyUIPrefab, _allCurrenciesContainer);
        createdCurrencyUI.Initialize(_currencySpritesSO.GetCurrencySpriteFor(currencyType), startingAmount);

        _allCreatedCurrencyUIs.Add(currencyType, createdCurrencyUI);
    }

    private void OnDestroy()
    {
        foreach (CurrencyType currencyType in _bank.Keys)
        {
            _bank.Unsubscribe(currencyType, OnCurrencyChanged);
        }
    }
}