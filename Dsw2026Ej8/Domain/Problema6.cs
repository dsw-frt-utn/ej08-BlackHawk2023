using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Domain
{
    internal class Problema6
    {
        public string NormalizarCodigoProducto(string? code)
        {
            return Extensions.ToProductCode(code);
        }
    }
}
