# C# Core Algorithms & Problem Solving (Skill Rize)

A collection of 10 console applications written in C# (.NET) focusing on algorithmic problem-solving, string parsing, in-place array manipulation, and input validation.

## Overview

This repository serves as a structured log of my solutions to the **Skill Rize** C# practical problem set. Each problem is isolated into its own console project under a single `.NET` solution to maintain clean separation of concerns and independent execution.

## Solution Structure

| Project Directory | Problem Title | Key Techniques | Status |
| :--- | :--- | :--- | :---: |
| [01-Email-Parser](./01-Email-Parser) | Email Parts Analyzer | `IndexOf`, `Substring`, `string.Concat` | Completed |
| [02-Max-Adjacent-Gap](./02-Max-Adjacent-Gap) | Maximum Adjacent Difference | 1D Arrays, `for`, `Math.Max` / `Math.Min` | Completed |
| [03-Digital-Wallet](./03-Digital-Wallet) | Interactive Digital Wallet | State loop (`while`), `switch`, `Math` | Pending |
| [04-Student-ID-Generator](./04-Student-ID-Generator) | Student ID Generator | String arrays, `for`, `foreach`, slicing | Pending |
| [05-Array-Right-Rotation](./05-Array-Right-Rotation) | Right Array Rotation | In-place shifting, nested `while` / `for` | Pending |
| [06-Grades-Statistics](./06-Grades-Statistics) | Class Grades & Statistics | `foreach`, integer division `switch`, `Math` | Pending |
| [07-Password-Validator](./07-Password-Validator) | Attempt-Limited Password Check | Retry loop (`while`), `IndexOf` validation | Pending |
| [08-Word-Occurrence-Counter](./08-Word-Occurrence-Counter) | Word Frequency Counter | Iterative string slicing (`IndexOf`, `Substring`) | Pending |
| [09-Alternating-Array-Merge](./09-Alternating-Array-Merge) | Alternating Array Merger | Multi-array indexing, parity summation | Pending |
| [10-Invoice-Processor](./10-Invoice-Processor) | Tiered Discount Invoice | Delimiter parsing, `switch`, aggregations | Pending |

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
