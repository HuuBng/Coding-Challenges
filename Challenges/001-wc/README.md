# CSWC - C# Word Count

My C# implementation of the Unix `wc` (word count) command-line utility for coding challenges on 
https://codingchallenges.fyi/challenges/challenge-wc

## Features

- **Byte Count** (`-c`): Count the number of bytes in a file
- **Line Count** (`-l`): Count the number of lines in a file
- **Word Count** (`-w`): Count the number of words in a file
- **Character Count** (`-m`): Count the number of characters in a file
- **All Stats**: When no specific option is provided, displays line count, word count, and byte count

## Installation

1. Clone or download the source code

2. Build the project using .NET CLI:

   ```bash
   dotnet build
   ```

3. Run the executable or use `dotnet run`

## Usage

### Basic Syntax

```bash
cswc [OPTIONS] --file <filepath>
```

### Examples

Count bytes in a file:

```bash
cswc -c --file test.txt
```

Count lines in a file:

```bash
cswc -l --file example.txt
```

Count words in a file:

```bash
cswc -w --file example.txt
```

Count characters in a file:

```bash
cswc -m --file example.txt
```

Show all statistics (lines, words, bytes):

```bash
cswc --file example.txt
```

### Sample Output

```bash
# Byte count
1024 example.txt

# Line count  
50 example.txt

# Word count
200 example.txt

# Character count
1000 example.txt

# All statistics (default)
50 200 1024 example.txt
```

## Command Options

| Option   | Description                       |
| -------- | --------------------------------- |
| `-c`     | Output the number of bytes        |
| `-l`     | Output the number of lines        |
| `-w`     | Output the number of words        |
| `-m`     | Output the number of characters   |
| `--file` | Specify the input file (required) |

## Requirements

- .NET 6.0 or later
- System.CommandLine package

## Dependencies

This project uses the `System.CommandLine` library for command-line argument parsing and handling.