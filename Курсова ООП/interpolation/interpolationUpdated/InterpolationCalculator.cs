using System;
namespace interpolationUpdated
{
    public static class InterpolationCalculator
    {
        public static int LagrangeIterationCount { get; private set; }
        public static int AitkenDepth { get; private set; }
        public static int AitkenWidth { get; private set; }
        public static Polynomial GetLagrangePolynomial(double[] X, double[] Y)
        {
            int iterations = 0;
            for (int i = 0; i < X.Length; i++)
            {
                for (int j = 0; j < X.Length; j++)
                {
                    if (j == i) continue;
                    iterations++;
                }
            }
            LagrangeIterationCount = iterations;
            Polynomial result = new Polynomial(0);
            for (int i = 0; i < X.Length; i++)
            {
                Polynomial term = new Polynomial(1);
                for (int j = 0; j < X.Length; j++)
                {
                    if (j == i) continue;
                    term = term.Multiply(new Polynomial(new double[] { -X[j], 1 }).DivideByConstant(X[i] - X[j]));
                }
                term = term.MultiplyByConstant(Y[i]);
                result = result.Add(term);
            }
            return result;
        }
        public static Polynomial GetAitkenPolynomial(double[] X, double[] Y)
        {
            AitkenDepth = 0;
            AitkenWidth = X.Length;
            int n = X.Length;
            var P = new Polynomial[n, n];
            for (int i = 0; i < n; i++) P[i, 0] = new Polynomial(Y[i]);
            for (int j = 1; j < n; j++)
            {
                AitkenDepth=j;
                for (int i = 0; i < n - j; i++)
                {
                    var a = Polynomial.LinearTerm(X[i + j]).Multiply(P[i, j - 1]);
                    var b = Polynomial.LinearTerm(X[i]).Multiply(P[i + 1, j - 1]);
                    var num = a.Subtract(b);
                    double denom = X[i] - X[i + j];
                    if (Math.Abs(denom) < 1e-12)
                        throw new InvalidOperationException("Занадто малий знаменник.");
                    P[i, j] = num.DivideByConstant(denom);
                }
            }
            return P[0, n - 1];
        }
    }
}