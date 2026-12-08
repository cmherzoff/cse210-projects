class Address
{
    private string _fullAddress;

    public Address(string fullAddress)
    {
        _fullAddress = fullAddress;
    }

    public string GetAddress()
    {
        return _fullAddress;
    }
}