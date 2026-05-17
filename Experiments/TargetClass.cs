class TargetClass
{
    private int _myNumber;
    public int myNumber
    {
        get
        {
            return _myNumber;
        }
        set
        {
            _myNumber = value;
        }
    }

    public string message;

    public List<int> numbers;

    public TargetClass[] targetClass;

    public TargetClass(int number, string message, List<int> arr, TargetClass[] targetClass)
    {
        myNumber = number;
        numbers = arr;
        this.message = message;
        this.targetClass = targetClass;
    }
}