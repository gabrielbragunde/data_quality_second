using DataQuality.Core.Entities;
using DataQuality.Core.ValueObjects;
using MathNet.Numerics.LinearAlgebra;
using DataQuality.Core.Interfaces;

namespace DataQuality.Infrastructure.Services;

public class MahalanobisCalculator : IMahalanobisCalculator
{
    public MahalanobisDistance CalculateDistance(FixedIncomePosition position, List<HistoricalPosition> historical)
    {
        if (historical.Count < 2)
        {
            return new MahalanobisDistance
            {
                OverallDistance = 0,
                CurvePriceDistance = 0,
                MarketPriceDistance = 0,
                CurveInterestRateDistance = 0,
                MarketInterestRateDistance = 0
            };
        }

        // Extract feature vectors: [CurvePrice, MarketPrice, CurveRate, MarketRate]
        var historicalVectors = historical.Select(h => new[]
        {
            (double)h.CurvePrice,
            //(double)h.MarketPrice,
            //(double)h.CurveInterestRate,
            //(double)h.MarketInterestRate
        }).ToList();

        var positionVector = new[]
        {
            (double)position.CurvePrice,
            //(double)position.MarketPrice,
            //(double)position.CurveInterestRate,
            //(double)position.MarketInterestRate
        };

        // Calculate mean vector
        var mean = new double[1];
        for (int i = 0; i < 1; i++)
        {
            mean[i] = historicalVectors.Average(v => v[i]);
        }

        // Calculate covariance matrix
        var dataMatrix = Matrix<double>.Build.DenseOfRowArrays(historicalVectors);
        var meanVector = Vector<double>.Build.Dense(mean);
        
        // Center data by subtracting mean from each row
        var centeredData = dataMatrix.Clone();
        for (int i = 0; i < centeredData.RowCount; i++)
        {
            centeredData.SetRow(i, centeredData.Row(i) - meanVector);
        }
        
        var covarianceMatrix = (centeredData.TransposeThisAndMultiply(centeredData)) / (historical.Count - 1);


        // Calculate Mahalanobis distance
        var diff = Vector<double>.Build.Dense(positionVector) - meanVector;
        
        double overallDistance;
        try
        {
            var covInverse = covarianceMatrix.Inverse();
            var mahalanobisSquared = diff.ToRowMatrix() * covInverse * diff.ToColumnMatrix();
            overallDistance = Math.Sqrt(mahalanobisSquared[0, 0]);
        }
        catch
        {
            // If covariance matrix is singular, use simplified distance
            overallDistance = diff.L2Norm();
        }

        // Calculate individual component distances (simplified)
        var componentDistances = new double[1];
        for (int i = 0; i < 1; i++)
        {
            var variance = historicalVectors.Select(v => v[i]).Var();
            componentDistances[i] = variance > 0 ? Math.Abs(positionVector[i] - mean[i]) / Math.Sqrt(variance) : 0;
        }

        return new MahalanobisDistance
        {
            OverallDistance = overallDistance,
            CurvePriceDistance = componentDistances[0]
            //MarketPriceDistance = componentDistances[1],
            //CurveInterestRateDistance = componentDistances[2],
            //MarketInterestRateDistance = componentDistances[3]
        };
    }
}

public static class EnumerableExtensions
{
    public static double Var(this IEnumerable<double> source)
    {
        var values = source.ToList();
        if (values.Count < 2) return 0;
        
        var avg = values.Average();
        return values.Sum(v => Math.Pow(v - avg, 2)) / (values.Count - 1);
    }
}
