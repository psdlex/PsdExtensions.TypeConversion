# PsdExtensions.TypeConversion

## How to use?
```csharp
string myValue = "12345";
int myIntValue = myValue.ConvertTo<int>();

// OR

string myValue = "12345";
int myIntValue = (int)myValue.ConvertTo(typeof(int));
```

## Try-parse
```csharp
string myValue = "12345";
bool success = myValue.TryConvertTo<int>(out int myIntValue);

// OR

string myValue = "12345";
bool success = myValue.TryConvertTo(typeof(int), out object myBoxedIntValue);
int myIntValue = (int)myBoxedIntValue;
```

## Supported Types
- SByte
- Byte
- Short
- UShort
- Int
- UInt
- Long
- ULong
- float
- double
- decimal
- BigInteger

## Additional Features
- overload to provide `IFormatProvider`
- overload to provide `NumberStyles`

## Nuget
https://www.nuget.org/packages/PsdExtensions.TypeConversion/1.0.0