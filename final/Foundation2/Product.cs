class Product
{
    private string _productName;
    private int _productID;
    private double _unitPrice;
    private int _quantity;

    public Product(string name, int ID, double price, int quantity)
    {
        _productName = name;
        _productID = ID;
        _unitPrice = price;
        _quantity = quantity;
    }

    public double GetTotalCost()
    {
        return _unitPrice * _quantity;
    }

    public string GetName()
    {
        return _productName;
    }

    public int GetProductID()
    {
        return _productID;
    }
}