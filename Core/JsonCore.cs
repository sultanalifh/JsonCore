using System.Collections;
using System.Reflection;
using System.Text.Json.Serialization;

static class JsonCore
{
    private static int _ParseIterator = 0;
    public static void Serialize(object Object, string filePath)
    {
        using(StreamWriter writer = new StreamWriter(filePath))
        {   
            RecurseSerialize(writer, Object);
        }
    }

    public static Dictionary<string, object> Parse(string filePath)
    {
        string raw_json = File.ReadAllText(filePath).Trim();

        _ParseIterator = 0;
        
        Dictionary<string, object> result = new Dictionary<string, object>();

        result["data"] = _ReadValue(raw_json);

        return result;
    }

    private static string _ReadKey(string json)
    {

        SkipVoid(json);

        if(json[_ParseIterator] != '"')
        {
            throw new FormatException("Json was not in correct format!");
        }

        _ParseIterator++;

        string result = "";

        for(; json[_ParseIterator] != '"'; _ParseIterator++)
        {
            if(json[_ParseIterator] == '\\')
            {
                _ParseIterator++;

                result += json[_ParseIterator] switch
                {
                    'b' => '\b',
                    'f' => '\f',
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    _ => json[_ParseIterator]
                };
            }
            else
            {
                result += json[_ParseIterator];
            }
        }

        _ParseIterator++;

        SkipVoid(json);

        return result;
    }

    private static object _ReadValue(string json)
    {
        SkipVoid(json);

        char start = json[_ParseIterator];

        object result = null;

        if(start == '{')
        {
            Dictionary<string, object> map = new Dictionary<string, object>();

            _ParseIterator++;

            RecurseObject(map, json);

            result = map;
        }
        else if(start == '[')
        {
            List<object> list = new List<object>();

            _ParseIterator++;

            RecurseList(list, json);

            result = list;
        }
        else if (char.IsDigit(start))
        {
            result = _ReadNumber(json);
        }
        else if(start == '"')
        {
            result =  _ReadKey(json);
        }
        else
        {
            string remain = json.Substring(_ParseIterator, 4);

            _ParseIterator = _ParseIterator + 4;

            result =  remain switch
            {
                "true" => true,
                "false" => false,
                "null" => null,
                _ => throw new FormatException("Json was not in correct format! remain:\n" + remain + " " +(remain[0] - 0))
            };
        }

        SkipVoid(json);

        return result;
    }

    public static double _ReadNumber(string json)
    {
        double result = 0;
        double floating = 0.1;
        double exp = 0;
        bool negative = false;
        bool negativeExp = false;
        bool expFound = false;
        bool onFloat = false;

        if(json[_ParseIterator] == '-')
        {
            negative = true;
            _ParseIterator++;
        }

        while(
            _ParseIterator < json.Length &&
            (char.IsDigit(json[_ParseIterator]) || 
            json[_ParseIterator] == '.' || 
            json[_ParseIterator] == 'e' ||
            json[_ParseIterator] == 'E' || 
            json[_ParseIterator] == '+' ||
            json[_ParseIterator] == '-'
            )
        )
        {
            if(
                char.IsDigit(json[_ParseIterator]) &&
                _ParseIterator - 1 >= 0 && 
                json[_ParseIterator - 1] == '0' &&
                result == 0 && 
                !onFloat &&
                !expFound
            )
            {
                throw new FormatException("Json was not in correct format!");
            }

            if(!char.IsDigit(json[_ParseIterator]) && json[_ParseIterator] != '+' && json[_ParseIterator] != '-' && expFound)
            {
                throw new FormatException("Json was not in correct format!");
            }

            if(json[_ParseIterator] == '+' || json[_ParseIterator] == '-')
            {
                if(
                    _ParseIterator - 1 < 0 || 
                    (
                        json[_ParseIterator - 1] != 'e' && 
                        json[_ParseIterator - 1] != 'E'
                    )
                )
                {
                    throw new FormatException("Json was not in correct format!");
                }

                negativeExp = json[_ParseIterator] == '-';

                _ParseIterator++;
            }
            else if(json[_ParseIterator] == '.')
            {
                if(onFloat || expFound || _ParseIterator - 1 < 0 || !char.IsDigit(json[_ParseIterator - 1]))
                {
                    throw new FormatException("Json was not in correct format!");
                }

                onFloat = true;

                _ParseIterator++;

            }
            else if(json[_ParseIterator] == 'e' || json[_ParseIterator] == 'E')
            {
                if(expFound || _ParseIterator - 1 < 0 || !char.IsDigit(json[_ParseIterator - 1]))
                {
                    throw new FormatException("Json was not in correct format!");
                }

                expFound = true;

                _ParseIterator++;
            }
            else
            {
                if (expFound)
                {
                    exp = exp * 10 + (json[_ParseIterator] - '0');
                }
                else
                {
                    if (onFloat)
                    {
                        result = result + (json[_ParseIterator] - '0') * floating;
                        floating /= 10;
                    }
                    else
                    {
                        result = result * 10 + (json[_ParseIterator] - '0');
                    }
                }

                _ParseIterator++;
            }
        }

        if(!char.IsDigit(json[_ParseIterator - 1]))
        {
            throw new FormatException("Json was not in correct format!");
        }

        if (expFound)
        {
            if(negativeExp) 
            {
                exp *= -1;
            }

            result = result * Math.Pow(10, exp);
        }

        if (negative)
        {
            result *= -1;
        }

        return result;
    }

    private static void _ReadToken(string json)
    {
        SkipVoid(json);

        if(json[_ParseIterator] != ':')
        {
            throw new FormatException("Json was not in correct format!");
        }

        _ParseIterator++;

        SkipVoid(json);
    }

    private static void RecurseObject(Dictionary<string, object> map, string json)
    {
        for (; ;)
        {
            if(json[_ParseIterator] == '}')
            {
                _ParseIterator++;
                
                return;
            }

            string key = _ReadKey(json);

            _ReadToken(json);

            object value = _ReadValue(json);

            map[key] = value;

            if(json[_ParseIterator] == ',') _ParseIterator++;
        }
    }

    private static void RecurseList(List<object> list, string json)
    {
        for (; ;)
        {
            if(json[_ParseIterator] == ']')
            {
                _ParseIterator++;

                return;
            }

            object value = _ReadValue(json);

            list.Add(value);

            if(json[_ParseIterator] == ',') _ParseIterator++;
        }
    }

    private static void SkipVoid(string json)
    {
        while(_ParseIterator < json.Length && (json[_ParseIterator] == ' ' || json[_ParseIterator] == '\r' || json[_ParseIterator] == '\n'))
        {
            _ParseIterator++;
        }
    }

    private static void RecurseSerialize(StreamWriter writer, object? Object)
    {
        if(
            Object is int ||
            Object is long ||
            Object is decimal ||
            Object is double ||
            Object is float
        )
        {
            string num = Object.ToString()!.Replace(',', '.');
            writer.Write(num);
            return;
        }
        else if(Object is bool)
        {
            string boolean = Object.ToString()!.ToLower();
            writer.Write(boolean);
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
                _ => (IEnumerable) Object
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
                bool include = Attribute.IsDefined(field, typeof(JsonIncludeAttribute));

                if(!include) continue;

                string fieldName = field.Name;

                writer.Write(",");

                writer.Write($"\"{fieldName}\":");

                RecurseSerialize(writer, field.GetValue(Object));
            }

            foreach(PropertyInfo property in properties)
            {
                bool include = !Attribute.IsDefined(property, typeof(JsonIgnoreAttribute));

                if(!include || !property.CanRead || property.GetIndexParameters().Length > 0) continue;

                string propertyName = property.Name;

                writer.Write(",");

                writer.Write($"\"{propertyName}\":");

                RecurseSerialize(writer, property.GetValue(Object));
            }

            writer.Write('}');
        }
    }
}