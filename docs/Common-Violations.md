# Common YAGNI Violations and Solutions

## 1. Premature Abstraction

### Violation
Creating abstractions before they're needed.

```csharp
// Creating interface with single implementation
public interface IEmailService { }
public class EmailService : IEmailService { }
```

### Solution
```csharp
// Start with concrete class
public class EmailService { }

// Add interface later when you have multiple implementations
```

### When to Abstract
- When you have 2+ implementations
- When you need to support testing with mocks
- When abstraction is required by framework/architecture

---

## 2. Speculative Configuration

### Violation
Adding configuration options for features that don't exist yet.

```csharp
public class AppSettings
{
    public string DatabaseType { get; set; } // SQL, NoSQL, XML, JSON
    public string CacheProvider { get; set; } // Redis, Memcached, None
    public string LogLevel { get; set; } // Debug, Info, Warn, Error
    public bool EnableFeatureX { get; set; } // Future feature
    public bool EnableFeatureY { get; set; } // Future feature
}
```

### Solution
```csharp
public class AppSettings
{
    public string ConnectionString { get; set; } // Only what's needed
}
```

---

## 3. Unused Design Patterns

### Violation
Implementing design patterns without concrete need.

```csharp
// Strategy pattern when you only have one strategy
public interface IPaymentStrategy { }
public class CreditCardStrategy : IPaymentStrategy { }

public class PaymentProcessor
{
    private IPaymentStrategy _strategy;

    public PaymentProcessor(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
}
```

### Solution
```csharp
// Direct implementation
public class PaymentProcessor
{
    public void ProcessCreditCard(CreditCardInfo cardInfo)
    {
        // Direct implementation
    }
}
```

---

## 4. Feature Flags for Everything

### Violation
Adding feature flags for features that don't exist.

```csharp
public class FeatureFlags
{
    public bool EnableNewUI { get; set; }
    public bool EnableDarkMode { get; set; }
    public bool EnableBetaFeature1 { get; set; }
    public bool EnableBetaFeature2 { get; set; }
    public bool EnableExperimentalX { get; set; }
}
```

### Solution
```csharp
// Only add flags when features actually exist
public class FeatureFlags
{
    public bool EnableNewUI { get; set; } // This feature exists
}
```

---

## 5. Comprehensive Error Handling

### Violation
Handling errors that have never occurred.

```csharp
public async Task ProcessOrderAsync(Order order)
{
    try
    {
        await SaveOrderAsync(order);
    }
    catch (NetworkException ex)
    {
        await RetryWithExponentialBackoff();
    }
    catch (DatabaseTimeoutException ex)
    {
        await SwitchToBackupDatabase();
    }
    catch (OutOfMemoryException ex)
    {
        await TriggerGarbageCollection();
    }
    catch (Exception ex)
    {
        await LogAndNotifyAdmin();
    }
}
```

### Solution
```csharp
public async Task ProcessOrderAsync(Order order)
{
    // Simple error handling for now
    await SaveOrderAsync(order);

    // Add specific handling when you encounter specific errors
}
```

---

## 6. Multiple Output Formats

### Violation
Supporting formats nobody uses.

```csharp
public interface IReportFormatter
{
    byte[] Format(ReportData data);
}

public class PdfFormatter : IReportFormatter { }
public class ExcelFormatter : IReportFormatter { }
public class CsvFormatter : IReportFormatter { }
public class XmlFormatter : IReportFormatter { }
public class JsonFormatter : IReportFormatter { }
```

### Solution
```csharp
// Only implement what's actually needed
public class PdfReportGenerator
{
    public byte[] GeneratePdf(ReportData data)
    {
        // PDF generation only
    }
}
```

---

## 7. Extensive Logging

### Violation
Logging everything "just in case."

```csharp
public void ProcessUser(User user)
{
    _logger.LogDebug("Entering ProcessUser");
    _logger.LogDebug($"User ID: {user.Id}");
    _logger.LogDebug($"User Name: {user.Name}");
    _logger.LogInfo("Validating user");

    if (!IsValid(user))
    {
        _logger.LogWarning("User validation failed");
        _logger.LogDebug($"Validation errors: {GetErrors()}");
        return;
    }

    _logger.LogInfo("User validated successfully");
    _logger.LogDebug("Saving user to database");

    Save(user);

    _logger.LogInfo("User saved successfully");
    _logger.LogDebug("Exiting ProcessUser");
}
```

### Solution
```csharp
public void ProcessUser(User user)
{
    if (!IsValid(user))
    {
        _logger.LogWarning($"User validation failed: {user.Id}");
        return;
    }

    Save(user);

    // Add more logging only when debugging reveals where you need visibility
}
```

---

## 8. Generic Utility Classes

### Violation
Creating utility methods that might be useful someday.

```csharp
public static class StringUtilities
{
    public static string Reverse(string input) { }
    public static string RemoveWhitespace(string input) { }
    public static string ToTitleCase(string input) { }
    public static string RemoveVowels(string input) { }
    public static string ToLeetSpeak(string input) { }
    public static string ToPigLatin(string input) { }
}
```

### Solution
```csharp
public static class StringUtilities
{
    // Only add methods when you have actual use cases
    public static string RemoveWhitespace(string input)
    {
        return input.Replace(" ", "");
    }
}
```

---

## How to Avoid These Violations

1. **Ask "Do I need this right now?"**
2. **Wait for the second use case before abstracting**
3. **Add features when requested, not anticipated**
4. **Keep complexity low until complexity is justified**
5. **Review code for unused features regularly**
6. **Challenge speculative requirements**

Remember: Simple code is easier to extend than complex code is to simplify.
