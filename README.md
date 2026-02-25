# DSA Cipher (C# WinForms)

Educational Windows Forms application for generating key pairs, signing files, and verifying signatures.

Date of dev: 2024

## Overview

This project provides a GUI for:

- generating two random probable primes (`p`, `q`)
- calculating key parameters (`n`, `phi(n)`, public key, private key)
- exporting/importing keys in `.pub`/`.priv` formats
- creating a signature with SHA3-512 and packaging it with a file into a ZIP archive
- validating a signature from the archive

It is designed for learning and experimentation, not production security.

## Tech Stack

- C#
- .NET Framework 4.7.2
- Windows Forms
- `System.Numerics.BigInteger`
- `BouncyCastle` (SHA3-512)

## Project Structure

```text
DSA_cipher.sln
DSA_cipher/
  Program.cs
  Form1.cs
  Form1.Designer.cs
  Functions.cs
  GlobalVariables.cs
  DSA_cipher.csproj
```

## Build and Run

### Visual Studio

1. Open `DSA_cipher.sln`.
2. Restore NuGet packages (if prompted).
3. Build and run the `DSA_cipher` project.

### Command Line

```bash
nuget restore DSA_cipher.sln
msbuild DSA_cipher.sln /p:Configuration=Release
```

Executable output is placed in:

```text
DSA_cipher/bin/Release/
```

## How to Use

1. Generate or enter prime values (`p`, `q`) and click **Check**.
2. Export keys (optional) or import existing `.pub`/`.priv` keys.
3. For signing, choose a file and save the resulting ZIP archive.
4. For validation, open the ZIP archive and run signature check.

## Limitations

- Intended for educational use only.
- No hardened key management or secure storage.
- Uses global mutable state for key parameters.

## License

MIT License. See [LICENSE](LICENSE).
