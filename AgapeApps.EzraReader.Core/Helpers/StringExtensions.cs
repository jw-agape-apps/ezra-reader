namespace AgapeApps.EzraReader.Core.Helpers;

using System.Reflection;
using System.Text.RegularExpressions;

public static class StringExtensions
{
    public static string ConvertToCamelCase(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;

        var parts = input.Split('_', StringSplitOptions.RemoveEmptyEntries);
        var result = string.Concat(
            Array.ConvertAll(parts, part =>
                CultureInfo.InvariantCulture
                    .TextInfo.ToTitleCase(part.ToLowerInvariant()))
        );

        return result;
    }


    public static string FirstLetterToUpper(this string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        return char.ToUpper(input[0]) + input.Substring(1).ToLower();
    }

    public static string FirstWord(this string input)
    {
        string trimmedSentence = input.Trim();

        return trimmedSentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
    }

    public static int ToInt(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return 0;

        var value = input.Replace(" ", "").Trim();
        if (int.TryParse(value, out var result))
            return result;
        return 0;
    }

    public static List<int> ToIntList(this string input, char delimiter = ',')
    {
        if (string.IsNullOrWhiteSpace(input)) return new();

        return input
            .Split(delimiter)
            .Select(id => int.TryParse(id, out var result) ? result : 0)
            .ToList();
    }

    public static List<float> ToFloatList(this string input, char delimiter = ',')
    {
        if (string.IsNullOrWhiteSpace(input)) return new();

        return input
            .Split(delimiter)
            .Select(id => float.TryParse(id, out var result) ? result : 0)
            .ToList();
    }

    public static List<Guid> ToGuidList(this string input, char delimiter = ',')
    {
        if (string.IsNullOrEmpty(input)) return null;

        return input
            .Split(delimiter)
            .Select(id => Guid.TryParse(id, out var result) ? result : (Guid?)null)
            .Where(result => result.HasValue)
            .Select(result => result.Value)
            .ToList();
    }

    public static Guid ToGuid(this string input)
    {
        if (string.IsNullOrEmpty(input)) return Guid.Empty;

        Guid parsedGuid = Guid.Empty;
        if (Guid.TryParse(input, out var result))
            parsedGuid = result;
        return parsedGuid;
    }

    public static List<T> ToIDList<T>(this string input, char delimiter = ',') where T : struct
    {
        if (string.IsNullOrEmpty(input)) return null;

        List<Guid> idList = input
            .Split(delimiter)
            .Select(id => Guid.TryParse(id, out var result) ? result : (Guid?)null)
            .Where(result => result.HasValue)
            .Select(result => result.Value)
            .ToList();

        // Check if T has a constructor that accepts a Guid
        var constructor = typeof(T).GetConstructor([typeof(Guid)]);
        if (constructor == null)
            throw new InvalidOperationException($"Type {typeof(T).Name} does not have a constructor that takes a Guid.");

        // Create and return a list of T using the constructor with Guid parameter
        return idList.Select(id => (T)constructor.Invoke([id])).ToList();
    }

    public static T ToID<T>(this string input) where T : struct
    {
        if (string.IsNullOrEmpty(input)) return default(T);

        if (!Guid.TryParse(input, out var result))
            throw new FormatException("Input string is not a valid GUID.");

        // Check if T has a constructor that accepts a Guid
        var constructor = typeof(T).GetConstructor([typeof(Guid)]);
        if (constructor == null)
            throw new InvalidOperationException($"Type {typeof(T).Name} does not have a constructor that takes a Guid.");

        // Create and return an instance of T using the constructor with Guid parameter
        return (T)constructor.Invoke([result]);
    }


    public static List<string> ToStringList(this string input, char delimiter = ',')
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(input))
            return result;

        string[] numberStrings = input.Split(delimiter);
        if (numberStrings != null && numberStrings.Length > 0)
            numberStrings.ToList().ForEach(result.Add);
        return result;
    }

    public static T ToObject<T>(this string input) where T : new()
    {
        var property = typeof(T).GetProperty("ID");
        if (property == null || string.IsNullOrEmpty(input))
            return default(T);

        var obj = new T();

        if (Guid.TryParse(input, out Guid result))
        {
            // Check if the property type is a struct with a constructor that takes a Guid
            if (property.PropertyType.GetConstructor([typeof(Guid)]) != null)
            {
                var idInstance = Activator.CreateInstance(property.PropertyType, result);
                property.SetValue(obj, idInstance);
            }
            else if (property.PropertyType == typeof(Guid))
            {
                property.SetValue(obj, result);
            }
        }
        return obj;
    }

    public static List<T> ToObjectList<T>(
        this string input,
        char delimiter = ',') where T : new()
    {
        if (string.IsNullOrEmpty(input)) return [];

        List<Guid> idList = input
            .Split(delimiter)
            .Select(id => Guid.TryParse(id, out var result) ? result : (Guid?)null)
            .Where(result => result.HasValue)
            .Select(result => result.Value)
            .ToList();

        var property = typeof(T).GetProperty("ID");
        if (property == null) return [];

        return idList.Select(id =>
        {
            var obj = new T();

            // Check if the ID property type has a constructor that accepts a Guid
            if (property.PropertyType.GetConstructor([typeof(Guid)]) != null)
            {
                var idInstance = Activator.CreateInstance(property.PropertyType, id);
                property.SetValue(obj, idInstance);
            }
            else if (property.PropertyType == typeof(Guid))
            {
                property.SetValue(obj, id);
            }

            return obj;
        }).ToList();
    }

    public static bool IsNumeric(this string input)
    {
        return Regex.IsMatch(input, @"^\d+$");
    }

    public static string CleanCacheKey(this string uri) =>
        Regex.Replace((new Regex("[\\~#%&*{}/:<>?|\"-]")).Replace(uri, " "), @"\s+", "_");
}
