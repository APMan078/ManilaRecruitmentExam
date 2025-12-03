# ManilaRecruitmentExam

A small console utility that converts a C# class definition string (including nested classes and simple generic lists) into equivalent TypeScript interface definitions.

Purpose
- Demonstrates parsing a C# class string and producing TypeScript interfaces.
- Useful as a lightweight converter for DTO-like C# definitions.

Requirements
- .NET 8 SDK
- C# 12.0 (project targets .NET 8)
- Visual Studio 2022 or the dotnet CLI

How it works
- Program.cs contains a sample C# class string and calls ScriptConverter.Convert(...) to produce TypeScript interfaces.
- ScriptConverter parses class and property lines with simple regular expressions and maps basic C# types to TypeScript:
  - string -> string
  - int, long, float, double, decimal -> number
  - bool -> boolean
  - List<T> -> T[]
- Nested classes are emitted as separate interfaces. Nullable C# properties (T?) are emitted as optional properties (prop?: type).

Quick start (Visual Studio)
1. Open the solution in Visual Studio 2022.
2. Build the solution via __Build Solution__.
3. Run the project via __Debug > Start Without Debugging__ or __Debug > Start Debugging__.

Quick start (dotnet CLI)
1. From the repository root run:
   dotnet run --project ManilaRecruitmentExam

Example
- C# input (from Program.cs):
  public class PersonDto
  {
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public long? DriverLicenceNumber { get; set; }
    public List<Address> Addresses { get; set; }
    public class Address
    {
      public int StreetNumber { get; set; }
      public string StreetName { get; set; }
      public string Suburb { get; set; }
      public int PostCode { get; set; }
    }
  }

- TypeScript output (produced by the app):
  export interface PersonDto {
    name: string;
    age: number;
    gender: string;
    driverLicenceNumber?: number;
    addresses: Address[];
  }

  export interface Address {
    streetNumber: number;
    streetName: string;
    suburb: string;
    postCode: number;
  }

Limitations and notes
- Uses regex-based parsing; not a full C# parser. It handles common DTO-style public auto-properties and nested classes.
- Does not handle complex generics (beyond List<T>), attributes, non-public members, or property accessors other than `get; set;`.
- Type mapping is conservative — unknown types are passed through as-is to TypeScript.

Extending
- Add additional C# -> TS mappings in ScriptConverter.TypeMap.
- Extend PropertyRegex / ClassRegex to support more C# syntax patterns, or replace with a Roslyn-based parser for correctness.

Contributing
- Create a branch, add tests or features, and open a pull request. The repo is located at the root folder of this project.

License
- No license file included. Add a LICENSE if you want to specify terms.