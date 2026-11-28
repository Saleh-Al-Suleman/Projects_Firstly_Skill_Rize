# C# Core Algorithms & Problem Solving (Skill Rize)

A collection of 10 console applications written in C# (.NET) focusing on algorithmic problem-solving, string parsing, in-place array manipulation, and input validation.

## Overview

This repository serves as a structured log of my solutions to the **Skill Rize** C# practical problem set. Each problem is isolated into its own console project under a single `.NET` solution to maintain clean separation of concerns and independent execution.

## Solution Structure

| Project Directory | Problem Title | Key Techniques | Status |
| :--- | :--- | :--- | :---: |
| [01-Email-Parser](./01-Email-Parser) | Email Parts Analyzer | `IndexOf`, `Substring`, `string.Concat` | Completed |
| [02-Max-Adjacent-Gap](./02-Max-Adjacent-Gap) | Maximum Adjacent Difference | 1D Arrays, `for`, `Math.Max` / `Math.Min` | Completed |
| [03-Digital-Wallet](./03-Digital-Wallet) | Interactive Digital Wallet | State loop (`while`), `switch`, `Math` | Completed |
| [04-Student-ID-Generator](./04-Student-ID-Generator) | Student ID Generator | String arrays, `for`, slicing | Completed |
| [05-Array-Right-Rotation](./05-Array-Right-Rotation) | Right Array Rotation | In-place shifting, nested `while` / `for` | Completed |
| [06-Grades-Statistics](./06-Grades-Statistics) | Class Grades & Statistics | `foreach`, integer division `switch`, `Math` | Completed |
| [07-Password-Validator](./07-Password-Validator) | Attempt-Limited Password Check | Retry loop (`while`), `IndexOf` validation | Completed |
| [08-Word-Occurrence-Counter](./08-Word-Occurrence-Counter) | Word Frequency Counter | Iterative string slicing (`IndexOf`, `Substring`) | Compleated |
| [09-Alternating-Array-Merge](./09-Alternating-Array-Merge) | Alternating Array Merger | Multi-array indexing, parity summation | Completed |
| [10-Invoice-Processor](./10-Invoice-Processor) | Tiered Discount Invoice | Delimiter parsing, `switch`, aggregations | Completed |

## Technical Focus

- **String Parsing & Validation:** Manual tokenization and boundary checking using `IndexOf` and `Substring` without relying on heavy regex overhead.
- **Array Manipulation:** Implementing in-place rotations and interleaved merging while maintaining strict index bounds.
- **Control Flow & Input Safety:** Handling state machines, retry limits, and edge cases (e.g., negative balances, short strings, zero occurrences).

## Getting Started

### Prerequisites
- [.NET SDK](https://microsoft.com) (8.0 or later)
- Visual Studio 2022 or VS Code

### Running a Project
1. Clone the repository:
   ```bash
   git clone https://github.com/Saleh-Al-Suleman/Projects_Firstly_Skill_Rize.git
   cd Projects_Firstly_Skill_Rize
   ```
2. Run any specific exercise using the .NET CLI:
   ```bash
   dotnet run --project 01-Email-Parser
   ```

## Execution & Outputs

> Screenshots and sample console outputs will be added here as each project is implemented and verified.

- **01-Email-Parser:** Validates email format using `IndexOf` and extracts the username, domain, and extension via `Substring`.
   <img width="1121" height="568" alt="Email_Parser" src="https://github.com/user-attachments/assets/4aa0c2c6-0bd9-42ab-b949-56f4ca781338" />

- **02-Max-Adjacent-Gap:** Validates integer inputs using `int.TryParse` in a `do-while` loop, populates a 1D array, and computes the maximum positive difference between adjacent elements using `Math.Max` and `Math.Min`.

   <img width="795" height="512" alt="MaxGap" src="https://github.com/user-attachments/assets/cf2759fd-df1f-4635-a43b-c5315e81ce43" />
   
- **03-Digital-Wallet:** Simulates an interactive wallet starting with a balance of `1000` using a `while` loop and `switch` statement, validating positive amounts and tracking transaction extremes via `Math.Max` and `Math.Min`.

  *Main Screen:*

   <img width="832" height="436" alt="Main_Screen" src="https://github.com/user-attachments/assets/3ad5e9da-ddd1-461d-8d67-b3fdc6fed7bd" />

  *Deposit Screen:*
  
   <img width="921" height="576" alt="Deposit_Screen" src="https://github.com/user-attachments/assets/632376f9-6bb3-4b19-a5d8-b77aa02f0666" />

  *Withdraw Screen:*

   <img width="998" height="462" alt="WithdrawScreen_Fail" src="https://github.com/user-attachments/assets/e314e2c0-1208-4ce2-aebf-01627ad6afe5" />

   <img width="832" height="469" alt="WithdrawScreen_Done" src="https://github.com/user-attachments/assets/db3ebf32-5f38-45cf-b939-d4603a864c6a" />

  *Display Results:*

   <img width="892" height="602" alt="Display_Results" src="https://github.com/user-attachments/assets/e92d3413-9b9b-45c1-9747-665ae02aee30" />

  *End Screen:*

   <img width="716" height="485" alt="EndScreen" src="https://github.com/user-attachments/assets/ec318dbf-1cd1-450b-856a-3c13638ee0da" />

- **04-Student-ID-Generator:** Validates non-empty student names using `string.IsNullOrWhiteSpace`, parses first and last names via `IndexOf` and `Substring`, safely extracts up to 3 prefix characters using `Math.Min`, formats IDs with `string.Concat`, and displays the results in a structured console table.

  <img width="676" height="864" alt="ID_Generator" src="https://github.com/user-attachments/assets/9c0d158e-52ae-4d9c-ae2d-193c42514a80" />

- **05-Array-Right-Rotation:** Validates integer inputs using `int.TryParse`, performs in-place right array rotation over `k` steps using a `while` loop and reverse `for` shifting, and prints the rotated elements via `foreach`.

   <img width="799" height="859" alt="Right_RotationArray" src="https://github.com/user-attachments/assets/451515eb-655e-446c-977c-cc4658a1f7f0" />

- **06-Grades-Statistics:** Validates 8 student grades within `[0-100]`, classifies scores via a `foreach` loop and integer-division `switch`, computes class extremes (`Math.Max`/`Math.Min`) and passing average, and displays a formatted summary table.

   <img width="822" height="724" alt="ClassGrades" src="https://github.com/user-attachments/assets/df281368-2152-4d7a-a12b-2495230f30e9" />

- **07-Password-Validator:** Enforces a 3-attempt limit via a `while` loop, validates minimum length (8), required special characters (`@` or `#`), and absence of spaces using `IndexOf`, and locks the account upon exhausting attempts.

    <img width="1028" height="646" alt="PasswordValidator" src="https://github.com/user-attachments/assets/7aefecb1-2ede-41ff-a482-91bb4b37eb88" />

- **08-Word-Occurrence-Counter:** Validates non-empty sentence and search word inputs, counts word frequency iteratively using a `while` loop with `IndexOf` and `Substring` slicing, and outputs either the total occurrences or `Not Found`.

    <img width="1485" height="306" alt="Word-Occurrence_Counter" src="https://github.com/user-attachments/assets/33f1ed08-5e76-48a9-8f8e-3c491416fd75" />

- **09-Alternating-Array-Merge:** Reads two 4-element integer arrays (`A` and `B`), interleaves them into an 8-element array (`C`) using `for` loop index mapping, prints the merged elements via `foreach`, and calculates even-index and odd-index sums.

    <img width="1013" height="773" alt="Alternating-Array-Merger" src="https://github.com/user-attachments/assets/37706fdf-8240-49d1-a850-9d01ca6ed670" />

- **10-Invoice-Processor:** Validates discount tier selection (`A`, `B`, or `C`) using `char.TryParse` and a `switch` statement, parses `"Name:Price"` product strings via `IndexOf` and `Substring`, formats discounted items with `string.Concat`, and calculates total, highest, and lowest invoice prices using `Math.Max` and `Math.Min` in a structured console table.

    * Status A 
      <img width="946" height="831" alt="StatusA" src="https://github.com/user-attachments/assets/6ada6dbd-554e-4bba-8eab-5f71b9725711" />

    * Status B 
      <img width="1072" height="870" alt="StatusB" src="https://github.com/user-attachments/assets/5f5cf9c0-b960-450c-932c-606385c8f655" />

    * Status C 
      <img width="1012" height="863" alt="StatusC" src="https://github.com/user-attachments/assets/87b30981-e27a-4dd0-941f-adbd7c666dbc" />


