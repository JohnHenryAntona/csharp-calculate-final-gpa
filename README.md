# csharp-calculate-final-gpa

A C# console application that calculates a student's Grade Point Average (GPA) based on course grades and credit hours.

## Description

This program calculates and displays a detailed academic transcript for a student, including:
1. Individual course information (name, grade, credit hours, grade points)
2. Total credit hours earned
3. Total grade points accumulated
4. Final calculated GPA with precision formatting

The application demonstrates fundamental GPA calculation logic used in academic institutions worldwide, where GPA = Total Grade Points ÷ Total Credit Hours.

## Grade Scale

The program uses a standard 4.0 GPA scale:
- **A** = 4.0 points
- **B** = 3.0 points
- *(Can be extended for C, D, F grades)*

## Sample Student Data

**Student**: Sophia Johnson

| Course | Grade | Credit Hours | Grade Points |
|--------|-------|--------------|--------------|
| English 101 | A (4) | 3 | 12 |
| Algebra 101 | B (3) | 3 | 9 |
| Biology 101 | B (3) | 4 | 12 |
| Computer Science I | B (3) | 4 | 12 |
| Psychology 101 | A (4) | 3 | 12 |

**Total**: 17 credit hours, 57 grade points

## How to Run

```bash
dotnet run
```

## Example Output

```
Student: Sophia Johnson
Course			Grade	Credit Hours	Grade Points
English 101		4	3		12
Algebra 101		3	3		9
Biology 101		3	4		12
Computer Science I	3	4		12
Psychology 101		4	3		12

Final GPA:		3.35
```

## Concepts Demonstrated

- **Variable Declaration**: Organizing related data with descriptive names
- **Arithmetic Operations**: Addition and multiplication for calculations
- **Type Casting**: Converting between int and decimal for precision
- **Decimal Extraction**: Extracting individual digits from decimal numbers
- **String Interpolation**: Formatting output with embedded expressions
- **Tab Formatting**: Using `\t` for aligned console output
- **GPA Calculation Formula**: Grade Points = Credit Hours × Grade Value

## Educational Applications

This pattern is used in:
- Academic management systems
- Student information systems (SIS)
- Grade calculation tools
- Transcript generation
- Academic performance tracking
- Educational dashboards

## Formula Reference

```
GPA = Total Grade Points ÷ Total Credit Hours
Grade Points per Course = Credit Hours × Grade Value
```
