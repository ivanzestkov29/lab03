// Console.WriteLine("Банковский счет");

// double balance = 1000;
// Console.WriteLine($"Начальный баланс: {balance}");

// balance += 500; //пополнение
// Console.WriteLine($"После пополнения на 500: {balance}");

// balance -= 200; //покупка
// Console.WriteLine($"После покупки на 200: {balance}");

// balance *= 1.05; //начисление 5 процентов
// Console.WriteLine($"После деления пополам: {balance}"); 


// Console.WriteLine();
// Console.WriteLine("Постфикс vs префикс");

// int lessonNumber = 1;
// Console.WriteLine($"lessonNumber++ выводит: {lessonNumber++}");
// Console.WriteLine($"После этого lessonNumber = {lessonNumber}");

// int weekNumber = 1;
// Console.WriteLine($"++weekNumber выводит : {++weekNumber}");
// Console.WriteLine($"После этого weekNumber = {weekNumber}");

// Console.WriteLine();
// Console.WriteLine("Практическая ловушка");

// int attempts= 0;
// Console.WriteLine($"Попытка №{++attempts}");
// Console.WriteLine($"Попытка №{++attempts}");
// Console.WriteLine($"Всего попыток: {attempts}");


// Console.WriteLine();
// Console.WriteLine("Операторы");

// double myGrade = 4.6;
// double passingGrade = 4.0;
// int myAge = 20;
// int votingAge = 18;
// bool isPassing = myGrade >= passingGrade;
// bool isExactAge = myAge == votingAge;
// bool canVote = myAge >= votingAge;
// bool isNotFailing = myGrade != 2.0;
// Console.WriteLine($"Балл {myGrade} >= {passingGrade}: {isPassing}");
// Console.WriteLine($"Возраст {myAge} == {votingAge}: {isExactAge} ");
// Console.WriteLine($"Возраст {myAge} >= {votingAge} (может голосовать): (canVote)");
// Console.WriteLine($"Балл {myGrade} != 2.0 (не двойка): {isNotFailing}");


// Console.WriteLine();
// Console.WriteLine("Логические операции");

// bool hasPassingGrade = true;
// bool hasAttendance = false;
// bool hasDebt = true;

// bool canGetScholarship = hasPassingGrade && hasAttendance;
// bool canRetakeExam = hasPassingGrade || hasAttendance;
// bool isDebtFree = !hasDebt;
// Console.WriteLine($"Может получить стипендию (оценка И посещаемость): {canGetScholarship}");
// Console.WriteLine($"Может пересдаьб (оценка ИЛИ посещаемость): {canRetakeExam}");
// Console.WriteLine($"Нет долгов: {isDebtFree}");


// Console.WriteLine();
// Console.WriteLine($"Короткое замыкание");

// bool CheckAndPrint(string label, bool valye) {
//     Console.WriteLine($"  Вычисляются: {label}");
//     return valye;
// }

// Console.WriteLine("Проверяем && (первый операнд false):");
// bool resultAnd = CheckAndPrint("A", false) && CheckAndPrint("B", true);
// Console.WriteLine($"Результат: {resultAnd}");

// Console.WriteLine();
// Console.WriteLine("Проверяем || (первый операнд true):");
// bool resultOr = CheckAndPrint("C", true) || CheckAndPrint("D", false);
// Console.WriteLine($"Результат: {resultOr}");


// Console.WriteLine();
// Console.WriteLine("Приоритет операций");

// int resultNoParens = 2 + 3 * 4;
// int resultWithParens = (2 + 3) * 4;
// Console.WriteLine($"2 + 3 * 4       = {resultNoParens}");
// Console.WriteLine($"(2 + 3) * 4     = {resultWithParens}");
// bool logicResult = 5 > 3 && 2 < 4 || false;
// bool logicResultParens = (5 > 3 && 2 < 4) || false;
// Console.WriteLine($"5>3 && 2<4 || false    = {logicResult}");
// Console.WriteLine($"(5>3 && 2<4) || false  = {logicResultParens}");

// Console.WriteLine();
// Console.WriteLine("Приемная комиссия");

// Console.Write("Введите средний балл аттестата: ");
// double averageGrade = double.Parse(Console.ReadLine());

// Console.Write("Введите баллы за экзамен (0-100): ");
// int examScore = int.Parse(Console.ReadLine());

// Console.Write("Есть льгота? (1 - да, 0 - нет): ");
// int benifitInput = int.Parse(Console.ReadLine());
// bool hasBenefit = benifitInput == 1;
// bool hasGoodCertificate = averageGrade >= 4.0;
// bool hasGoodExam = examScore >= 60;
// bool isEligibleByRules = (hasGoodCertificate && hasGoodExam) || hasBenefit;
// double totalScore = averageGrade * 10;

// Console.WriteLine();
// Console.WriteLine("Результат");
// Console.WriteLine($"Хороший аттестат (>= 4.0): {hasGoodCertificate}");
// Console.WriteLine($"Хороший экзамен (>= 60): {hasGoodExam}");
// Console.WriteLine($"Льгота: {hasBenefit}");
// Console.WriteLine($"Проходит по правилам: {isEligibleByRules}");
// Console.WriteLine($"Итоговый былл: {totalScore}");


// Console.WriteLine("Введите целое число");
// int number = int.Parse(Console.ReadLine());

// bool isEven = number % 2 == 0;

// Console.WriteLine(isEven);


// int x = 5;

// Console.WriteLine(x++ + 2);
// x = 5;
// Console.WriteLine(++x + 2);

// x = 3;
// Console.WriteLine(x++ * 2);
// x = 3;
// Console.WriteLine(++x * 2);

// x = 10;
// int y = x++;
// Console.WriteLine(y);

// x = 10;
// y = ++x;
// Console.WriteLine(y);


// Console.WriteLine("Введите сумму покупки:");
// double sum = double.Parse(Console.ReadLine());

// Console.WriteLine("Есть карта кдиента? (1 - да, 0 - нет)");
// bool card = int.Parse(Console.ReadLine()) == 1;

// Console.WriteLine("Введите количество товаров:");
// int count = int.Parse(Console.ReadLine());

// bool sumChek = sum >= 3000;
// bool countCheck = count >= 3;

// bool eligibleForDiscount = (sumChek && countCheck) || card;

// Console.WriteLine("Сумма от 3000: " + sumChek);
// Console.WriteLine("Товаров от 3:" +countCheck);
// Console.WriteLine("Наличие карты: " + card);
// Console.WriteLine("Доступна скидка:" + eligibleForDiscount);
