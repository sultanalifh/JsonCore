using System.Reflection;

class Prog
{
    public int _number = 12;
    public int number
    {
        get
        {
            return _number;
        }
    }
    static void Main()
    {
        TargetClass parent = new TargetClass(21, "Hello World", [1,2,321], 19.2, false, null);

        TargetClass children = new TargetClass(67, "Suck", [1,2,2,2,22], 13, true, null);

        TargetClass abogoba = new TargetClass(242, "qwrqwr", [2,12,34,1,2], 1e-3, false, null);

        parent.targetClass = [children, abogoba];

        // JsonCore.Serialize(parent, "parent.model");

        Dictionary<string, object> json = JsonCore.Parse("parent.model");

    }
}