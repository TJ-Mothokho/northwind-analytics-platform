using NorthWind.ML.Training.Data;
using NorthWind.ML.Training.Evaluation;

var tests = new (string Name, Action Run)[]
{
    ("MAE, RMSE, and WAPE", MetricsAreCalculated),
    ("Zero actual values", ZeroActualsAreHandled),
    ("Naive and seasonal naive forecasts", BaselinesAreCalculated),
    ("Chronological holdout split", HoldoutSplitIsChronological),
    ("Rolling-origin boundaries", RollingOriginsRespectHistoryAndHorizon),
    ("Confidence interval coverage", IntervalCoverageIsCalculated),
    ("Invalid evaluation inputs", InvalidInputsAreRejected)
};

var failures = 0;
foreach (var (name, run) in tests)
{
    try
    {
        run();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {name}: {exception.Message}");
    }
}

Console.WriteLine($"{tests.Length - failures}/{tests.Length} tests passed.");
return failures == 0 ? 0 : 1;

static void MetricsAreCalculated()
{
    var metrics = ForecastEvaluator.CalculateMetrics(
        [100, 200],
        [90, 240]);

    AssertEqual(2, metrics.ObservationCount);
    AssertNear(25, metrics.Mae);
    AssertNear(Math.Sqrt(850), metrics.Rmse);
    AssertNear(50d / 300 * 100, metrics.WapePercentage!.Value);
}

static void ZeroActualsAreHandled()
{
    var metrics = ForecastEvaluator.CalculateMetrics(
        [0, 100],
        [10, 90]);

    AssertNear(10, metrics.Mae);
    AssertNear(20, metrics.WapePercentage!.Value);

    var zeroDenominatorMetrics = ForecastEvaluator.CalculateMetrics(
        [0, 0],
        [3, 0]);

    AssertEqual<double?>(null, zeroDenominatorMetrics.WapePercentage);
}

static void BaselinesAreCalculated()
{
    var training = CreateRecords(52);
    var naive = ForecastEvaluator.CreateNaiveForecast(training, 3);

    AssertSequenceEqual(
        [(double)training[^1].WeeklyRevenue,
         (double)training[^1].WeeklyRevenue,
         (double)training[^1].WeeklyRevenue],
        naive);

    var available = ForecastEvaluator.TryCreateSeasonalNaiveForecast(
        training,
        8,
        out var seasonal,
        out var reason);

    AssertTrue(available, reason ?? "Seasonal naive unexpectedly unavailable.");
    AssertSequenceEqual(
        training.Take(8).Select(record => (double)record.WeeklyRevenue).ToArray(),
        seasonal);

    var insufficientHistory = ForecastEvaluator.TryCreateSeasonalNaiveForecast(
        training.Take(51).ToArray(),
        8,
        out var unavailablePredictions,
        out var unavailableReason);

    AssertTrue(!insufficientHistory, "Seasonal naive must require a prior-year value.");
    AssertEqual(0, unavailablePredictions.Length);
    AssertTrue(!string.IsNullOrWhiteSpace(unavailableReason), "An explanation is required.");
}

static void HoldoutSplitIsChronological()
{
    var records = CreateRecords(40);
    var split = ForecastEvaluator.SplitChronologically(records, 8, 24);

    AssertEqual(32, split.TrainingRecords.Count);
    AssertEqual(8, split.TestRecords.Count);
    AssertEqual(records[31].WeekStartDate, split.TrainingRecords[^1].WeekStartDate);
    AssertEqual(records[32].WeekStartDate, split.TestRecords[0].WeekStartDate);
    AssertEqual(records[^1].WeekStartDate, split.TestRecords[^1].WeekStartDate);
}

static void RollingOriginsRespectHistoryAndHorizon()
{
    var origins = ForecastEvaluator.GetRollingOrigins(40, 24, 8);

    AssertSequenceEqual([24, 32], origins);
    AssertSequenceEqual(
        [24],
        ForecastEvaluator.GetRollingOrigins(39, 24, 8));
    AssertEqual(
        0,
        ForecastEvaluator.GetRollingOrigins(31, 24, 8).Count);
}

static void IntervalCoverageIsCalculated()
{
    var coverage = ForecastEvaluator.CalculateIntervalCoverage(
        [10, 20, 30],
        [9, 20, 31],
        [11, 21, 32]);

    AssertEqual(2, coverage.CoveredCount);
    AssertEqual(3, coverage.ObservationCount);
    AssertNear(200d / 3, coverage.CoveragePercentage);
    AssertNear(4d / 3, coverage.MeanIntervalWidth);
}

static void InvalidInputsAreRejected()
{
    AssertThrows<ArgumentException>(() =>
        ForecastEvaluator.CalculateMetrics([], []));
    AssertThrows<ArgumentException>(() =>
        ForecastEvaluator.CalculateMetrics([1], [1, 2]));
    AssertThrows<ArgumentException>(() =>
        ForecastEvaluator.CalculateMetrics([double.NaN], [1]));
    AssertThrows<ArgumentException>(() =>
        ForecastEvaluator.CalculateIntervalCoverage([1], [2], [1]));
    AssertThrows<ArgumentException>(() =>
        ForecastEvaluator.SplitChronologically(CreateRecords(31), 8, 24));
    AssertThrows<ArgumentException>(() =>
        WeeklySalesDataValidator.Validate([]));

    var nonChronological = CreateRecords(3);
    nonChronological[2].WeekStartDate = nonChronological[1].WeekStartDate.AddDays(14);
    AssertThrows<ArgumentException>(() =>
        WeeklySalesDataValidator.Validate(nonChronological));
}

static List<WeeklySalesRecord> CreateRecords(int count)
{
    var firstMonday = new DateTime(2024, 1, 1);
    return Enumerable.Range(0, count)
        .Select(index => new WeeklySalesRecord
        {
            WeekStartDate = firstMonday.AddDays(7 * index),
            WeeklyRevenue = 100 + index * 10,
            TotalOrders = 1
        })
        .ToList();
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException(
            $"Expected '{expected}', got '{actual}'.");
    }
}

static void AssertNear(double expected, double actual)
{
    if (Math.Abs(expected - actual) > 0.000001)
    {
        throw new InvalidOperationException(
            $"Expected {expected}, got {actual}.");
    }
}

static void AssertSequenceEqual<T>(
    IReadOnlyList<T> expected,
    IReadOnlyList<T> actual)
{
    AssertEqual(expected.Count, actual.Count);
    for (var index = 0; index < expected.Count; index++)
    {
        AssertEqual(expected[index], actual[index]);
    }
}

static void AssertThrows<TException>(Action action)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException(
        $"Expected {typeof(TException).Name} to be thrown.");
}
