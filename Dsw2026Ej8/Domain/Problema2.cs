using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            decimal total = quantity > 0 ? quantity * unitPrice : 0;
            var clase = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = total
            };
            return $"{clase.Code}-{clase.Description}-{clase.Total}";
        }
    }
}
