## بِسْمِ ٱللَّٰهِ ٱلرَّحْمَٰنِ ٱلرَّحِيمِ

# JsonCore

JsonCore is a lightweight JSON serialization and parsing library built from scratch in C#.

This project was initially created as an internal utility for my Machine Learning framework to support model checkpointing, save/load functionality, and object serialization.

Current goals:

- Lightweight
- Recursive parser design
- Reflection-based serialization
- Minimal dependencies
- One-pass parsing approach
- Designed for integration with custom frameworks

---

## Current Features

✅ Serialize primitive values

✅ Serialize objects using reflection

✅ Serialize arrays and collections

✅ Recursive object traversal

✅ Parse numbers
- Integer
- Floating point
- Scientific notation (`1e-5`, `1e+3`, etc.)

✅ Parse:
- Objects
- Arrays
- Strings
- Boolean
- Null values

✅ Save/Load support for Neural Network checkpoints

---

## Example
Input
```csharp
TargetClass parent = new TargetClass(
    21,
    "Hello World",
    new List<int>() {1,2,5,2},
    null
);

JsonCore.Serialize(parent, "parent.model");
```
Output

```
{
    "type":"TargetClass",
    "message":"Hello World",
    "numbers":[1,2,5,2],
    "targetClass":null,
    "myNumber":21
}
```
## Project Status
Current version: JsonCore v0.1.1

Current purpose: Internal usage for MLFromScratch framework

## Future Plans
- Dynamic object reconstruction (ParseToObject<T>())
- Better polymorphic support
- Performance optimization
- Improved error reporting
- Streaming support
- More robust parser validation

## Standards
Current implementation partially follows JSON specifications.

Final versions aim to fully support:

- ECMA-404 — The JSON Data Interchange Standard
- RFC 8259 — The JavaScript Object Notation (JSON) Data Interchange Format

## Notes
This project is still evolving and may contain limitations or edge cases.

JsonCore was built primarily as a learning project and infrastructure component for larger projects.

Made with curiosity, persistence, and countless debugging sessions.

Dr. Gestalt
