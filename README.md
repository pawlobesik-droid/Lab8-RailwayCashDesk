# Variant 10 Labs

This folder contains separate C# projects for laboratory works 7 and 8.

## Lab 7

- `Lab7.LinkedList` contains the custom doubly linked list for `long` values.
- `Lab7.Demo` demonstrates all required operations.

Run:

```powershell
dotnet run --project .\Lab7.Demo\Lab7.Demo.csproj
```

Implemented operations:

- adding an element to the end of the list;
- reading values with `foreach`;
- reading by index;
- removing by index;
- finding the first element divisible by a specified value;
- summing elements at even positions;
- creating a new list with values greater than a specified value;
- removing values greater than the average value.

## Lab 8

- `Lab8.Railway` contains the domain model for a railway ticket office.
- `Lab8.Demo` contains a simple console menu where the user can choose available train, wagon, booking and search operations.
- `Lab8.sln` opens only the projects needed for laboratory work 8 in Visual Studio.

Run:

```powershell
dotnet run --project .\Lab8.Demo\Lab8.Demo.csproj
```

The model includes inheritance, interface implementation, association, aggregation, composition, encapsulation, polymorphism and exception handling. Console input and output are kept in `Lab8.Demo`; domain classes in `Lab8.Railway` do not use `Console.WriteLine`.
