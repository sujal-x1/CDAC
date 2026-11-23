- supports various languages like c#, vb,F# .... and many other (like 16 or so)
- Cross language interoperability(mixed language programming)
- Common Language Runtime(environment)/ like 
- Every Language compilation generates MSIL code(Microsoft Intermediate Language)//like bytecode in java

#### ==🔵JIT-> converting msil code to machine code== 

- cls - common language specification
- cts - common type system 
- sealed class= final class(java)

| .Net Framework | .Net core                                             |
| -------------- | ----------------------------------------------------- |
|                | in .net core  .exe will call _CorExeMain mscoree.dll_ |
| get exe file   | get dll file                                          |

Top level class can only have 2 access modifiers (internal , public)
by default member of a class are private

### 3 ways of printing 
- concatination 
- placeholder
- string interpolation

### Assembly = is a set of code 
- it can be exe(console app) or DLL (class library without main)
Three type of assembly;-
private Assembly -Used by one application
shared (shared among multiple apps eg-for 50 applications)
satellite assembly (Stores language-specific resources)

| Name    | Size   | Range       |
| ------- | ------ | ----------- |
| `byte`  | 1 byte | 0 to 255    |
| `sbyte` | 1 byte | -128 to 127 |
byte + byte = int;
char + char = int; etc.....

- **No checked unchecked exception here in c#
-  **checked is used to check overflow and underflow


# structure
## ==🟠every primitive datatype is structure==
==🟠Structure parent is ValueType , valueType parent is object;==
- structure cannot inherit but can implement;
- In older C# versions (.NET Framework), if you create an explicit parameterless constructor in a struct, you get a compilation error
- In modern C# (C# 10 and later, including .NET Core/.NET), you can create an explicit parameterless constructor in a struct.




`To do:
##  Core vs framework
