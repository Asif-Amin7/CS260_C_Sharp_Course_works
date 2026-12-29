  GNU nano 8.7.1                                  README.md *                                         
This is the Documatation for my own Ref.

There are two types of application in C#. Project based and file based.

project based: It contains multiple .cs files and require a .csproj file under the root dir.
file based: file based are for small program. only contain a .cs file. to exe the file its needs
exe permission(chmod +x Program.cs) and #!/usr/bin/env dotnet exe that line first from the terminal.

Naming Conventions: 

Main naming styles:

PascalCase — every word begins with a capital: GreetingService
camelCase — first word begins lowercase: greetingMessage
_camelCase — underscore followed by camel case: _defaultGreeting

Common C# conventions
Code element		Convention			Example

Namespace			PascalCase		MyApp.Services
Class			PascalCase, usually a noun	GreetingService
Record/struct		PascalCase			CustomerRecord
Method			PascalCase, usually an action	CreateGreeting()
Property		PascalCase			FirstName
Interface		I + PascalCase			IGreetingService
Parameter		camelCase			customerName
Local variable		camelCase			greetingMessage
Private instance field	_camelCase		_defaultGreeting
Private static field	s_camelCase		s_instanceCount
Constant		PascalCase			MaxNameLength
Generic type		T or TName			T, TCustomer
Asynchronous method	PascalCase + Async	SaveCustomerAsync()

Skeleton:
using System;           // here system is a .net feature .net namespace
namespace MyApp;        //name space to seperate classes . 

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello!");
    }
}

 namespace: A namespace organizes classes and prevents classes with identical names from conflicting. 
Namespaces are similar to surnames:

Store.Customer
Bank.Customer
namespace Store
{
    class Customer
    {
    }
}

namespace Bank
{
    class Customer
    {
    }
}

