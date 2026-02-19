using System;
using System.Collections.Generic;
using System.Text;

namespace SecureDataDemo.Infrastructure.Helpers;

public static class SensitiveDataMaskingHelper
{
    public static string MaskSensitiveData(string input)
    {
        if (string.IsNullOrEmpty(input) )
        {
            return input; 
        }
        
        var masked = new string('*', input.Length - 4) + input[^4..];
        return masked;
    }
}
