using TaskTracker.Core.Exceptions;

namespace TaskTracker.Core.Models;

/// <summary>Validation checks shared by the model classes.</summary>
internal static class Guard
{
    /// <summary>Returns the text without outer spaces, or throws if it is empty.</summary>
    public static string RequiredText(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{fieldName} cannot be empty.");
        }

        return value.Trim();
    }

    /// <summary>Returns the ID, or throws if it is not above zero.</summary>
    public static int PositiveId(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new ValidationException($"{fieldName} must be greater than zero.");
        }

        return value;
    }

    /// <summary>Returns the enum value, or throws if it is not one of the named options.</summary>
    public static TEnum DefinedOption<TEnum>(TEnum value, string fieldName) where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ValidationException($"{fieldName} is not a valid option.");
        }

        return value;
    }
}
