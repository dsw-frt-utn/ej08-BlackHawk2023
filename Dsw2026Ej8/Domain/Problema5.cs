using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Sale
    {
        protected string _type;
        protected decimal _amount;

        public virtual decimal CalculateTotal()
        {
            return 0m;
        }

        public void SetAmount(decimal amount)
        {
            _amount = amount;
        }

        public void SetType(string type)
        {
            _type = type;
        }

        public decimal GetAmount()
        {
            return _amount;
        }

        public string GetType()
        {
            return _type;
        }
    }

    internal class RetailSale : Sale
    {
        public RetailSale(decimal amount)
        {
            this._type = "Retail";
            this._amount = amount;
        }

        public override decimal CalculateTotal()
        {
            return _amount;
        }
    }

    internal class WholesaleSale : Sale
    {
        public WholesaleSale(decimal amount)
        {
            this._type = "Wholesale";
            this._amount = amount;
        }

        public override decimal CalculateTotal()
        {
            return _amount*0.9m;
        }
    }

    internal class Problema5
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            return sale.CalculateTotal();
        }

        public string VerificarTipo(Sale sale)
        {
            decimal total = ObtenerImporteFinal(sale);
            string type = sale.GetType();
            return $"Tipo de venta: {type}, Importe final: {total}";
        }
    }
}
