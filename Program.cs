class Prog
{
    static void Main()
    {
        TargetClass parent = new TargetClass(21, "Hello World", [1,2,5,2], null);

        TargetClass children = new TargetClass(67, "Suck", [1,2,2,2,22], null);

        TargetClass abogoba = new TargetClass(242, "qwrqwr", [2,12,34,1,2], null);

        parent.targetClass = [children, abogoba];

        JsonCore.Serialize(parent, "parent.model");

        List<int> tr = new() {1,2};
    }
}