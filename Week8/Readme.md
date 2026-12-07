# Chapter 5: Modularizing Your Code with Methods

## Starting Out with Visual C# – 6th Edition

**Topics Covered:** Introduction to Methods, Void Methods, Passing Arguments, Named Arguments, and Default Arguments.

---

## 1. Introduction to Methods (6.1)

### What is a Method?

A method is a block of code that performs a specific task. Methods help programmers divide complex programs into smaller, manageable pieces.

### Divide and Conquer
Divide and Conquer means breaking a large problem into smaller problems that are easier to solve.

### Modularization
Modularization is the process of dividing a program into smaller sections called methods.

### Two Types of Methods

1. **Void Method:** Executes statements but does not return a value.
2. **Value-Returning Method:** Executes statements and returns a value to the calling statement.

---

## 2. Void Methods (6.2)

### What is a Void Method?

A void method executes a group of statements and then terminates without returning any value.

### Method Definition

A method definition has two main parts:

- **Method Header:** Defines the access modifier, return type, and method name.
- **Method Body:** Contains the statements executed by the method.

### Four Parts of a Method Header

1. Access Modifier
2. Return Type
3. Method Name
4. Parentheses

### Access Modifiers

- **Private:** A private method can only be called by code inside the same class.
- **Public:** A public method can be called by code outside the class.

### Example: Void Method

```csharp
private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

**Code Explanation:**

- `private`: Defines access control.
- `void`: Specifies that the method does not return a value.
- `DisplayMessage`: The method name.
- `()`: Parentheses.
- `{ }`: Defines the method body.
- `MessageBox.Show()`: Displays a message.

### Declaring Methods Inside a Class

Methods usually belong to a class. In Windows Forms applications, methods are commonly declared inside the `Form1` class.

```csharp
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // Method definitions go here
}
```

### Default Access Modifier

When an access modifier is omitted:

| Location | Default Access |
|---|---|
| Inside a class | Private |
| Inside a struct | Private |
| Inside an interface | Public abstract |
| Local function | Private to that scope |

---

## 3. Calling a Method

A method executes when it is called.

A method call statement consists of the method name followed by parentheses.

### Example

```csharp
private void goButton_Click(object sender, EventArgs e)
{
    MessageBox.Show("This is the goButton_Click method.");

    DisplayMessage();
}

private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

**Explanation:**

- `goButton_Click()` is an event handler.
- `DisplayMessage()` calls another method.
- When the button is clicked, the first message appears, followed by the second message.

### Return Point

A return point is the location where the program resumes execution after a method finishes.

Example:

```csharp
MessageBox.Show("Start");

SayHello();

MessageBox.Show("End");
```

Execution order:

1. Display Start.
2. Call SayHello().
3. Execute SayHello().
4. Return to the previous location.
5. Display End.

---

## 4. Top-Down Design

Top-Down Design is a technique used to break a large task into smaller subtasks.

### Three Steps

1. Break the main task into smaller subtasks.
2. Break each subtask into even smaller tasks if necessary.
3. Convert the subtasks into methods.

### Example: Make Tea

Main Task: Make Tea

Subtasks:
- Boil Water
- Add Tea
- Add Milk
- Serve

The task of boiling water can also be divided into:
- Put water in the kettle.
- Turn on the kettle.
- Wait until the water boils.

Each task can be implemented as a separate method.

---

## 5. Passing Arguments to Methods (6.3)

### Argument

An argument is a piece of data passed into a method when the method is called.

### Parameter

A parameter is a variable that receives an argument passed into a method.

### Example

```csharp
private void DisplayValue(int value)
{
    MessageBox.Show(value.ToString());
}

DisplayValue(5);
```

**Explanation:**

- `int value` is the parameter.
- `5` is the argument.
- `ToString()` converts the integer into a string.

### Passing Variables as Arguments

You can pass the contents of variables as arguments.

```csharp
private void DisplayValue(int value)
{
    MessageBox.Show(value.ToString());
}

int x = 5;

DisplayValue(x);
DisplayValue(x * 4);
DisplayValue(int.Parse("700"));
```

**Explanation:**

- `DisplayValue(x)` passes the value of x, which is 5.
- `DisplayValue(x * 4)` passes 20.
- `int.Parse("700")` converts the string "700" into an integer.

### Argument and Parameter Data Type Compatibility

An argument's data type must be compatible with the receiving parameter's data type.

| Parameter Type | Compatible Arguments |
|---|---|
| string | string |
| int | int |
| double | double, int |
| decimal | decimal, int |

An incompatible data type can cause a compilation error.

### Passing Multiple Arguments

A method can accept multiple arguments by using multiple parameters.

Example:

```csharp
private void Add(int num1, int num2)
{
    int sum = num1 + num2;

    MessageBox.Show(sum.ToString());
}

Add(10, 20);
```

**Explanation:**

- `num1` receives 10.
- `num2` receives 20.
- `sum` stores the result of adding both numbers.
- The output is 30.

### Named Arguments

Named arguments allow you to specify which parameter receives each argument.

**Syntax:**

```csharp
parameterName: value
```

Example:

```csharp
private void ShowName(string firstName, string lastName)
{
    MessageBox.Show(firstName + " " + lastName);
}
```

Calling the method:

```csharp
ShowName(firstName: "SHUAB", lastName: "DUAD");
```

You can also change the order:

```csharp
ShowName(lastName: "DUAD", firstName: "SHUAB");
```

Both statements produce the same result:

`SHUAB DUAD`

### Default Arguments

A default argument is a value assigned to a parameter in the method header.

If the caller does not provide another value, the default value is used.

Example:

```csharp
private void ShowTax(decimal price, decimal taxRate = 0.07m)
{
    decimal tax = price * taxRate;

    MessageBox.Show("The tax is " + tax.ToString("c"));
}
```

**Explanation:**

- `decimal price`: Receives the price.
- `decimal taxRate = 0.07m`: Sets the default tax rate to 7%.
- `decimal tax`: Stores the calculated tax.
- `price * taxRate`: Calculates the tax.
- `ToString("c")`: Formats the result as currency.

### Calling the Method

Using the default argument:

```csharp
ShowTax(100.0m);
```

The default tax rate of 7% is used.

Overriding the default argument:

```csharp
ShowTax(100.0m, 0.08m);
```

The tax rate is changed to 8%.

---

## 6. Important Concepts Summary

| Concept | Description |
|---|---|
| Method | A block of code that performs a specific task |
| Void | A method that does not return a value |
| Method Header | Defines the method information |
| Method Body | Contains executable statements |
| Private | Accessible within the same class |
| Public | Accessible outside the class |
| Method Call | Executes a method |
| Return Point | Location where execution resumes |
| Top-Down Design | Dividing a large task into smaller tasks |
| Argument | Data passed to a method |
| Parameter | Variable that receives an argument |
| Named Arguments | Arguments identified by parameter names |
| Default Arguments | Predefined parameter values |

## 7. Important Code Examples for Revision

### Void Method

```csharp
private void SayHello()
{
    MessageBox.Show("Hello");
}
```

### Method with Parameters

```csharp
private void Add(int a, int b)
{
    int sum = a + b;
    MessageBox.Show(sum.ToString());
}
```

### Named Arguments

```csharp
ShowName(firstName: "Mohamed", lastName: "Ali");
```

### Default Arguments

```csharp
private void ShowTax(decimal price, decimal taxRate = 0.07m)
{
    decimal tax = price * taxRate;
}
```

---

**End of Notes**

**Chapter Coverage:** From Introduction to Methods (6.1) through Default Arguments (6.3).

**Study Goal:** Understand method definitions, method calls, parameters, arguments, named arguments, and default arguments in C# Windows Forms programming.