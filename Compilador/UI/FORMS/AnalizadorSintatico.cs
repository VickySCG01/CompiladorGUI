using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Compilador.UI.FORMS;

public class AnalizadorSintactico
{
    public List<string> Errores { get; private set; } = new List<string>();

    private List<Token> tokens;
    private int posicion;
    private Token actual;

    public void Parse(List<Token> tokensEntrada)
    {
        tokens = tokensEntrada;
        posicion = 0;
        actual = tokens.Count > 0 ? tokens[0] : null;

        ParserPrograma();
    }

    private void Avanzar()
    {
        posicion++;

        if (posicion < tokens.Count)
            actual = tokens[posicion];
        else
            actual = null;
    }

    private void MatchTipo(int tipoEsperado)
    {
        if (actual != null && actual.Tipo == tipoEsperado)
        {
            Avanzar();
        }
        else
        {
            Error($"Se esperaba tipo {tipoEsperado} y se encontró {actual?.Tipo}");
        }
    }

    private void MatchLexema(string lexemaEsperado)
    {
        if (actual != null && actual.Lexema == lexemaEsperado)
        {
            Avanzar();
        }
        else
        {
            Error($"Se esperaba '{lexemaEsperado}' y se encontró '{actual?.Lexema}'");
        }
    }


    private void Error(string mensaje)
    {
        Errores.Add($"Error sintáctico (línea {actual?.Linea}): {mensaje}");
    }


    private void ParserPrograma()
    {
        MatchLexema("PROGRAM");
        MatchTipo(Token.ID);
        MatchTipo(Token.SEMICOLON);
    }

    private void Programa()
    {
        while (actual != null)
        {
            Sentencia();
        }
    }

    private void Sentencia()
    {
        if (actual == null) return;

        if (actual.Tipo == Token.ID)
        {
            MatchTipo(Token.ID);
            MatchTipo(Token.ASSIGN);
            Expresion();
            MatchTipo(Token.SEMICOLON);
        }
        else
        {
            Error("Sentencia no válida");
            Avanzar();
        }
    }

    private void Expresion()
    {
        Termino();

        while (actual != null &&
              (actual.Tipo == Token.PLUS || actual.Tipo == Token.MINUS))
        {
            Avanzar();
            Termino();
        }
    }

    private void Termino()
    {
        Factor();

        while (actual != null &&
              (actual.Tipo == Token.MULTIPLY || actual.Tipo == Token.DIVIDE))
        {
            Avanzar();
            Factor();
        }
    }

    private void Factor()
    {
        if (actual == null) return;

        if (actual.Tipo == Token.ID)
        {
            MatchTipo(Token.ID);
        }
        else if (actual.Tipo == Token.NUM_INT)
        {
            MatchTipo(Token.NUM_INT);
        }
        else if (actual.Tipo == Token.NUM_REAL)
        {
            MatchTipo(Token.NUM_REAL);
        }
        else
        {
            Error("Factor inválido");
            Avanzar();
        }
    }
}