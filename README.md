A repository for all of my C# code. I am learning C# from the [Ultimate C# Masterclass for 2026](https://www.udemy.com/course/ultimate-csharp-masterclass).

Below is pretty much all code I have typed as part of my learning, and should be in the order of the lessons from the course.

## Section 2 - C# Fundamentals

Console.WriteLine("My first line of C#.");
Console.WriteLine("[S]ee all Todos.");
Console.WriteLine("[A]dd a Todo.");
Console.WriteLine("[R]emove a Todo.");
Console.WriteLine("[E]xit.");

string userInput = "A";
Console.WriteLine(userInput);

userInput = "ABC";
Console.WriteLine(userInput);

int number = 2;
number = 7;


// Basic Operators
int a = 10;
int b = 5;

Console.WriteLine(a + b);
Console.WriteLine(a - b);
Console.WriteLine(a * b);
Console.WriteLine(a / b);

// Implicitly typed variables with the "var" keyword
var word = "Boeing";
var numberBeFifteen = 15;

// pauses program running until the user presses any keyboard key
Console.ReadKey();

# Section 2, Lesson 32

All paths in a non-void method must return a value

# Section 2, Lesson 55

- You can access individual indices before the last one, in an array like this: numbers[^1], numbers[^2]. The carat symbol tells the compiler to look for that particular index from the last one.

# Section 3, Lesson 73

## Naming conventions
- Any public name should use Pascal casing
- Any private field should start with an underscore followed by a lowercase letter
- The name of a method should alway start with a verb

# Section 3, Lesson 81
- Optional parameters must come after all required parameters in the method signature
- They must also be set to compile-time constant i.e., their value cannot be derived from expressions or other methods that will be evaluated at run time
- In case there are two constructors, one with one required parameter, the other with one required and one optional parameter, and a call like this is made:
	- var nameOnly = new MedicalAppointment("Sam");
	- the constructor with the required parameter of type string and variable "name" will be used. The other constructor with the string name and optional parameter of type int and variable days will not be used
	- Same goes for any overloaded mthod with a similar setup
	- ** So in the case of ambiguity, the constructors/methods with no optional parameters will be used

# Section 3, Lesson 83
- The readonly modifier makes fields readable only; they cannot be modified directly outside a class
	- It's good practice to make fields readonly whenever possible
	- Making all fields of an object makes the entire object immutable i.e. it cannot be changed once it is created
	- You can set the values of readonly fields in the constructor of a class, but not change them directly
	- So you cannot do something like this: reactangle1.Width = 10;
	- readonly is used on fiels when it is known for sure that their values will not change after they are set in the constructor
- The const modifier can be assigned only to variables and fields
	- Must be given a compile-time constant; not doing so will result in a run-time error
	- Constants are named using PascalCase

# Section 3, Lesson 86
- Object initializers can be used instead of calling constructors to initialize a class
- The "init" setter is a one-time setter that only initializes a class' properties during class initialization; after that, any property with an init will behave like it only has a getter, not a setter

# Section 3, Lesson 89 - Static classes and static methods
- Static methods
	- Static methods are useful when it is uneccesary to create a new instance of a class rthat does not have fields i.e. it is stateless. Rather than creating a new instance of the class everytime just with a defaultg constructor, you can access methods directly by calling them with the class' name, instead of instantiating the class with the "new" keyword.
	- Static methods belong to the class as a whole, not an instance of the class
	- Static methods cannot access instance data i.e. fields of a class or data returned by other properties of the class
- Static classes
	- When all methods of a class are static, the class itself can be made static with the "static" keyword
	- Static classes can contain only static methods
- ** If a private method does not use any instance data i.e. field values, make it static
- Const fields
	- All const fields are implicitly static

# Section 3, Lesson 91 - Refactoring the Names class so that it meets the Single Resposibility Principle (SRP) - Part 1
- I have two projects in the ToDoList Solution - SRPBeforeRefactoring and SRPAfterRefactoring
- The SRPAfterRefactoring contains all of the refactored code, which shows the refactored class "Names" that meets the SRP

# Section 3, Lesson 95 - Global Using Directives
- Greyed-out "using" statements like System.Linq, System.Collections.Generic etc can be removed safely from auto-generated files since they are also generated in a .g.cs file in the project's obj folder and used globally from there anyway; so it is redundant to have them in an auto-generated file in you project
- In general, it is good practice to remove greyed-out (unused) statements at the top of your file/s
- Ideally, a separate file is created foir global using statements
- The "global using" directive is available from C# V10 onwards (not avaiable below that version)

# Section 4, Lesson 104 - A need for polymorphism
- The provision of a single interface to entities of different types is called polymorphism
- In the case of our simple pizza example, we have the generic conept of an ingredient, and this concept can be made more concrete by multiple types - cheddar, mozzarella and tomato sauce
	- All of these types can be used wherever the generic concept is needed (in the ingredients list)

# Section 4, Lesson 105 - Inheritance
- Inheritance is something that enables us to create new classes that reuse, extend and modify the behavior defined in other classes
- The class from which we are inheriting is called the base class, and the class which is doing the job of inheriting is called the derived class

# Section 4, Lesson 106 - Inherited members from the base class - Protected modifier
- We have three types of access modifiers - public, private and protected
	- Public: Methods/properties can be fully accessed both, in the derived class as well as an instance of that class
	- Private: Methods/properties can only be accessed in the base class and nowhere else
	- Protected: Methods/properties can be accessed directly inside the derived class, BUT NOT on the instance of that class. Of course, they can also be accessed in the base class also.

# Section 4, Lesson 107 - Virtual methods and properties
- A virtual method/property is one which maybe present in a derived class i.e. if the base class has a method, and the derived class has a method/property of the same name, that method/property, as the case maybe is a virtual method/property.
	- As such, virtual methods/properties maybe overriden in the derived class
	- The caveat here is that the "override" keyword must be used for that method/property in the derived class, otherwise this does not work as intended, AND
	- The base class property/method of that same name must be marked virtual with the "virtual" keyword
- In the case of our example from the code: Ingredient ingredient2 = new Cheddar();
- Then calling the Name property on ingredient2 like so: ingredient2.Name; (remember, Name only has a getter and is public)
	- Initially, we did not mark the Name property in the Cheddar class with "override", we only marked the base class property "Name" in Ingredient "virtual"
	- So C# thought "Ok, well since the Name property in Ingredient is virtual but the Name property in Cheddar is not marked "override", so I will just use the proprty value from Ingredient
		- So in this case, we get the value of Name from Ingredient - "Some ingredient", not "Cheddar" as we expect
	- After we mark the Namne prperty in Cheddar "override", we see "Cheddar cheese" as the output from the call ingrdient2.Name, as we expected
		- This is b/c C#'s engine now knows that the Ingrdient "Name" is virtual AND the Cheddar class "Name" is an overiding property of the base class Name
		- BOTH, marking the Ingrdient Name "virtual" and the Cheddar (derived class) Name "override" are required for this to work correctly.
			- Marking the Cheddar (derived) Name "override" without marking Ingredient Name "virtual" will result in a runtime error
			- Marking the base class Name property "virtual" without marking the derived class poerty "override" will result in the base class property value being shown in the console log.
	
# Section 4, Lesson 110 - Multiple Inheritance (why the authors of C# decided not make multiple inheritance a part of the language)
- Let's take an example: Two classes named HousePet and Dog, both inherit from a base class named Animal
	- Let's say each class has a method named MakesSound
	- Now let's add another class called Terrier that inherits from Dog
	- One might think that it should also inherit from the HousePet class (since it is a HousePet) but that is not possible - a class cannot inherit from more than one class at a time
	- The reason for this being that the C# engine cannot decide which class' MakesSound method to use at runtime - the one from HousePet or the one from Dog?
		- This is called the "Diamond Problem" - illustrated by a base class, then two classes below that inherit from that, then one class below that level that inherits from both of the classes above it
	- Technically, though multiple inheritance is not built-in in C#, it is possible through inheritance (discussed later in the course)
	
# Section 4, Lesson 111 - System.Object and the ToString Method
- In C#, all classes including user-defined ones are derived from a "master base" class called Object (System.Object)
- The methods contained in Object (like Name, Equals, ToString etc) are so essential and widely used that the creators of C# decided all classes should get access to them
- If a method of the base Object class is used e.g. ToString in any other class and it is not overridden in that particular class, then the base implementation of the Object class will be used

# Section 4, Lesson 113 - Implicit conversion
- Implicit conversion is that where a data type conversion takes place without the need to have a typecast in brackets e.g. Season spring = (Season) seasonNumber;
- Implicit conversion can be done only when the conversion from one data type to another is safe and lossless

# Section 4, Lessons 114-116 - Upcasting and downcasting
- Converting a derived type to a base type is called upcasting, and the reverse is called downcasting
	- E.g. BaseClass baseClass = new DerivedClass(some_stuff);
	- This is possible since an object of the derived type is also an object of the base type
- Downcasting requires an explicit cast
	- E.g. DerivedClass derivedClass = (DerivedClass)baseClass;
	- This requires being careful since a variable of the base type can store an object that is not convertible to the derived type
	- From the example in Program.cs, randomIngredient could store TomatoSauce and in that case, converting it to Cheddar will fail
	- So we have to check if the cast is successfgul with the "is" operator
	- Usually, downcasting should not be required so if it is, the code design should be checked

# Section 4, Lesson 119 - Abstract classes
- Abstract classes cannot be instantiated. They only serve as base classes for other, more concrete types.

# Section 4, Lesson 120 - Abstract methods
- First need to re-visit what virtual methods are - methods that may be overidden in derived classes
- Abstract methods - can only be defined in abstract classes
	- They don't have implementations, so their bodies are empty
	- All abstract methods are implicitly virtual, so it is possible to override them in derived classes (in fact it is expected these will be overriden in derived classes)
	- If the derived class is also abstract, we do not need to override the base class abstract method
	
# Section 4, Lesson 121 - Why the need for abstract methods?
- To recap:
	- Abstract methods do not provide any implementation
	- All derived types must provide their own implementation
	- They are implicitly (already) virtual
	- On the other hand, virtual methods provide a default implementation in the base class, which can be overriden in the derived class
	- Virtual methods can be declared in both, abstract and non-absract classes

# Section 4, Lesson 122 - Sealed classes and methods
- Sometimes, we want to prevent a class or method from being inherited. To do this, C# gives us the "sealed" modifier.
	- Only virtual, overriden methods can be sealed.
	- Sealed types are not used often
	- Sealed was used a lot by the creators of the C# standard library
	- As a rule of thumb, we must avoid sealing classes unless we know for sure what the outcome will be

# Section 4, Lesson 123 - Static class are sealed classes
- All static classes are automatically (implicitly) sealed, since we cannot derive from them
	-  They are sealed because they only contain static methods, which cannot be overridden
	- The whole point of overriding is to have a specific implementation of a method used when executed on a specific instance

# Section 4, Lesson 124 - Extension methods
- Extension methods allow us to seemingly add methods to an existing type without modifying the type's source code.
- Extension methods can only be defined in static classes, and they themselves need to be always static.
- The "this" keyword is key - without it, the method is not an extension method
- The parameter of the extended type must always come first, before any other parameters.
- It is good practice to have extension methods of different types in their own classes.
- Extension methods allow us to seemingly add methods to types that cannot have methods defined like enums (see example in Program.cs)

# Section 4, Lesson 125 - A need for interfaces
- Interfaces are useful when the need arises for deriving from more than one base class

# Section 4, Lesson 126 - Interfaces
- Also, inheritance (base/derived classes) creates an "is-a" relationship, while interfaces create a "behaves like" relationship between types
- In interfaces, we only delcare methods and each type implementing the interface needs to implement all methods in it
	- All classes implementing the interface have to have the implemented methods with the "public" access modifier
	- All methods defined in an interface are always implcitly virtual
- See the code in FlyingTypes.cs for an example

# Section 4, Lesson 127 - Interfaces vs. abstract classes
- Interfaces
	- Define the set of operations that the implementing type must provide
	- Does not provide any implementations of its own
	- Doesn't contain any data
- Abstract classes
	- Blueprints for derived classes, representing a general category of things
	- May provide implementations in non-abstract methods. Can also have abstract methods.
	- Can also have their own constructors, which can then be used in derived classes.
	- Can contain data
- Neither type can be instantiated

# Section 4, Lesson 128 - JSON
- In C#, serializtion is needed to convert a C# object to JSON format, while deserialization is needed to do the opposite.

# Section 4, Lesson 132 - Cookies Recipe Assignment
- Dependency inversion principle
	- States that high-level modules should not depend on low-level modules; both should depend on abstractions. In other words, the dependencies of a type should not be concrete, but abstractions. In C#, this usually mean interfaces.

# Section 4, Lesson 139 - Cookies Recipe Assignment - Template Method Design Pattern
- We define the template of some method in the base class, then specific steps of this algorithm are implemented in the derived classes.

# Section 5, Lesson 146 - Throwing Exceptions Explicitly
- It makes sense to throw an exception when
	- We cannot handle invalid input reasonably, OR
	- Invalid input is the developer's mistake

# Section 5, Lesson 149 - Precise Exceptions
- Throwing specific exceptions is better for the following reasons:
	- Throwing exceptions of only the base Exception type from our code makes them indistinguishable for those who will try to handle them.
	- Thropwing exceptions of the base Exception type will force other developers to do the same, leading to vague exceptions in other parts of the code.

# Section 5, Lesson 150 - Re-throwing exceptions - "throw" vs. "throw ex"
- Re-throwing exceptions makes sebse if we want to perform some additional steps e.g. show some message to the user or wrotye the information about the issue in some logs.
- "throw" preserves the stack trace - the stack trace will point to the mthods that caused the exception in the first place.
- "throw ex" does not preserve the stack trace. So we lose the information about the first place (first method) from where the exception was thrown.

# Section 5, Lesson 152 - The Global Try-Catch Block
- Can catch any exception not caught anywhere else.
- It should surround the entry point to the application - usually the main method in Program.cs (the entire method in our Cookies Cookbook program as an example).

# Section 5, Lesson 156 - When to define custom exceptions
- Principle of least surprise: The code should behave in such a way that most users expect it to behave.

# Section 5, Lesson 158 - Two extreme schools of using exceptions
- Downsides of using exceptions
	- Negative impact on performance
	- Make code harder to follow
	- Exceptions are a hidden part of a method's signature

# Section 5, Lesson 159 - Smart usage of exceptions - throw
- OutOfMemoryException -> occurs when one of two things happen: either there are memory leaks, or the program is using too much memory.
	- What is a memory leak? -> any unused memory is not properly freed up for usage elsewhere i.e. it is tied up and so sits idle, when it could be used by another part of the program, or something else in the machine.
- Also good to throw exceptions in scenarios where developers might make mistakes while coding.

# Section 5, Lesson 160 - Smart usage of exceptions - catch
- We should catch exceptions when we have something meaningful to do about them.

# Section 6, Lesson 172 - Understanding how List works under the hood
- What is a data structure? -> a data type meant for storing and organizing data so it can be accessed and modified efficiently.
	- Lists
		- Adding elements can take a lot of time and memory when the List is resized
		- Removing a particular element at a given index also takes a lot of time since all elements to its right must be moved one index to the left, especially if the List is larfge or the element is close to the beginning of the List.

# Section 6, Lesson 177 - Tuples
- A tuple is a data structure that represents two or more generic types, so we can have two or greater element tuples that are either of the same type or different types.

# Section 6, Lesson 181 - Convert.ChangeType method; the "typeof" keyword and the Type object
- The "Type" is a class that represents different types in C#. It constain properties like the Type's name, the namespace to which that type belongs, the base type, or the list of the type's constructors.
- It is a part of the "reflection" mechanism.
- When calling a method that takes type parameters, C# requires that we specify all type parametersw, or none of them.
	- E.g. if a method has this signature: public static List<TTarget> ConvertTo<TSource, TTarget>(this List<TSource input) and we call it in some other area of the codebase, we need to speicfy the type parameters like so:
	var decimals = new List<decimal> {1.1m, 0.5m, 20.4m, 12m};
	var ints = decimals.ConvertTo<decimal, int>(); See lecture 181 in Section 6 if a review is needed.
- The C# compiler can use the type of arguments only to infer the generic types, not the type of the result.

# Section 6, Lesson 182: A need for type constraints
- Type constraints limit the types that can be used as the generic parameter to some specific group that must meet certain criteria.
	- E.g. if you are writing a method to create and return a collection of something (the something is unknown - could be ints, doubles, DateTime values etc), you would need to have a line of code that actually adds the value/s in question to the collection before returning them. So:
		var result = new List<T>;

		// inside a for loop, limited by the length of the collection
		result.Add(new T()); // where T() is the parameterless constructor - but tro make this line of code work as intended without compiler issues, you would need to add the following to the method definition: where T: new()

		This lets the compiler know exactly what type/s it will be dealing with for lines of code where somethng generic is being added or used.
- Refer to the lesson for more details.

# Section 6, Lesson 183 - Using the Stopwatch class to measure the performance of code
- The Stopwatch class is a built-in C# class that ha methods allowing for the measuring of code speed and performance
- Key points of using Stopwatch
	- It is useful for doing rough measurements of code execution time
	- Solid performance measurements should be done many times in a row and an averagae of those should be calculated to get the rough estimate of time taken for a certain method or block of code
	- It should be ensured that the environment in which the mesasurements are taken is stable so thatthe execution time is not affected

# Section 6, Lesson 185 - The IComparable Interface and puttingt objects/lists into order or sorting them
- IComparable
	- This is a built-in interface that provides a way to compare two **objects** for **sorting** purposes.

- Sorting
	- to sort a list of any type, we can use the built-in Sort method.