using System;

namespace IncrementalGalaxy.Core.Economy
{
    /// <summary>
    /// What the player owns between runs.
    /// </summary>
    public sealed class Wallet
    {
        private double _stardust;
        private double _elements;

        public Wallet(double stardust = 0d, double elements = 0d)
        {
            _stardust = Math.Max(0d, stardust);
            _elements = Math.Max(0d, elements);
        }

        public double Stardust => _stardust;

        public double Elements => _elements;

        /// <summary>Raised after any balance changes.</summary>
        public event Action Changed;

        public double Get(CurrencyType currency)
        {
            return currency == CurrencyType.Stardust ? _stardust : _elements;
        }

        public void Add(CurrencyType currency, double amount)
        {
            if (amount <= 0d || double.IsNaN(amount) || double.IsInfinity(amount))
            {
                return;
            }

            if (currency == CurrencyType.Stardust)
            {
                _stardust += amount;
            }
            else
            {
                _elements += amount;
            }

            Changed?.Invoke();
        }

        public bool CanAfford(CurrencyType currency, double amount)
        {
            return Get(currency) >= amount;
        }

        /// <summary>Takes the amount if the player has it. Returns false and changes nothing otherwise.</summary>
        public bool TrySpend(CurrencyType currency, double amount)
        {
            if (amount < 0d || !CanAfford(currency, amount))
            {
                return false;
            }

            if (currency == CurrencyType.Stardust)
            {
                _stardust -= amount;
            }
            else
            {
                _elements -= amount;
            }

            Changed?.Invoke();
            return true;
        }
    }
}
