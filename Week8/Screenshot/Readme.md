# C# Windows Forms – Addition Program

## 📌 Project Description
This is a simple C# Windows Forms application that allows users to enter two numbers and calculate their sum.

The program uses a method called `Sum()` to perform addition. It also includes input validation and exception handling to manage incorrect inputs.

## 🎯 Project Objectives
- Learn how to declare and use variables.
- Understand Try-Catch exception handling.
- Convert TextBox input into integers using `int.Parse()`.
- Apply If-Else conditional statements.
- Perform data validation.
- Create and call custom methods.
- Display results using a Label and MessageBox.

## 🛠️ Technologies Used
- C#
- Windows Forms
- Visual Studio

## ⚙️ How the Program Works

### 1. Variable Declaration
```csharp
int number1, number2;
```
Declares two integer variables to store the numbers entered by the user.

### 2. Exception Handling
```csharp
try
{
    number1 = int.Parse(Txt_number1.Text);
    number2 = int.Parse(Txt_number2.Text);
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message);
}
```
- `try`: Executes the code that might cause an error.
- `int.Parse()`: Converts TextBox input into integers.
- `catch`: Handles errors and displays the error message.

### 3. Data Validation
```csharp
if (number1 > 0 && number2 > 0)
{
    if (number1 < 100 && number2 < 100)
    {
        LblSum.Text = Sum(number1, number2).ToString();
    }
}
else
{
    MessageBox.Show("Please number1 and number 2 Must be greater than 1");
}
```

The program checks:
- Both numbers must be greater than 0.
- Both numbers must be less than 100.
- If the conditions are satisfied, the program calculates the sum.
- Otherwise, the outer `else` displays an error message.

### 4. Creating a Custom Method
```csharp
public int Sum(int x, int y)
{
    return x + y;
}
```

**Explanation:**
- `public`: Makes the method accessible.
- `int`: Specifies that the method returns an integer.
- `Sum`: Method name.
- `int x, int y`: Two parameters.
- `return x + y`: Adds the two numbers and returns the result.

### 5. Calling the Method
```csharp
LblSum.Text = Sum(number1, number2).ToString();
```

This line calls the `Sum()` method, receives the result, converts it into a string, and displays it in the Label.

## 🧪 Example

| Input 1 | Input 2 | Output |
|---|---|---|
| 10 | 20 | 30 |
| 15 | 25 | 40 |
| 30 | 40 | 70 |

## 📚 Programming Concepts Learned

1. Variables
2. Data Types
3. Try-Catch
4. Exception Handling
5. If-Else Statements
6. Logical AND (`&&`)
7. Data Validation
8. Methods
9. Parameters
10. Return Statement
11. `int.Parse()`
12. `ToString()`
13. MessageBox
14. Windows Forms Controls

