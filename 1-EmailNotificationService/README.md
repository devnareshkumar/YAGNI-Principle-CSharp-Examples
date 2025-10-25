# Email Notification Service Example

## Scenario
You need to send email notifications to users when certain events occur in your application.

## Without YAGNI ❌
The `WithoutYAGNI` folder contains an over-engineered notification system that anticipates multiple notification channels (Email, SMS, Push) even though only email is currently needed.

**Problems:**
- Multiple unused interfaces (ISmsProvider, IPushNotificationProvider)
- Complex queueing and retry logic not currently needed
- Extensive logging infrastructure
- Multiple dependencies and abstractions
- 30+ lines of complex code

## With YAGNI ✅
The `WithYAGNI` folder contains a simple, focused email notification service that does exactly what's needed right now.

**Benefits:**
- Simple, direct SMTP implementation
- Only 15 lines of code
- Easy to understand and maintain
- No unnecessary abstractions
- Can be extended later when SMS or Push is actually needed

## Key Takeaway
When you need SMS or Push notifications in the future, you can refactor the simple code. At that time, you'll have:
- Better understanding of actual requirements
- Knowledge of how these channels will be used
- Ability to design the abstraction based on real needs

**Remember:** Don't build features based on speculation. Build them when they're actually needed.
