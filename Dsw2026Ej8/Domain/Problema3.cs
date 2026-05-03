using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class  Product
    {
        private long _code;
        private string _description;
        private decimal _price;

        public Product(long code, string description, decimal price)
        {
            _code = code;
            _description = description;
            _price = price;
        }

        public void SetCode(long code)
        {
            _code = code;
        }

        public void SetDescription(string description)
        {
            _description = description;
        }

        public void SetPrice(decimal price)
        {
            _price = price;
        }

        public long GetCode()
        {
            return _code;
        }

        public string GetDescription()
        {
            return _description;
        }

        public decimal GetPrice()
        {
            return _price;
        }

    }

    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copyValue = originalValue;
            copyValue++;
            Product copyProduct = product;
            copyProduct.SetDescription("Descripción Modificada");
            return $"{originalValue} -  {copyValue} - {product.GetCode()}";
        }
    }
}
