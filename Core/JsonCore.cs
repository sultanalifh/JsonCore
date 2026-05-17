using System.Collections;
using System.Reflection;

static class JsonCore
{
    public static void Serialize(object Object, string fileName)
    {
        using(StreamWriter writer = new StreamWriter(fileName))
        {   
            RecurseSerialize(writer, Object);
        }
    }

    private static void RecurseSerialize(StreamWriter writer, object? Object)
    {
        if(
            Object is int ||
            Object is long ||
            Object is decimal ||
            Object is double ||
            Object is float ||
            Object is bool
        )
        {
            writer.Write(Object);
            return;
        }
        else if(Object is string)
        {
            writer.Write($"\"{Object}\"");
            return;
        }
        else if(Object is null)
        {
            writer.Write("null");
            return;
        }

        if(
            Object is Array ||
            Object is IEnumerable
        )
        {
            writer.Write("[");

            var array = Object switch
            {
                Array => (Array) Object,
                IEnumerable => (IEnumerable) Object
            };

            int iterations = 0;

            foreach(object child in array)
            {
                if(iterations > 0) writer.Write(',');

                RecurseSerialize(writer, child);

                iterations++;
            }

            writer.Write("]");
        }
        else
        {
            writer.Write('{');

            Type type = Object.GetType();

            string typeName = type.Name;

            writer.Write($"\"type\":\"{typeName}\"");

            FieldInfo[] fields = type.GetFields();
            PropertyInfo[] properties = type.GetProperties();

            foreach(FieldInfo field in fields)
            {
                if(field.IsPrivate) continue;

                string fieldName = field.Name;

                writer.Write(",");

                writer.Write($"\"{fieldName}\":");

                RecurseSerialize(writer, field.GetValue(Object));
            }

            foreach(PropertyInfo property in properties)
            {
                string propertyName = property.Name;

                writer.Write(",");

                writer.Write($"\"{propertyName}\":");

                RecurseSerialize(writer, property.GetValue(Object));
            }

            writer.Write('}');
        }
    }
}