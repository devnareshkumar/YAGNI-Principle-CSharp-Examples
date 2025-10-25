# Customer Order Processing Example

## Scenario
You need to process customer orders in an e-commerce system. Currently, the business only accepts credit card payments.

## Without YAGNI ❌
The `WithoutYAGNI` folder contains a payment processing system with support for multiple payment methods (Credit Card, Cryptocurrency, Bank Transfer, Digital Wallet) even though only credit cards are accepted.

**Problems:**
- 4 payment processor classes, but 3 are not implemented
- Abstract base class with refund methods not currently needed
- Dictionary-based processor lookup adding complexity
- Multiple unused payment method enums
- 6 separate files with unnecessary abstractions

## With YAGNI ✅
The `WithYAGNI` folder contains a simple order processor that handles credit card payments only.

**Benefits:**
- Direct credit card processing
- Single file with clear logic
- No unused abstractions
- All code is actively used
- Easy to understand and test

## Key Takeaway
The business only accepts credit cards today. Building infrastructure for cryptocurrency, bank transfers, and digital wallets is speculative engineering that:
- Wastes development time
- Adds maintenance burden
- Creates confusion about what's actually supported

When other payment methods are actually needed:
- You'll know the specific requirements
- You'll understand integration details
- You can design appropriate abstractions
- You won't have wasted code sitting unused

**Remember:** Don't build features based on "what if" scenarios. Build them when they're actually required.
