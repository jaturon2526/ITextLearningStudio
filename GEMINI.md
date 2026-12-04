---
description: Project architecture, iText Core 7.2.6 (.NET) invariants, Roslyn scripting rules, and UI conventions for ITextLearningStudio.
---

# ITextLearningStudio Project Rules

## Tech Stack & Package Constraints
- **Target Framework:** `.NET 10` (`ASP.NET Core` Minimal API + Static SPA in `wwwroot/`).
- **PDF Library:** Strictly `itext7` version `7.2.6`.
  - **Do NOT install `itext7.bouncy-castle-adapter`** — it does not exist for 7.2.6 and NuGet resolves `8.0.0`, pulling conflicting `itext7.commons 8.0.0`. `Portable.BouncyCastle` is already bundled with `itext7` 7.2.6.
- **Live Server:** Run via `dotnet watch run --urls http://localhost:5088` (single process serves both API and frontend).

## iText Core 7.2.6 (.NET) API Invariants
- **Thai Font Support:** Standard Helvetica cannot render Thai. Always load bundled `Assets/Fonts/Sarabun-*.ttf` using `PdfEncodings.IDENTITY_H` and `PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED`. Never reuse a `PdfFont` instance across different `PdfDocument` instances.
- **Digital Signing (`PdfSigner.SignDetached`):** In iText 7.2.6 .NET, `IExternalDigest` / `BouncyCastleDigest` do **not** exist. Call:
  `signer.SignDetached(pks, chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);`
- **Canvas Watermarks:** The 7-argument `Canvas.ShowTextAligned(..., pageNumber, ...)` overload requires `new Paragraph(text)` as the first argument, not a bare `string`.
- **Stream Flushing Before Re-reading:** When chaining PDF generation into `PdfReader` (for Decrypt or Digital Sign), close/dispose `Document`, `PdfDocument`, and `PdfWriter` **before** calling `memoryStream.ToArray()`; otherwise iText throws `Trailer not found`.
- **Thai Text in Digital Signatures & AcroForms:** Default signature appearance uses Helvetica (drops Thai characters). Always call `SetLayer2Font(CreateThaiFont())` on `PdfSignatureAppearance` and pass `thaiFont` into `form.GetField(name).SetValue(value, thaiFont, size)` before `FlattenFields()`.
- **Multi-Signing (Sequential Signatures):** Always use `new StampingProperties().UseAppendMode()`, `PdfSigner.NOT_CERTIFIED`, unique field names, and a fresh `PdfFont` per `PdfSigner` so previous signatures remain valid.
- **Thai QR Codes (`BarcodeQRCode`):** Pass `new Dictionary<EncodeHintType, object> { { EncodeHintType.CHARACTER_SET, "UTF-8" } }` (from `iText.Barcodes.Qrcode`); without it, Thai text encodes as `????`.
- **Watermarks (Over vs Behind):** Use `page.NewContentStreamAfter()` for foreground watermarks and `page.NewContentStreamBefore()` for background watermarks behind text/boxes.

## Roslyn C# Script Rules (`CurriculumRepository.cs` & `RoslynRunnerService.cs`)
- **No Top-Level `using var`:** Roslyn C# Scripting rejects top-level `using var x = ...;` with `CS1002: ; expected`. Use `var ms = new MemoryStream();` or block-scoped `using (var x = ...) { ... }` in all lesson, quiz starter, and solution scripts.
- Every runnable script must return `byte[]` (e.g. `return ms.ToArray();`).
- Available globals from `PdfScriptGlobals`: `CreateThaiFont()`, `CreateThaiBoldFont()`, `CreateThaiItalicFont()`, `CreateThaiBoldItalicFont()`, `FontRegularPath`, `SampleLogoPath`, `SampleSignaturePath`, `DemoP12Path`, `DemoP12Password`, `GetActiveP12Bytes()`, `GetActiveP12Password()`.
- **Avoid `Path` Ambiguity:** In `RoslynRunnerService.cs` and scripts, qualify `System.IO.Path` when `iText.Kernel.Geom` is imported (because `iText.Kernel.Geom.Path` exists).

## Frontend Conventions (`wwwroot/`)
- Maintain the 2-column layout: Left Sidebar (`บทเรียนหลัก`, `แบบทดสอบ`, `เฉลย`) + Right Split Playground (Editor + Live PDF Preview `<iframe>`).
- Keep **Monaco Editor** configured with `language: 'csharp'` and theme sync (`vs-dark` / `vs`) so C# syntax highlighting matches VS Code.
- Keep **Quill Rich Text Editor** synced with `/api/pdf/richtext` and `/api/pdf/richtext/code`.
