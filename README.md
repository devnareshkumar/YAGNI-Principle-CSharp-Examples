# YAGNI Principle - C# Examples

## Overview
This repository demonstrates the **YAGNI (You Aren't Gonna Need It)** principle through practical C# examples. Each example shows the contrast between code that violates YAGNI and code that follows it.

## What is YAGNI?
YAGNI stands for "You Aren't Gonna Need It" - a principle that states you should not add functionality until it is actually needed. It encourages developers to:
- Focus on current requirements
- Avoid speculative development
- Keep code simple and maintainable
- Reduce unnecessary complexity

## Repository Structure

### Examples
1. **Email Notification Service** - Simple email notification implementation
2. **IoT Device Configuration** - Managing sensor configurations
3. **Customer Order Processing** - E-commerce order handling
4. **User Authentication** - User login system

Each example folder contains:
- `WithoutYAGNI/` - Code that violates the principle
- `WithYAGNI/` - Code that follows the principle
- `README.md` - Detailed explanation

## Benefits of YAGNI
- **Reduced Development Time** - Focus on what's needed now
- **Simpler Codebase** - Easier to understand and maintain
- **Lower Technical Debt** - Less unused code to maintain
- **Better Focus** - Align development with actual requirements
- **Easier Testing** - Fewer features means less to test

## When NOT to Apply YAGNI
- Core architectural decisions that are expensive to change later
- Security implementations
- Legal/compliance requirements
- Performance-critical infrastructure
- Public APIs and contracts

## Running the Examples
Each example is a standalone C# project. You can:
1. Open the solution in Visual Studio or VS Code
2. Review the code in both `WithoutYAGNI` and `WithYAGNI` folders
3. Compare the implementations
4. Run and experiment with the code

## Key Takeaways
- Build only what you need right now
- Trust your ability to refactor when requirements change
- Simple code is easier to extend than complex code
- Speculation leads to waste and technical debt

## Contributing
Contributions are welcome! Please feel free to submit pull requests with additional examples or improvements.

## License
This project is licensed under the MIT License - see the LICENSE file for details.

## Author
Created as part of a series on software design principles.

## Related Principles
- SOLID Principles (SRP, OCP, LSP, ISP, DIP)
- KISS (Keep It Simple, Stupid)
- DRY (Don't Repeat Yourself)
