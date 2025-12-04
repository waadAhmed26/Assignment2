using System;
using System.ComponentModel.DataAnnotations;

internal class Program
{
    static void Main()
    {
        /*
        Console.WriteLine("Hello waad");
            
             #region ex1:
                    // 1- Write a program that allows the user to enter a number then print it.
                    Console.WriteLine("Please enter a number");
                    int.TryParse(Console.ReadLine(), out int number);
                    System.Console.WriteLine("you enter "+ number);
                    #endregion

            #region ex2:
            // 2- Write C# program that converts a string to an integer, but the string contains non-numeric characters.
            // Explain what will happen by using Convert, Parse, and TryParse.

            // Using Convert
            Console.WriteLine("Please enter your name");
            string? name = Console.ReadLine();
            Console.WriteLine("Hallo "+name);
            Console.WriteLine("Please enter your number "+ name);
            int num1 = Convert.ToInt32(Console.ReadLine());
             Console.WriteLine( "ok your number "+ num1 +" "+ name);
            Console.WriteLine("Please enter your salary " + name);
            double salary1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("your salary = "+ salary1);
            // When using Convert:
            // If the input can't be converted, it throws an exception.
            // If the value is null, it returns 0.

            // Using Parse
            Console.WriteLine("Please enter your number");
            int num2 = int.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("ok your number " + num2);
            Console.WriteLine("Please enter your salary:");
            double salary2 = double.Parse(Console.ReadLine() ?? "0");
            Console.WriteLine("your salary = "+ salary2);
            // When using Parse:
            // If the input can't be converted, it throws an exception.
            // If the value is null, it throws an exception.

            // Using TryParse
            Console.WriteLine("Please enter your number");
            int.TryParse(Console.ReadLine() ?? "0", out int num3);
             Console.WriteLine("ok your number " + num3);
            Console.WriteLine("Please enter your salary");
            double.TryParse(Console.ReadLine() ?? "0", out double salary3);
             Console.WriteLine("your salary = "+ salary3);
            // When using TryParse:
            // It never throws an exception.
            // Returns true if successful, false otherwise.

            #endregion

           #region ex3:
            // 3- Write C# program that performs a simple arithmetic operation with floating-point numbers
            // And mention what will happen
            Console.WriteLine("Please enter number of value_1");
            double.TryParse(Console.ReadLine() ?? "0", out double value_1);
             Console.WriteLine("Please enter number of value_2");
            double.TryParse(Console.ReadLine() ?? "0", out double value_2);
            double result = value_1 + value_2 ;
            System.Console.WriteLine("sum tow value at double DataType = " + result );
             // هنا الدبل بيشيل ١٦،١٥ ديجيت في المطلق عشان بيستوعب ٦٤ بت
            // ولكن الفلوت بيشيل ٧،٨ ديجيت في المطلق عشان بيستوعب ٣٢ بت
           // ولكن الديسمل بيشيل ٢٩،٢٨ ديجيت في المطلق عشان بيستوعب ١٢٨ بت

            #endregion

        #region ex4:
        //4-Write C# program that Extract a substring from a given string.
        string hh = "Hallo world";
       // System.Console.WriteLine(substring(hh,2,3));
     #endregion
   
        #region ex5: implicit casting & explicit casting
        
        //implicit casting:
        int number = 22;  //4 byte
        double num = number; //8byte
        System.Console.WriteLine(num);  //22 becouse this implicit casting
        number = 44;
        System.Console.WriteLine(num);  //22 not be 44
        
          // explicit casting:
        long value1 = 2000000000000000000; //8byte
        int value2 = int(value1); //4byte 
        System.Console.WriteLine(value2); //crashing becouse this explicit casting
    
        #endregion
       
        #region ex6: reference type
        //6-Write C# program that Assigning 
        // one reference type variable to another 
        // and modifying the object through one 
        // variable and mention what will happen
        
        Car c1;
        // declare reference from type car 'c1' reference null
        //clr will allocate 4 byte in stack 1/0 byte will be allocated in heap
        //c1 will refere to instance from car
        c1 = new Car();
        System.Console.WriteLine(c1.x);
        //cr will allocate 8 byte at heap 
        //intallize bytes with default value = 0 
        //assign 'c1' to allocated object 
        System.Console.WriteLine(c1.y);
        Car c2 = new Car() { x = 66, y = 44 };
        //declare refernce from type car'c2' 
        //clr will allocate 4 byte at stack 
        //clr will allocate 8 byte in heap 
        //intallize bytes with default value
        System.Console.WriteLine(c2.x);
        System.Console.WriteLine(c2.y);
        c2 = c1;
        System.Console.WriteLine("after change:");
        System.Console.WriteLine(c1.x); //0
        System.Console.WriteLine(c1.y); //0
        System.Console.WriteLine(c2.x); //0
        System.Console.WriteLine(c2.y); //0

        #endregion

    
        #region ex7: string interpolation & String Concatenation
        //7-Write C# program that take two 
        // string variables and print them as one variable 

        string Fname = "waad";
        string Lname = "ahmed";
        System.Console.WriteLine("by String Concatenation:");
        System.Console.WriteLine("name:" + Fname + " " + Lname);
        System.Console.WriteLine("by string interpolation:");
        System.Console.WriteLine($"name:{Fname} {Lname}");
    #endregion
    
        #region ex8: 
        //8-Write a program that calculates
        //  the simple interest given the 
        // principal amount, rate of interest, 
        // and time. The formula for simple 
        // interest is Interest = (principal * rate * time ) /100.
        
        System.Console.WriteLine("Please enter a principal amount");
        double.TryParse(Console.ReadLine() ?? "0", out double principal);
        System.Console.WriteLine("Please enter a rate of interest");
        double.TryParse(Console.ReadLine() ?? "0", out double rate);
        System.Console.WriteLine("Please enter a time");
        int.TryParse(Console.ReadLine() ?? "0", out int time);
        double result = (principal * rate * time) / 100;
        System.Console.WriteLine($"result = {result}");
    #endregion
    

        #region ex9:
        //9-Write a program that calculates
        // the Body Mass Index (BMI) given a 
        // person's weight in kilograms and height
        //  in meters. The formula for BMI is
        // BMI = (Weight)/(Height*Height)
        System.Console.WriteLine("to calculates the Body Mass Index (BMI) Please enter your Weight");
        double.TryParse(Console.ReadLine(), out double Weight);
        System.Console.WriteLine("Please enter your Height");
        double.TryParse(Console.ReadLine(), out double Height);
        double bmi =(Weight)/(Height * Height);
        System.Console.WriteLine($"the Body Mass Index (BMI) = {bmi}");
        



    #endregion
    
        #region ex10
        //10-	Write a program that uses the ternary 
        // operator to check if the temperature is too hot,
        //  too cold, or just good. Assign the result in a
        //  variable then display the result. Assume that
        //  below 10 degrees is "Just Cold", above 30 degrees 
        // is "Just Hot", and anything else is "Just Good".

        System.Console.WriteLine("Please enter the ternary operator to check the temperature");
        double.TryParse(Console.ReadLine() ?? "0", out double temperature);
        if (temperature < 10)
        {
            System.Console.WriteLine("Just Cold");
        }
        else if (temperature > 30)
        {
            System.Console.WriteLine("Just Hot");
        }
        else
        {
            System.Console.WriteLine("Just Good");
        }
    #endregion
    
    #region ex13:
   //13-	Which of the following statements is correct
   //  about the C#.NET code snippet given below?
    int d;
    d = Convert.ToInt32( !(30 < 20)); // the code reports an error if ! is replaced by Not.
    System.Console.WriteLine(d); //A value 1 will be assigned to d



    #endregion

        #region ex14:
        //14-	Which of the following is the correct 
        // output for the C# code given below? 
        Console.WriteLine(13 / 2 + " " + 13 % 2); //6 1
        // becouse result = 6.5 and by defuld will print only
        //  6 integer not print any number after "."
        //so 13 % 2 = 1 becouse 13 / 2 = 6.5 after " . " 5 
   
    #endregion
    
    #region ex15
     // 15-What will be the output of the C# code given below?
    int num = 1, z = 5;
        if (!(num <= 0))
            Console.WriteLine(++num + z++ + " " + ++z);// 7 7 
            //num = 1+1=2 then print, z =1+5=6 but not print so still = 5 => 2+5 = 7
            // then z = 6+1 =7 so this print 

        else
            Console.WriteLine(--num + z-- + " " + --z); // 5 3
            //num = 1-1=0 then print , z= 1-5=4 but not print so still = 5 =>0+5=5
            //then z = 4-1=3 so this print 
 // PreFix [Increment or decrement and Then Print] ex: ++x or --x
 // PostFix [Print and Then Increment or decrement] ex: x++ or x--

    #endregion
    */
    }

    #region class for ex6: 

    internal class Car
    {
        public int x ;
        public int y;
    }

    #endregion



}
