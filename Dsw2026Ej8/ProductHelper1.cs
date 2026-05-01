using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    partial class ProductHelper
    {
        private long _code;
        private string _description;
        private decimal _price;
        public ProductHelper()
        {
            _code = 0;
            _description = string.Empty;
            _price = 0m;
        }

        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            GuardarDatos(code, description, price);
            return $"[{_code}] {_description} - {_price:C}";
        }
    }
}
