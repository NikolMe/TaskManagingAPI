using System.ComponentModel.DataAnnotations;

namespace WebApi.DTO.Attributes;

public class StringCollectionValidation : ValidationAttribute
{
    public int MaxArrayLength { get; }
    public int MaxStringLength { get; }

    public int MinStringLength { get; }

    public StringCollectionValidation(int maxArrayLength, int maxStringLength, int minStringLength)
    {
        MaxArrayLength = maxArrayLength;
        MaxStringLength = maxStringLength;
        MinStringLength = minStringLength;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IEnumerable<string> collection)
            return ValidationResult.Success;

        var stringList = collection.ToList();

        if (stringList.Count > MaxArrayLength)
            return new ValidationResult($"Maximum array length is {MaxArrayLength}.");

        for (var i = 0; i < stringList.Count; i++)
        {
            var task = stringList[i];

            if (string.IsNullOrEmpty(task))
                return new ValidationResult($"Element at index {i} must not be null or empty.");

            if (task.Length < MinStringLength || task.Length > MaxStringLength)
                return new ValidationResult(
                    $"Element at index {i} must be between {MinStringLength} and {MaxStringLength} characters long (actual: {task.Length}).");
        }

        return ValidationResult.Success;
    }
}