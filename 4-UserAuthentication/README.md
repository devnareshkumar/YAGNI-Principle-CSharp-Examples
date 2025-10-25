# User Authentication System Example

## Scenario
You need to implement user login functionality for a web application. Currently, users log in with username and password.

## Without YAGNI ❌
The `WithoutYAGNI` folder contains a complex authentication system with support for multiple authentication providers (Local, OAuth, LDAP, SAML, Biometric) even though only username/password authentication is needed.

**Problems:**
- 5 authentication providers, but 4 are not implemented
- Complex token management system not needed
- Session management infrastructure unused
- Multi-factor authentication framework not required
- Multiple credential type abstractions
- 3 separate files with extensive unused code

## With YAGNI ✅
The `WithYAGNI` folder contains a simple authentication service that handles username/password login.

**Benefits:**
- Direct username/password authentication
- Simple password hashing with SHA256
- Basic session token generation
- Single file, easy to understand
- All code is actively used
- No unnecessary abstractions

## Key Takeaway
The application only needs username/password authentication today. Building infrastructure for OAuth, LDAP, SAML, and biometric authentication is premature because:
- These features aren't needed yet
- Requirements for these features are unclear
- Implementation would be wasted effort
- Maintenance burden without benefit

When OAuth or other authentication methods are actually needed:
- You'll know which provider to integrate (Google, Facebook, etc.)
- You'll understand the specific requirements
- You can design appropriate abstractions
- The simple code is easy to extend

**Remember:** Start simple. Add complexity only when it's justified by actual requirements.
