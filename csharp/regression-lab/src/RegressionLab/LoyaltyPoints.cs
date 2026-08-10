namespace RegressionLab;

public class LoyaltyPoints
{
    private readonly List<(DateTime month, int points)> _batches = new();

    public void AddPoints(DateTime month, int points)
    {
        if (points <= 0) return;
        _batches.Add((MonthStart(month), points));
        _batches.Sort((left, right) => left.month.CompareTo(right.month));
    }

    public int Spend(DateTime onMonth, int requested)
    {
        if (requested <= 0) return 0;
        RemoveExpired(onMonth);

        var spent = 0;
        for (var index = 0; index < _batches.Count && spent < requested;)
        {
            var batch = _batches[index];
            var used = Math.Min(batch.points, requested - spent);
            spent += used;
            batch.points -= used;

            if (batch.points == 0)
                _batches.RemoveAt(index);
            else
            {
                _batches[index] = batch;
                index++;
            }
        }

        return spent;
    }

    public int Balance(DateTime onMonth)
    {
        RemoveExpired(onMonth);
        return _batches.Sum(batch => batch.points);
    }

    private void RemoveExpired(DateTime onMonth)
    {
        var current = MonthStart(onMonth);
        _batches.RemoveAll(batch => current >= batch.month.AddMonths(3));
    }

    private static DateTime MonthStart(DateTime date) => new(date.Year, date.Month, 1);
}
