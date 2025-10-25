# When to Apply YAGNI - Decision Guide

## Decision Framework

Use this guide to determine whether to apply YAGNI or plan ahead for a particular feature or design decision.

## Apply YAGNI When:

### ✅ Feature Requests
- Feature is requested for future use but not needed now
- Feature is based on speculation ("we might need this")
- Feature is requested as "nice to have" but not "must have"

### ✅ Abstraction Decisions
- You have only one implementation
- Design pattern seems appropriate but isn't required yet
- You're creating interfaces "just in case"

### ✅ Configuration Options
- Configuration is proposed for future flexibility
- Options don't have current use cases
- You're adding settings "to be safe"

### ✅ Alternative Implementations
- Multiple approaches are proposed but only one is needed
- You're building fallback mechanisms for scenarios that haven't occurred
- You're supporting formats/protocols not currently used

## Plan Ahead When:

### ⚠️ Core Architecture
- Choosing fundamental architecture (monolith vs. microservices)
- Selecting primary database technology
- Deciding on communication protocols
- Choosing programming languages/frameworks

**Why?** These decisions are extremely expensive to change later.

### ⚠️ Security
- Authentication mechanisms
- Authorization frameworks
- Encryption implementation
- Data protection measures

**Why?** Security cannot be retrofitted easily and has compliance implications.

### ⚠️ Legal/Compliance
- GDPR requirements
- HIPAA compliance
- SOX regulations
- Data residency rules

**Why?** Legal requirements are non-negotiable and expensive to add later.

### ⚠️ Public Contracts
- Public APIs exposed to external consumers
- Data formats shared with partners
- Plugin interfaces for third-party developers
- Webhook schemas

**Why?** Breaking changes are difficult/impossible once published.

### ⚠️ Platform Standards
- Standard interface implementations (IEquatable, IComparable)
- Framework conventions (GetHashCode + Equals)
- Industry standard patterns
- Accessibility requirements

**Why?** Adhering to standards prevents future compatibility issues.

## Gray Areas - Use Judgment

### 🤔 Performance
**Consider YAGNI if:**
- Optimization is for hypothetical scale
- Current performance is acceptable
- Optimization adds significant complexity

**Plan ahead if:**
- Performance requirements are documented
- System is already experiencing issues
- Optimization is part of SLA/contract

### 🤔 Extensibility
**Consider YAGNI if:**
- Extension points are purely speculative
- No concrete extension scenarios exist
- Abstractions add significant complexity

**Plan ahead if:**
- Extension is a documented requirement
- Multiple known use cases exist
- Extension is part of product strategy

### 🤔 Error Handling
**Consider YAGNI if:**
- Handling errors that haven't occurred
- Complex retry logic without evidence of need
- Extensive logging without clear purpose

**Plan ahead if:**
- Operating in unreliable environments
- Handling mission-critical operations
- Error handling is a compliance requirement

## Questions to Ask

Before implementing a feature or design, ask:

1. **Is this needed right now?**
   - If no → Apply YAGNI

2. **Do we have concrete requirements?**
   - If no → Apply YAGNI

3. **Is this expensive to change later?**
   - If yes → Consider planning ahead
   - If no → Apply YAGNI

4. **Is this a legal/security requirement?**
   - If yes → Plan ahead
   - If no → Continue evaluation

5. **Are we speculating about the future?**
   - If yes → Apply YAGNI

6. **Will this affect external contracts?**
   - If yes → Plan ahead carefully
   - If no → Apply YAGNI

## Remember

- **Default to YAGNI**: When in doubt, prefer simplicity
- **Trust refactoring**: Well-designed code can evolve
- **Validate assumptions**: Challenge speculative requirements
- **Focus on value**: Prioritize features that deliver value today

The goal is to deliver working software quickly while maintaining flexibility for the future.
