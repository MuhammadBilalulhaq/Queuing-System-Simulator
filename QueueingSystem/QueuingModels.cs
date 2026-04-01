using System;

namespace QueueingSystem
{
    public enum QueueModel { MM1, MG1, GG1 }
    public enum DistributionType { Normal, Uniform, Gamma }

    // ─────────────────────────────────────────────────────────────────────────
    //  Distribution parameters
    // ─────────────────────────────────────────────────────────────────────────
    public class DistributionParameters
    {
        public DistributionType Type { get; set; }
        public double Mean       { get; set; }

        // Normal
        public double StdDev     { get; set; }

        // Uniform
        public double LowerBound { get; set; }
        public double UpperBound { get; set; }

        // Gamma
        public double Shape      { get; set; }   // k  (scale = Mean / k)

        /// <summary>Variance of the distribution.</summary>
        public double GetVariance() => Type switch
        {
            DistributionType.Normal  => StdDev * StdDev,
            DistributionType.Uniform => Math.Pow(UpperBound - LowerBound, 2) / 12.0,
            DistributionType.Gamma   => (Mean * Mean) / Shape,   // Var = k·θ² = Mean²/k
            _                        => 0
        };

        /// <summary>Coefficient of Variation = σ / μ</summary>
        public double GetCV() => Mean > 0 ? Math.Sqrt(GetVariance()) / Mean : 0;
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  Performance measure results container
    // ─────────────────────────────────────────────────────────────────────────
    public class PerformanceMeasures
    {
        public bool   IsStable         { get; set; }
        public string StabilityMessage { get; set; } = "";
        public string ModelUsed        { get; set; } = "";
        public string FormulaUsed      { get; set; } = "";

        public double Rho    { get; set; }   // ρ = λ/μ  (traffic intensity)
        public double P0     { get; set; }   // P₀ = probability system is empty
        public double Lq     { get; set; }   // avg number of customers in QUEUE
        public double L      { get; set; }   // avg number of customers in SYSTEM
        public double Wq     { get; set; }   // avg waiting time in QUEUE
        public double W      { get; set; }   // avg time in SYSTEM
        public double Mu     { get; set; }   // service rate μ
        public double Lambda { get; set; }   // arrival rate λ
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  Queue models calculator
    // ─────────────────────────────────────────────────────────────────────────
    public static class QueueCalculator
    {
        // ╔══════════════════════════════════════════════════════════════════╗
        // ║  M/M/1                                                          ║
        // ║  Arrival  = Poisson  (rate λ)                                   ║
        // ║  Service  = Exponential (rate μ)                                ║
        // ║  Servers  = 1                                                   ║
        // ║  Stability: ρ = λ/μ  <  1                                      ║
        // ║                                                                 ║
        // ║  Formulas (exact):                                              ║
        // ║    ρ  = λ / μ                                                   ║
        // ║    P₀ = 1 − ρ                                                   ║
        // ║    L  = λ / (μ − λ)                                             ║
        // ║    Lq = λ² / [μ(μ − λ)]                                        ║
        // ║    W  = 1  / (μ − λ)                                            ║
        // ║    Wq = λ  / [μ(μ − λ)]                                        ║
        // ╚══════════════════════════════════════════════════════════════════╝
        public static PerformanceMeasures CalculateMM1(double lambda, double mu)
        {
            var pm = new PerformanceMeasures
            {
                ModelUsed   = "M/M/1",
                FormulaUsed = "Exact:  L=λ/(μ-λ)   Lq=λ²/[μ(μ-λ)]   W=1/(μ-λ)   Wq=λ/[μ(μ-λ)]",
                Lambda      = lambda,
                Mu          = mu,
                Rho         = lambda / mu    // ρ = λ / μ
            };

            // ── Stability condition: ρ = λ/μ must be < 1 ─────────────────
            // If ρ ≥ 1 → arrivals are as fast (or faster) than service
            //           → queue grows without bound → UNSTABLE
            if (pm.Rho >= 1.0)
            {
                pm.IsStable         = false;
                pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  ≥  1  →  UNSTABLE";
                return pm;
            }

            // ── Stable region: apply exact M/M/1 formulas ─────────────────
            pm.IsStable         = true;
            pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  <  1  →  STABLE";

            double d = mu - lambda;              // (μ − λ) used in every formula

            pm.P0 = 1.0 - pm.Rho;               // P₀ = 1 − ρ
            pm.L  = lambda / d;                  // L  = λ / (μ − λ)
            pm.Lq = (lambda * lambda) / (mu * d);// Lq = λ² / [μ(μ − λ)]
            pm.W  = 1.0 / d;                     // W  = 1  / (μ − λ)
            pm.Wq = lambda / (mu * d);           // Wq = λ  / [μ(μ − λ)]
            return pm;
        }

        // ╔══════════════════════════════════════════════════════════════════╗
        // ║  M/G/1  (Pollaczek–Khinchine Mean Value Formula)               ║
        // ║  Arrival  = Poisson  (rate λ)                                   ║
        // ║  Service  = General  (mean 1/μ,  variance σ²)                  ║
        // ║  Servers  = 1                                                   ║
        // ║  Stability: ρ = λ/μ  <  1                                      ║
        // ║                                                                 ║
        // ║  P-K Formula:                                                   ║
        // ║    Lq = (λ²σ² + ρ²) / [2(1−ρ)]                                ║
        // ║    L  = ρ + Lq                                                  ║
        // ║    Wq = Lq / λ                                                  ║
        // ║    W  = Wq + 1/μ                                                ║
        // ╚══════════════════════════════════════════════════════════════════╝
        public static PerformanceMeasures CalculateMG1(
            double lambda, double mu, DistributionParameters serviceParams)
        {
            var pm = new PerformanceMeasures
            {
                ModelUsed   = "M/G/1",
                FormulaUsed = "Pollaczek-Khinchine (P-K):  Lq=(λ²σ²+ρ²)/[2(1-ρ)]   L=ρ+Lq   Wq=Lq/λ   W=Wq+1/μ",
                Lambda      = lambda,
                Mu          = mu,
                Rho         = lambda / mu    // ρ = λ / μ
            };

            // ── Stability condition: ρ = λ/μ must be < 1 ─────────────────
            if (pm.Rho >= 1.0)
            {
                pm.IsStable         = false;
                pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  ≥  1  →  UNSTABLE";
                return pm;
            }

            // ── Stable region: apply P-K formula ──────────────────────────
            pm.IsStable         = true;
            pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  <  1  →  STABLE";

            double sigma2 = serviceParams.GetVariance();   // σ² of service time

            pm.Lq = (lambda * lambda * sigma2 + pm.Rho * pm.Rho) / (2.0 * (1.0 - pm.Rho));
            pm.L  = pm.Rho + pm.Lq;                        // L  = ρ + Lq
            pm.Wq = pm.Lq / lambda;                        // Wq = Lq / λ  (Little's Law)
            pm.W  = pm.Wq + (1.0 / mu);                    // W  = Wq + 1/μ
            pm.P0 = 1.0 - pm.Rho;                          // P₀ = 1 − ρ  (exact for M/G/1)
            return pm;
        }

        // ╔══════════════════════════════════════════════════════════════════╗
        // ║  G/G/1  (Kingman's Heavy-Traffic Approximation)                ║
        // ║  Arrival  = General  (mean 1/λ,  CV = Ca)                      ║
        // ║  Service  = General  (mean 1/μ,  CV = Cs)                      ║
        // ║  Servers  = 1                                                   ║
        // ║  Stability: ρ = λ/μ  <  1                                      ║
        // ║                                                                 ║
        // ║  Kingman VCA:                                                   ║
        // ║    Wq = [ρ / (μ(1−ρ))] × [(Ca² + Cs²)/2]                      ║
        // ║    Lq = λ × Wq                                                  ║
        // ║    W  = Wq + 1/μ                                                ║
        // ║    L  = λ × W                                                   ║
        // ╚══════════════════════════════════════════════════════════════════╝
        public static PerformanceMeasures CalculateGG1(
            double lambda, double mu,
            DistributionParameters arrivalParams,
            DistributionParameters serviceParams)
        {
            var pm = new PerformanceMeasures
            {
                ModelUsed   = "G/G/1",
                FormulaUsed = "Kingman VCA:  Wq=[ρ/(μ(1-ρ))]×[(Ca²+Cs²)/2]   Lq=λWq   W=Wq+1/μ   L=λW",
                Lambda      = lambda,
                Mu          = mu,
                Rho         = lambda / mu    // ρ = λ / μ
            };

            // ── Stability condition: ρ = λ/μ must be < 1 ─────────────────
            if (pm.Rho >= 1.0)
            {
                pm.IsStable         = false;
                pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  ≥  1  →  UNSTABLE";
                return pm;
            }

            // ── Stable region: apply Kingman's approximation ───────────────
            pm.IsStable         = true;
            pm.StabilityMessage = $"ρ = λ/μ = {lambda:F4}/{mu:F4} = {pm.Rho:F4}  <  1  →  STABLE";

            double ca2 = arrivalParams.GetCV() * arrivalParams.GetCV();   // Ca² (inter-arrival CV²)
            double cs2 = serviceParams.GetCV() * serviceParams.GetCV();   // Cs² (service CV²)

            pm.Wq = (pm.Rho / (mu * (1.0 - pm.Rho))) * ((ca2 + cs2) / 2.0);
            pm.Lq = lambda * pm.Wq;                        // Lq = λ × Wq  (Little's Law)
            pm.W  = pm.Wq + (1.0 / mu);                    // W  = Wq + 1/μ
            pm.L  = lambda * pm.W;                         // L  = λ × W   (Little's Law)
            pm.P0 = 1.0 - pm.Rho;                          // approximation for G/G/1
            return pm;
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  Random-variate generators for simulation
    // ─────────────────────────────────────────────────────────────────────────
    public static class RandomGenerators
    {
        public static double Exponential(Random rng, double rate)
            => -Math.Log(1.0 - rng.NextDouble()) / rate;

        public static double Normal(Random rng, double mean, double stdDev)
        {
            double u1 = 1.0 - rng.NextDouble();
            double u2 = 1.0 - rng.NextDouble();
            double z  = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
            return Math.Max(0.0001, mean + stdDev * z);
        }

        public static double Uniform(Random rng, double a, double b)
            => a + (b - a) * rng.NextDouble();

        /// <summary>Gamma(k, θ) via Marsaglia-Tsang method.</summary>
        public static double Gamma(Random rng, double shape, double scale)
        {
            if (shape < 1.0)
                return Gamma(rng, shape + 1.0, scale) * Math.Pow(rng.NextDouble(), 1.0 / shape);

            double d = shape - 1.0 / 3.0;
            double c = 1.0 / Math.Sqrt(9.0 * d);
            while (true)
            {
                double x, v;
                do { x = Normal(rng, 0, 1); v = 1.0 + c * x; } while (v <= 0);
                v = v * v * v;
                double u = rng.NextDouble();
                if (u < 1.0 - 0.0331 * x * x * x * x)
                    return d * v * scale;
                if (Math.Log(u) < 0.5 * x * x + d * (1.0 - v + Math.Log(v)))
                    return d * v * scale;
            }
        }

        public static double Sample(Random rng, DistributionParameters dp) => dp.Type switch
        {
            DistributionType.Normal  => Normal(rng, dp.Mean, dp.StdDev),
            DistributionType.Uniform => Uniform(rng, dp.LowerBound, dp.UpperBound),
            DistributionType.Gamma   => Gamma(rng, dp.Shape, dp.Mean / dp.Shape),
            _                        => Exponential(rng, 1.0 / dp.Mean)
        };
    }
}
