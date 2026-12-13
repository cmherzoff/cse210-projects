class Swimming : BaseActivity
{
    private int _laps;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return (_laps * 50 * 0.62) / 1000;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }
}