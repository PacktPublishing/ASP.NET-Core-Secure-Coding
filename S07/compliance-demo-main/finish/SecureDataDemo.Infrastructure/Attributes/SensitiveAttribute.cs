namespace SecureDataDemo.Infrastructure.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class SensitiveAttribute : Attribute
{
    public DataClassification DataClassification { get; init; } = DataClassification.Sensitive;

    public DataProtectionMode ProtectionMode { get; init; } = DataProtectionMode.Crypto;


    public string? Comment { get; init; }



    public SensitiveAttribute()
    {
    }

    public SensitiveAttribute(DataClassification classification)
    {
        DataClassification = classification;
    }
}

public enum DataClassification
{
    Operational,
    Sensitive,
    HighlySensitive
}

public enum DataProtectionMode
{
    Crypto,
    DataProtection
}