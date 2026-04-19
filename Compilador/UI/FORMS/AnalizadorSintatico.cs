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

        try
        {
            Programa();
        }
        catch (Exception ex)
        {
            Errores.Add("Error crítico: " + ex.Message);
        }
    }
    private void Avanzar()
    {
        posicion++;
        if (posicion < tokens.Count)
            actual = tokens[posicion];
        else
            actual = null;
    }

    private bool Coincidir(int tipoEsperado)
    {
        if (actual != null && actual.Tipo == tipoEsperado)
        {
            Avanzar();
            return true;
        }
        else
        {
            Error($"Se esperaba token {tipoEsperado} y se encontró {actual?.Tipo}");
            return false;
        }
    }

    private void Error(string mensaje)
    {
        Errores.Add($"Error sintáctico (línea {actual?.Linea}): {mensaje}");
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
            Coincidir(Token.ID);
            Coincidir(Token.ASSIGN);
            Expresion();
            Coincidir(Token.SEMICOLON);
        }
        else if (actual.Tipo == Token.PRINT)
        {
            Coincidir(Token.PRINT);
            Expresion();
            Coincidir(Token.SEMICOLON);
        }
        else if (actual.Tipo == Token.IF)
        {
            Coincidir(Token.IF);
            Expresion();
            Coincidir(Token.THEN);
            Sentencia();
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
            Coincidir(Token.ID);
        }
        else if (actual.Tipo == Token.NUM_INT)
        {
            Coincidir(Token.NUM_INT);
        }
        else if (actual.Tipo == Token.NUM_REAL)
        {
            Coincidir(Token.NUM_REAL);
        }
        else if (actual.Tipo == Token.LPAREN)
        {
            Coincidir(Token.LPAREN);
            Expresion();
            Coincidir(Token.RPAREN);
        }
        else
        {
            Error("Factor inválido");
            Avanzar();
        }
    }
}