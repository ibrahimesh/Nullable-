#region task 1 
//int? a = 5;
//if (a == null)
//{
//    Console.WriteLine("a is null");
//}
//else
//{
//    Console.WriteLine($"The value of a is {a.Value}");
//}
#endregion

#region task 2 
//int ? number  = null;
//if ( number is null)
//{
//    Console.WriteLine("number is 0");
//}
//else
//{
//    Console.WriteLine($"The value of number is {number.Value}");
//}
#endregion

#region task 3
//int? score = null;
//int finalScore = 5;
//if (score is null)
//{
//    throw new InvalidOperationException("Score cannot be null");
//}
//else
//{
//    Console.WriteLine($"The final score is {finalScore}");
//}
#endregion

#region task 4 

//try
//{
//    int number = int.Parse(Console.ReadLine());
//}
//catch
//{
//    Console.WriteLine("Invalid number");


//}
#endregion


#region task 5 
//CheckAge();
//static void CheckAge()
//{
//    int age = int.Parse(Console.ReadLine());

//    if (age >= 18)
//    {
//        Console.WriteLine("Access granted ");

//    }
//    else
//    {
//        throw new UnauthorizedAccessException("Access denied ");

//    }

//}




#endregion


#region task 6 
//try
//{

//}
//catch
//{

//}
//finally
//{
//    Console.WriteLine("Program ended");
//}
#endregion


#region task 7
//int? salary = 455;
//if (salary == null)
//{
//    throw new ArgumentNullException();
//}
//else if (salary < 500)
//{
//    throw new Exception();
//}
//else
//{
//    Console.WriteLine("Salary accepted ");
//}

#endregion


#region task 8
//GetLength();
//static void GetLength()
//{
//    string? text = Console.ReadLine();

//    if (string.IsNullOrWhiteSpace(text))
//    {
//        Console.WriteLine("No text was provided.");
//        throw new ArgumentNullException(nameof(text), "Input text cannot be null or whitespace  .");
       
//    }
//    else
//    {
//        Console.WriteLine($"The length of the input text is: {text.Length}");
//    }
//}


#endregion



