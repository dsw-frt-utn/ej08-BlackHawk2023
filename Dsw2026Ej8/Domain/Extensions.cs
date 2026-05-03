using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal static class Extensions
    {
        public static string ToProductCode(this string? productCode)
        {
            if (productCode == null)
                return "SIN-CODIGO";
            return productCode.ToUpper().Trim().Replace(" ","-");
        }
    }
}
