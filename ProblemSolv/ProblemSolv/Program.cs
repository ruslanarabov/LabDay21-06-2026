#region ifTasks

#region Day

// Console.WriteLine("Please enter day number:");
// string day = Console.ReadLine();
//
// switch (day)
// {
//     case "1":
//         Console.WriteLine("Monday");
//         break;
//     case "2":
//         Console.WriteLine("Tuesday");
//         break;
//     case "3":
//         Console.WriteLine("Wednesday");
//         break;
//     case "4":
//         Console.WriteLine("Thursday");
//         break;
//     case "5":
//         Console.WriteLine("Friday");
//         break;
//     case "6":
//         Console.WriteLine("Saturday"); 
//         break;
//     case "7":
//         Console.WriteLine("Sunday");
//         break;
//     default:
//         Console.WriteLine("Invalid day number");
//         break;
// }

#endregion

#region Tempratur
// 1. Temperatur Təsnifatı
//     Selsi ilə temperatur qəbul edən funksiya yaz. Dəyərə görə uyğun sözü qaytarsın:
//     ● 0-dan aşağı → "Freezing"
//     ● 0–15 → "Cold"
//     ● 16–25 → "Moderate"
//     ● 25-dən yuxarı → "Hot"

// Console.WriteLine("Please enter temperature in Celsius:");
// var temperature = double.Parse(Console.ReadLine());
// if (temperature <= 0)
// {
//     Console.WriteLine("Celsius is Freezing!");
// }
// else if (temperature <= 15 )
// {
//     Console.WriteLine("Celsius is too Cold!");
// }
// else if (temperature <= 15 )
// {
//     Console.WriteLine("Celsius is Too Hot!");
// }
// else if (temperature <= 25)
// {
//     Console.WriteLine("Moderate!");
// }
// else
// {
//     Console.WriteLine("Temperature is invalid!");
// }
//

#endregion

#region Symbol Classification
// 2. Simvol Təsnifatı
//     Tək bir simvol qəbul edən funksiya yaz. Simvolun növünə görə qaytarsın:
//     ● Rəqəmdirsə (0–9) → "Digit"
//     ● Böyük hərfdirsə (A–Z) → "Uppercase"
//     ● Kiçik hərfdirsə (a–z) → "Lowercase"
//     ● Başqa hər şey üçün → "Special"
// Console.WriteLine("Please enter symbol:");
// var symbol = Console.ReadLine();
// if (char.IsDigit(symbol[0]))
// {
//     Console.WriteLine("Symbol is Digit");
// }
// else if (char.ToUpper(symbol[0]) == symbol[0] && char.IsLetter(symbol[0]))
// {
//     Console.WriteLine("Symbol is Uppercase  Letter");
// }
// else if (char.ToLower(symbol[0]) == symbol[0] && char.IsLetter(symbol[0]))
// {
//     Console.WriteLine("Symbol is a Lowercase  Letter");
// }
// else
// {
//     Console.WriteLine("Symbol is Special");
// }


#endregion

#region Divisibility Checker
// 3. Bölünmə Yoxlayıcısı (Divisibility Checker)
// İki ədəd (bölünən və bölən) qəbul edən funksiya yaz. Birinci ədəd ikinciyə qalıqsız
// bölünürsə "Divisible", əks halda "Not divisible" qaytarsın.
//     Input: 20, 5
// Output: "Divisible"
// İpucu: qalıq operatoru ilə yoxla — eded % bolen == 0 olarsa bölünür.

// Console.WriteLine("Please enter the dividend:");
// var dividend = int.Parse(Console.ReadLine());
// Console.WriteLine("Please enter the divisor:");
// var divisor = int.Parse(Console.ReadLine());
// if (dividend % divisor == 0)
// {
//     Console.WriteLine("Divisible");
// }
// else
// {
//     Console.WriteLine("Not divisible");
// }
#endregion

#region FizzBuzz
// Bir ədəd qəbul edən funksiya yaz. Ədədin 3-ə və 5-ə bölünmə vəziyyətini yoxlasın:
//     ● Həm 3-ə, həm də 5-ə bölünürsə → "FizzBuzz"
//     ● (genişləndirmə) yalnız 3-ə bölünürsə → "Fizz"
//     ● (genişləndirmə) yalnız 5-ə bölünürsə → "Buzz"
// Input: 15
//
// Output: "FizzBuzz"
// İpucu: "həm 3-ə həm 5-ə bölünür" = 15-ə qalıqsız bölünür (3 və 5-in ortaq bölünəni 15-dir).

// Console.WriteLine("Please enter a number between 1 and 100");
// var input = Console.ReadLine();
// if (double.TryParse(input, out var number) && number >= 1 && number <= 100)
// {
//     if (number % 3 == 0 && number % 5 == 0)
//     {
//         Console.WriteLine("FizzBuzz");
//     }
//     else if (number % 3 == 0)
//     {
//         Console.WriteLine("Fizz");
//     }
//     else if (number % 5 == 0)
//     {
//         Console.WriteLine("Buzz");
//     }
// }
// else
// {
//     Console.WriteLine("Invalid input. Please enter a number between 1 and 100.");
// }
#endregion

#region Special Ending
// 5. Xüsusi Ədəd (Son Rəqəm)
// Bir tam ədəd qəbul edən funksiya yaz. Ədədin son rəqəminə baxsın:
//     ● Son rəqəmi 7-dirsə → "Xususi eded"
//     ● Əks halda → "Adi eded"
// Input: 27 → Output: "Xususi eded"
// Input: 40 → Output: "Adi eded"
// İpucu: son rəqəmi tapmaq üçün eded % 10 işlət; nəticə 7 olarsa, son rəqəm 7-dir.

// Console.WriteLine("Enter your number: ");
// var input = Console.ReadLine();
// if (double.TryParse(input, out double number))
// {
//     if (number % 10 == 7)
//     {
//         Console.WriteLine("Special digit");
//     }
//     else if (number % 10 != 7)
//     {
//         Console.WriteLine("Ordinary digit");
//     }
// }
// else
// {
//     Console.WriteLine("Invalid input");
// }
//
//     
#endregion

#region TicketCheck
// Bilet Qiyməti Hesablayıcısı (Ticket Price)
// Yaşa görə bilet qiymətini hesablayan funksiya yaz:
//     ● 0–3 yaş: Pulsuz (0)
//     ● 4–12 yaş: $10
//     ● 13–64 yaş: $20
//     ● 65+ yaş: $15
// İkinci parametr boolean olsun (həftəsonu?). Həftəsonudursa (true), son qiymətə 50%
//     əlavə (surcharge) hesablanır.
//     Input: 25, true
// Output: 30 (20 + 20×0.5 = 30)
// Console.WriteLine("Please enter your age: ");
// var ageInput = Console.ReadLine();
// Console.WriteLine("Weekend or weekday?: ");
// var weekdayInput = Console.ReadLine();
// if (double.TryParse(ageInput, out double age))
// {
//     if (age <= 3)
//     {
//         Console.WriteLine("Free");
//     }
//     else if (age <= 12)
//     {
//         Console.WriteLine("$10");
//     }
//     else if (age <= 64)
//     {
//         Console.WriteLine("$20");
//     }
//     else if (age <= 65)
//     {
//         Console.WriteLine("$15");
//     }
//     else
//     {
//         Console.WriteLine("Invalid age");
//     }
//     if (weekdayInput == "Weekend")
//     {
//         Console.WriteLine($"Surcharge: 50% {ageInput + ageInput * 0.5 } ");
//     }
// }

#endregion

#region Year
// Uzun İl Yoxlayıcısı
//     Bir il qəbul edən funksiya yaz və ilin "uzun il" olub-olmadığını müəyyən et.
//     Bir il uzun ildir əgər:
//     ● il 4-ə bölünürsə VƏ 100-ə bölünmürsə,
//     ● VƏ YA il 400-ə bölünürsə.
//     Yəni 100-ə bölünən illər istisnadır — onlar yalnız eyni zamanda 400-ə də bölündükdə
// uzun ildir. Uzun il olarsa "Uzun il", olmazsa "Uzun il deyil" qaytar.
//     Input: 2024 → Output: "Uzun il"
// Input: 1900 → Output: "Uzun il deyil" (100-ə bölünür, 400-ə yox)
// Input: 2000 → Output: "Uzun il" (400-ə bölünür)
// İpucu: şərtləri && (və) və || (və ya) operatorları ilə birləşdir.

// Console.WriteLine("Please enter a year.");
// var year = Console.ReadLine();
// if (int.TryParse(year, out int yearResult))
// {
//     if(yearResult % 4 == 0 && yearResult % 100 != 0 || yearResult % 400 == 0)
//     {
//         Console.WriteLine("Long year");
//     }
//     else
//     {
//         Console.WriteLine("Not a long year");
//     }
// }
// else
// {
//     Console.WriteLine("Invalid input");
// }

#endregion

#region Calculator
// Sadə Kalkulyator
// İki ədəd və bir əməl işarəsi (+, −, *, /) qəbul edən funksiya yaz. İşarəyə uyğun nəticəni
//     hesablayıb qaytarsın.
//
//     Tələ: əgər bölmə əməlidirsə və bölən 0-dırsa, hesablama aparma — "Sıfıra bölmə
// olmaz" mesajını qaytar.
// Input: 8, 2, "+" → Output: 10
// Input: 8, 2, "/" → Output: 4
// Input: 8, 0, "/" → Output: "Sıfıra bölmə olmaz"
// İpucu: əvvəlcə işarəni if/else if ilə yoxla; bölmə halında böləni 0-a qarşı yoxla.
// Console.WriteLine("Please enter the first number:");
// var firstInput = Console.ReadLine();
// Console.WriteLine("Please enter the second number:");
// var secondInput = Console.ReadLine();
// Console.WriteLine("Please enter the operator (+, -, *, /):");
// var operatorInput = Console.ReadLine();
// if (!double.TryParse(firstInput, out double firstNumber) && !double.TryParse(secondInput, out double secondNumber))
// {
//     Console.WriteLine("Invalid input. Please enter valid numbers.");
//     switch (operatorInput)
//     {
//         case "+":
//             Console.WriteLine($"Result: {firstNumber + secondNumber}");
//             break;
//         case "-":
//             Console.WriteLine($"Result: {firstNumber - secondNumber}");
//             break;
//         case "*":
//             Console.WriteLine($"Result: {firstNumber * secondNumber}");
//             break;
//         case "/":
//             if (secondNumber == 0)
//             {
//                 Console.WriteLine("Division by zero is not allowed.");
//             }
//             else
//             {
//                 Console.WriteLine($"Result: {firstNumber / secondNumber}");
//             }
//             break;
//         default:
//             Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
//             break;
//     }
// }
// else
// {
//     Console.WriteLine("Invalid input. Please enter valid numbers.");
// }

    
#endregion

#region BiggestNumber
// 9. Üç Ədədin Ən Böyüyü
//     Üç ədəd qəbul edən funksiya yaz və ən böyüyünü qaytar. max() funksiyasından
// İSTİFADƏ ETMƏDƏN, yalnız iç-içə şərtlərlə tap.
//     Bərabər hallar da düzgün işləməlidir (məsələn iki ədəd eyni və ən böyükdürsə).
//     Input: 7, 12, 9 → Output: 12
// Input: 5, 5, 3 → Output: 5
// İpucu: birinci ədədi qalan ikisi ilə müqayisə et; deyilsə ikinciyə keç və s.

// Console.WriteLine("Please enter a number: ");
// var input1 = Console.ReadLine();
// Console.WriteLine("Please enter second number: ");
// var input2 = Console.ReadLine();
// Console.WriteLine("Please enter third number: ");
// var input3 = Console.ReadLine();
// if (double.TryParse(input1, out var result1)
//     && double.TryParse(input2, out var result2)
//     && double.TryParse(input3, out var result3))
// {
//     if (result1 >= result2 && result1 >= result3)
//     {
//         Console.WriteLine($"The biggest number is: {result1}");
//     }
//     else if (result2 >= result1 && result2 >= result3)
//     {
//         Console.WriteLine($"The biggest number is: {result2}");
//     }
//     else
//     {
//         Console.WriteLine($"The biggest number is: {result3}");
//     }
// }
// else
// {
//     Console.WriteLine("Please enter a number: ");
// }



#endregion

#region ForLoop

// Console.WriteLine("Please enter a number: ");
// var input = Console.ReadLine();
// if (int.TryParse(input, out int number))
// {
//     int sum = 0;
//     for (int i = 1; i <= number; i += 2)
//     {
//         Console.WriteLine($"Current number is: {i}");
//         sum ++;
//     }
//     Console.WriteLine($"Sum of numbers from 0 to {number - 1} is: {sum}");
// }
// else
// {
//     Console.WriteLine("Invalid input. Please enter a valid number.");
// }
#endregion

#endregion

#region whileTask

#region 1. 1 den N eqeder

// 1-dən N-ə qədər olan bütün ədədlərin cəmini hesablayan funksiya yaz.
//     Input: 5
// Output: 15 (1+2+3+4+5)
// İpucu: dövr içində cəm dəyişəninə hər ədədi əlavə et.

// while (true)
// {
//     Console.WriteLine("Please enter a number.");
//     string input = Console.ReadLine();
//     if (int.TryParse(input, out int number))
//     {
//         int sum = 0;
//         for (int i = 0; i <= number; i++)
//         {
//             sum += i;
//         }
//         Console.WriteLine($"Sum: {sum}");
//     }
//     else
//     {
//         Console.WriteLine("Invalid input.");
//     }
// }

#endregion

#region 6. 0-a Qədər Cəm (while)
// 6. 0-a Qədər Cəm (while)
// İstifadəçi 0 daxil edənə qədər ardıcıl ədədləri oxuyan funksiya yaz. Oxunan bütün
// ədədlərin cəmini hesablayıb, 0 daxil edildikdə nəticəni qaytar.
// 0 cəmə daxil edilmir — o, sadəcə dövrü dayandırma siqnalıdır.
//     Input: 3, 5, 2, 0
// Output: 10 (3+5+2)
// İpucu: while dövründən istifadə et; hər addımda daxil edilən ədədi yoxla — 0-dırsa dayandır.

// while(true)
// {
//     Console.WriteLine("Please enter a number (0 to stop):");
//     string input = Console.ReadLine();
//     if (int.TryParse(input, out int number))
//     {
//         if (number == 0)
//         {
//             break;
//         }
//         int sum = 0;
//          for (int i = 0; i <= number; i++)
//          {
//              sum += i;
//          }
//          Console.WriteLine($"Sum: {sum}");
//     }
//     else
//     {
//         Console.WriteLine("Invalid input. Please enter a valid number.");
//     }
// }

#endregion

#region Palidrom
// 7. Palindrom Ədəd
//     Verilmiş ədədin palindrom olub-olmadığını yoxlayan funksiya yaz. Palindrom — soldan
//     sağa və sağdan sola eyni oxunan ədəddir.
//     Palindromdursa true, deyilsə false qaytar.
//     Input: 12321 → Output: true
// Input: 12345 → Output: false
// İpucu: ədədin tərsini düzəlt (son rəqəmləri ayırıb yenidən düz) və orijinalla müqayisə et; son
//     rəqəmi ayırmaq üçün % 10, qalanı üçün / 10 işlət.


// while (true)
// {
//     Console.WriteLine("Enter your number:");
//     var input = Console.ReadLine();
//     if (int.TryParse(input, out int number))
//     {
//         int reverse = 0;
//         if (number % 10 == 1)
//         {
//             Console.WriteLine("true: Palidrom");
//         }
//         else
//         {
//             Console.WriteLine("false: Not Palidrom");
//             
//         }
//     }
//     else
//     {
//         Console.WriteLine("false: Enter an integer:");
//     }
//     
// }

// axirinci kod sehvdir

#endregion

//axirinci kod sehvdir palidrom olan

#endregion