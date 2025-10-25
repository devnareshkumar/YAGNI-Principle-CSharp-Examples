# IoT Device Configuration Example

## Scenario
You need to manage configuration settings for IoT devices. Currently, configurations are stored in local JSON files.

## Without YAGNI ❌
The `WithoutYAGNI` folder contains a complex configuration system with multiple storage strategies (File, Cloud, Database) even though only file storage is needed.

**Problems:**
- Multiple unused strategies (CloudConfigStrategy, DatabaseConfigStrategy)
- Complex caching mechanism not needed
- Validation infrastructure that's unnecessary
- Retry logic for scenarios that don't exist
- Extensive logging for simple operations
- 5 separate files with complex dependencies

## With YAGNI ✅
The `WithYAGNI` folder contains a simple file-based configuration manager that handles the current requirement.

**Benefits:**
- Direct file I/O implementation
- Only 20 lines of code in a single file
- No unnecessary abstractions
- Easy to test and maintain
- Clear and straightforward logic

## Key Takeaway
The complex version anticipates cloud storage, database storage, caching, validation, and retry logic—all features that aren't currently needed. 

If cloud storage becomes necessary later:
- You'll understand the actual cloud requirements
- You can design appropriate abstractions
- You won't have wasted time on unused database code
- The simple code is easy to refactor

**Remember:** Build for today's requirements. Refactor when tomorrow's requirements arrive.
