namespace Gestalt.JsonCore;

using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

public static class JsonCore
{
    private static int _ParseIterator = 0;
    public static void Serialize(object Object, string filePath, bool beautify = false)
    {
        using(StreamWriter writer = new StreamWriter(filePath))
        {   
            RecurseSerialize(writer, Object, beautify);
        }
    }

    public static Dictionary<string, object> Parse(string filePath)
    {
        string raw_json = File.ReadAllText(filePath).Trim();

        _ParseIterator = 0;
        
        Dictionary<string, object> result = new Dictionary<string, object>();

        result["data"] = _ReadValue(raw_json);

        _SkipVoid(raw_json);

        if(_ParseIterator < raw_json.Length)
        {
            throw new FormatException("Json was not in correct format!");
        }

        return result;
    }

    private static string _ReadString(string json)
    {

        _SkipVoid(json);

        if(json[_ParseIterator] != '"')
        {
            throw new FormatException("Json was not in correct format!");
        }

        _ParseIterator++;

        StringBuilder result = new StringBuilder();

        for(; json[_ParseIterator] != '"'; _ParseIterator++)
        {
            if(json[_ParseIterator] == '\\')
            {
                _ParseIterator++;

                result.Append(json[_ParseIterator] switch
                {
                    'b' => '\b',
                    'f' => '\f',
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    _ => json[_ParseIterator]
                });
            }
            else
            {
                result.Append(json[_ParseIterator]);
            }
        }

        _ParseIterator++;

        _SkipVoid(json);

        return result.ToString();
    }

    private static object _ReadValue(string json)
    {
        _SkipVoid(json);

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
        else if (start == '-' || char.IsDigit(start))
        {
            result = _ReadNumber(json);
        }
        else if(start == '"')
        {
            result =  _ReadString(json);
        }
        else
        {
            string remain = json.Substring(_ParseIterator, 4);

            if(remain == "true" || remain == "null")
            {
                result = remain switch
                {
                    "true" => true,
                    "null" => null
                };

                _ParseIterator = _ParseIterator + 4;
            }
            else
            {
                remain = json.Substring(_ParseIterator, 5);

                result = remain switch
                {
                    "false" => false,
                    _ => throw new FormatException("Json was not in correct format!")
                };

                _ParseIterator = _ParseIterator + 5;
            }
        }

        _SkipVoid(json);

        return result;
    }

    private static double _ReadNumber(string json)
    {
        int firstDigit = -1;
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
                firstDigit == 0 &&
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
                if(firstDigit == -1)
                {
                    firstDigit = json[_ParseIterator] - '0';
                }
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
        _SkipVoid(json);

        if(json[_ParseIterator] != ':')
        {
            throw new FormatException("Json was not in correct format!");
        }

        _ParseIterator++;

        _SkipVoid(json);
    }

    private static void RecurseObject(Dictionary<string, object> map, string json)
    {
        _SkipVoid(json);

        if(json[_ParseIterator] == '}')
        {
            _ParseIterator++;

            return;
        }

        bool hasData = true;

        for (; ;)
        {
            if(json[_ParseIterator] == '}')
            {
                if (hasData)
                {
                    throw new FormatException("Json was not in correct format!");
                }

                _ParseIterator++;
                
                return;
            }

            if (!hasData)
            {
                throw new FormatException("Json was not in correct format!");
            }

            string key = _ReadString(json);

            _ReadToken(json);

            object value = _ReadValue(json);

            map[key] = value;

            hasData = false;

            if(json[_ParseIterator] == ',') 
            {
                hasData = true;

                _ParseIterator++;
            }
        }
    }

    private static void RecurseList(List<object> list, string json)
    {
        _SkipVoid(json);

        if(json[_ParseIterator] == ']')
        {
            _ParseIterator++;

            return;
        }

        bool hasData = true;

        for (; ;)
        {
            if(json[_ParseIterator] == ']')
            {
                if (hasData)
                {
                    throw new FormatException("Json was not in correct format!");
                }

                _ParseIterator++;

                return;
            }

            if (!hasData)
            {
                throw new FormatException("Json was not in correct format!");
            }

            object value = _ReadValue(json);

            list.Add(value);

            hasData = false;

            if(json[_ParseIterator] == ',') 
            {
                hasData = true;

                _ParseIterator++;
            }
        }
    }

    private static void _SkipVoid(string json)
    {
        while(
            _ParseIterator < json.Length && 
            (
                json[_ParseIterator] == ' ' || 
                json[_ParseIterator] == '\r' ||
                json[_ParseIterator] == '\n' ||
                json[_ParseIterator] == '\t'
            )
        )
        {
            _ParseIterator++;
        }
    }

    private static void RecurseSerialize(StreamWriter writer, object? Object, bool beautify, string tabs = "")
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

            if (beautify)
            {
                writer.Write("\n\t" + tabs);
            }

            var array = Object switch
            {
                Array => (Array) Object,
                _ => (IEnumerable) Object
            };

            int iterations = 0;

            foreach(object child in array)
            {
                if(iterations > 0)
                {
                    writer.Write(',');

                    if (beautify)
                    {
                        writer.Write("\n\t" + tabs);
                    }
                }

                RecurseSerialize(writer, child, beautify, tabs + '\t');

                iterations++;
            }

            if (beautify)
            {
                writer.Write("\n" + tabs);
            }

            writer.Write("]");
        }
        else
        {
            writer.Write('{');

            if (beautify)
            {
                writer.Write("\n\t" + tabs);
            }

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

                if (beautify)
                {
                    writer.Write("\n\t" + tabs);
                }

                writer.Write($"\"{fieldName}\":");

                RecurseSerialize(writer, field.GetValue(Object), beautify, tabs + "\t");
            }

            foreach(PropertyInfo property in properties)
            {
                bool include = !Attribute.IsDefined(property, typeof(JsonIgnoreAttribute));

                if(!include || !property.CanRead || property.GetIndexParameters().Length > 0) continue;

                string propertyName = property.Name;

                writer.Write(",");

                if (beautify)
                {
                    writer.Write("\n\t" + tabs);
                }

                writer.Write($"\"{propertyName}\":");

                RecurseSerialize(writer, property.GetValue(Object), beautify, tabs + "\t");
            }

            if (beautify)
            {
                writer.Write("\n" + tabs);
            }

            writer.Write('}');
        }
    }
}