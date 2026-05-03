using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    partial class ProductHelper
    {
        private void GuardarDatos(long code, string description, decimal price)
        {
            _code = code;
            _description = description;
            _price = price;
        }
    }
}
