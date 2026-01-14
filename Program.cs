/*
Student GPA Calculator
Calculates a student's Grade Point Average (GPA) based on course grades and credit hours.
Demonstrates academic calculation logic, decimal precision, and formatted transcript output.
GPA Formula: Total Grade Points ÷ Total Credit Hours
*/

// Student information
string studentName = "Sophia Johnson";

// Course names for the academic term
string course1Name = "English 101";
string course2Name = "Algebra 101";
string course3Name = "Biology 101";
string course4Name = "Computer Science I";
string course5Name = "Psychology 101";

// Credit hours for each course (typically 3-4 credits per course)
int course1Credit = 3;
int course2Credit = 3;
int course3Credit = 4;
int course4Credit = 4;
int course5Credit = 3;

// Define grade point values based on standard 4.0 scale
// A = 4.0, B = 3.0 (C, D, F can be added as needed)
int gradeA = 4;
int gradeB = 3;

// Assign letter grade values to each course
// These represent the numeric grade points earned per credit hour
int course1Grade = gradeA;  // English: A
int course2Grade = gradeB;  // Algebra: B
int course3Grade = gradeB;  // Biology: B
int course4Grade = gradeB;  // Computer Science: B
int course5Grade = gradeA;  // Psychology: A

// Calculate total credit hours attempted (sum of all course credits)
int totalCreditHours = course1Credit + course2Credit + course3Credit + course4Credit + course5Credit;

// Calculate total grade points earned (sum of: credit hours × grade value for each course)
int totalGradePoints = 0;
totalGradePoints += course1Credit * course1Grade;  // English grade points
totalGradePoints += course2Credit * course2Grade;  // Algebra grade points
totalGradePoints += course3Credit * course3Grade;  // Biology grade points
totalGradePoints += course4Credit * course4Grade;  // Computer Science grade points
totalGradePoints += course5Credit * course5Grade;  // Psychology grade points

// Calculate GPA as a decimal value (cast to decimal for precision)
// Formula: GPA = Total Grade Points ÷ Total Credit Hours
decimal gradePointAverage = (decimal)totalGradePoints / totalCreditHours;

// Extract individual digits from GPA for formatted display (e.g., 3.35)
int leadingDigit = (int)gradePointAverage;                    // Gets the whole number (3)
int firstDigit = (int)(gradePointAverage * 10) % 10;          // Gets first decimal place (3)
int secondDigit = (int)(gradePointAverage * 100) % 10;        // Gets second decimal place (5)

// Display formatted student transcript
Console.WriteLine($"Student: {studentName}");
Console.WriteLine("Course\t\t\tGrade\tCredit Hours\tGrade Points");
Console.WriteLine($"{course1Name}\t\t{course1Grade}\t{course1Credit}\t\t{(course1Grade * course1Credit)}");
Console.WriteLine($"{course2Name}\t\t{course2Grade}\t{course2Credit}\t\t{(course2Grade * course2Credit)}");
Console.WriteLine($"{course3Name}\t\t{course3Grade}\t{course3Credit}\t\t{(course3Grade * course3Credit)}");
Console.WriteLine($"{course4Name}\t{course4Grade}\t{course4Credit}\t\t{(course4Grade * course4Credit)}");
Console.WriteLine($"{course5Name}\t\t{course5Grade}\t{course5Credit}\t\t{(course5Grade * course5Credit)}");

// Display final GPA with custom formatting (X.XX format)
Console.WriteLine($"\nFinal GPA:\t\t{leadingDigit}.{firstDigit}{secondDigit}");