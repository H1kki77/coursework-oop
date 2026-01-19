using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
public class Polynomial
{
    public List<double> Coeffs { get; private set; }
    public int Degree => Coeffs?.Count > 0 ? Coeffs.Count - 1 : -1;
    public Polynomial(double constant) : this(new[] { constant }) { }
    public Polynomial(IEnumerable<double> coeffs)
    {
        Coeffs = coeffs?.ToList() ?? new List<double> { 0 };
        Normalize();
    }
    public static Polynomial LinearTerm(double c) => new Polynomial(new double[] { -c, 1 });
    private void Normalize()
    {
        while (Coeffs.Count > 1 && Math.Abs(Coeffs.Last()) < 1e-10)
            Coeffs.RemoveAt(Coeffs.Count - 1);
    }
    public double Evaluate(double x)
    {
        double result = 0;
        for (int i = Degree; i >= 0; i--)
            result = result * x + Coeffs[i];
        return result;
    }
    public Polynomial Add(Polynomial other) => Combine(other, (a, b) => a + b);
    public Polynomial Subtract(Polynomial other) => Combine(other, (a, b) => a - b);
    private Polynomial Combine(Polynomial other, Func<double, double, double> op)
    {
        int max = Math.Max(Degree, other.Degree);
        var result = new double[max + 1];
        for (int i = 0; i <= max; i++)
        {
            double a = i <= Degree ? Coeffs[i] : 0;
            double b = i <= other.Degree ? other.Coeffs[i] : 0;
            result[i] = op(a, b);
        }
        return new Polynomial(result);
    }
    public Polynomial Multiply(Polynomial other)
    {
        if (Degree == -1 || other.Degree == -1) return new Polynomial(0);
        var result = new double[Degree + other.Degree + 1];
        for (int i = 0; i <= Degree; i++)
            for (int j = 0; j <= other.Degree; j++)
                result[i + j] += Coeffs[i] * other.Coeffs[j];
        return new Polynomial(result);
    }
    public Polynomial MultiplyByConstant(double scalar) =>
        new Polynomial(Coeffs.Select(c => c * scalar));
    public Polynomial DivideByConstant(double scalar)
    {
        if (Math.Abs(scalar) < 1e-12)
            throw new DivideByZeroException("Неможливо поділити на нуль або дуже мале число.");
        return new Polynomial(Coeffs.Select(c => c / scalar));
    }
    public override string ToString()
    {
        if (Degree == -1 || Coeffs.All(c => Math.Abs(c) < 1e-10)) return "0";
        var sb = new StringBuilder();
        var culture = CultureInfo.InvariantCulture;
        for (int i = Degree; i >= 0; i--)
        {
            double c = Coeffs[i];
            if (Math.Abs(c) < 1e-10) continue;

            string sign = sb.Length == 0 ? (c < 0 ? "-" : "") : (c < 0 ? " - " : " + ");
            double abs = Math.Abs(c);
            string coeffStr = (Math.Abs(abs - 1) > 1e-7 || i == 0) ? abs.ToString("F4", culture) : "";
            sb.Append(sign);
            sb.Append(coeffStr);
            if (i >= 1) sb.Append((coeffStr != "" ? "*" : "") + "x" + (i > 1 ? $"^{i}" : ""));
        }
        return sb.ToString();
    }
}