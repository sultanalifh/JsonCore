using System.Text.Json.Serialization;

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

    [JsonInclude]
    public string message;

    [JsonInclude]
    public double mydouble;

    [JsonInclude]
    public bool mybool;

    [JsonInclude]
    public List<int> numbers;

    [JsonInclude]
    public TargetClass[] targetClass;


    public TargetClass(int number, string message, List<int> arr, double mydb, bool myb, TargetClass[] targetClass)
    {
        myNumber = number;
        numbers = arr;
        mydouble = mydb;
        mybool = myb;
        this.message = message;
        this.targetClass = targetClass;
    }
}