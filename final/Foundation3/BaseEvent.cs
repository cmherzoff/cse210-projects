class BaseEvent
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public BaseEvent(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return $"{_title} | {_date} | {_time} | {_address.GetAddress()}";
    }

    public string GetFullDetails()
    {
        return $"{GetStandardDetails()} | {_description}";




    }

    public string GetShortDescription()
    {
        
    }
}