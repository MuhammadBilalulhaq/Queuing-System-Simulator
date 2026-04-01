# Queueing System Analyzer

A Windows Forms desktop application built in **C# (.NET 10)** that analyzes single-server queueing models using analytical formulas and Monte Carlo simulation.

---

## Features

- **Three Queue Models:** M/M/1, M/G/1, G/G/1
- **Mean-wise input:** Enter arrival rate (λ) and mean service time (1/μ) directly
- **Three service/arrival distributions** for M/G/1 and G/G/1:
  - Normal Distribution
  - Uniform Distribution
  - Gamma Distribution
- **Performance Measures** calculated instantly:
  - Traffic Intensity (ρ)
  - Probability of empty system (P₀)
  - Average customers in queue (Lq)
  - Average customers in system (L)
  - Average waiting time in queue (Wq)
  - Average time in system (W)
- **Stability Check:** Warns if ρ ≥ 1 (unstable queue)
- **Simulator Tab:** Discrete-event Monte Carlo simulation with event log

---

## Screenshots

| Queuing System Tab | Simulator Tab |
|---|---|
| Enter model & parameters | Run Monte Carlo simulation |

---

## Queue Models & Formulas

### M/M/1
- Poisson arrivals, Exponential service, 1 server
- Uses **exact Erlang closed-form formulas**
- `Lq = ρ² / (1 − ρ)`

### M/G/1
- Poisson arrivals, General service distribution, 1 server
- Uses **Pollaczek–Khinchine (P-K) Mean Value Formula**
- `Lq = (λ²σ² + ρ²) / [2(1 − ρ)]`

### G/G/1
- General arrivals, General service, 1 server
- Uses **Kingman's VCA (Heavy-Traffic Approximation)**
- `Wq ≈ [ρ / (μ(1−ρ))] × [(Ca² + Cs²) / 2]`

### Stability Condition
> If **ρ = λ/μ ≥ 1**, the queue is **unstable** — the server cannot keep up with arrivals.

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10)
- Windows OS (Windows Forms)
- Visual Studio 2022 **or** any terminal with `dotnet` CLI

### Run with Visual Studio
1. Open `QueueingSystem.csproj` in Visual Studio 2022
2. Press **F5** to build and run

### Run with CLI
```bash
cd QueueingSystem
dotnet run
```

---

## Project Structure

```
QueueingSystem/
├── QueueingSystem.csproj   # Project configuration (.NET 8 WinForms)
├── Program.cs              # Entry point
├── MainForm.cs             # Full UI — both tabs built programmatically
├── QueuingModels.cs        # All math: formulas, distributions, RNG
└── README.md               # This file
```

---

## How to Use

### Queuing System Tab
1. Select a queue model: **M/M/1**, **M/G/1**, or **G/G/1**
2. Enter **Mean Arrival Rate (λ)** and **Mean Service Time (1/μ)**
3. For M/G/1 / G/G/1 — select a distribution and enter its parameters:
   - **Normal:** enter Std Deviation (σ)
   - **Uniform:** enter Lower (a) and Upper (b) bounds
   - **Gamma:** enter Shape parameter (k)
4. Click **▶ Calculate Performance Measures**

### Simulator Tab
1. Set the number of customers to simulate (10 – 100,000)
2. Optionally set a random seed for reproducibility
3. Click **▶ Run Simulation**
4. View the event log and compare simulated vs theoretical values

---

## Distribution Parameter Notes

| Distribution | Parameters | Mean | Variance |
|---|---|---|---|
| Normal | Mean, σ | μ | σ² |
| Uniform | a, b | (a+b)/2 | (b−a)²/12 |
| Gamma | Mean, k (shape) | k·θ | Mean²/k |

---

## Built With
- C# / .NET 10
- Windows Forms (WinForms)
- No external NuGet packages required

---

## Author
Built as a university project for Operations Research / Simulation course.
