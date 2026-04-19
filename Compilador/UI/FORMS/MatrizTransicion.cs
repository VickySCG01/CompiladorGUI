using System;

namespace Compilador.UI.FORMS
{
    public class MatrizTransicion
    {
        private const int NUM_COLS = 20;
        private readonly int[,] _matriz =
        {
           /*0 Inicial */ {   1,   2, 501,   0, 300, 400, 403, 303, 304, 305, 401, 402, 308, 309, 310, 311, 312, 313, 314, 500 },
           /*1 ID       */{   1,   1, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100 },
           /*2 NUM_INT  */{ 200,   2,   3, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 200, 502 },
           /*3 NUM_REAL */{ 201,   3, 503, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 201, 503 },
        };

        /// <summary>Devuelve el indice de columna para el caracter dado.</summary>
        public int ObtenerColumna(char c)
        {
            if (char.IsLetter(c) || c == '_') return 0;
            if (char.IsDigit(c))              return 1;
            if (c == '.')                     return 2;
            if (char.IsWhiteSpace(c))         return 3;

            switch (c)
            {
                case ';':  return 4;
                case '=':  return 5;
                case '/':  return 6;
                case '+':  return 7;
                case '-':  return 8;
                case '*':  return 9;
                case '>':  return 10;
                case '<':  return 11;
                case ':':  return 12;
                case '(':  return 13;
                case ')':  return 14;
                case '{':  return 15;
                case '}':  return 16;
                case ',':  return 17;
                case '\'': return 18;
                default:   return 19;
            }
        }

        public int SiguienteEstado(int estado, int columna)
        {
            if (estado < 0 || estado >= _matriz.GetLength(0))
                throw new ArgumentOutOfRangeException(nameof(estado),
                    $"Estado {estado} fuera de rango.");
            if (columna < 0 || columna >= NUM_COLS)
                throw new ArgumentOutOfRangeException(nameof(columna),
                    $"Columna {columna} fuera de rango.");

            return _matriz[estado, columna];
        }
    }
}
