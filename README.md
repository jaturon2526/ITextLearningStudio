# iText Core 7.2.6 Learning Studio (.NET 10)

เว็บแอปพลิเคชันสำหรับเรียนรู้และฝึกปฏิบัติ **iText Core 7.2.6 (C# / .NET 10)** แบบโต้ตอบได้ รันง่ายในคำสั่งเดียวเหมือน Live Server

## ฟีเจอร์หลัก
- **50 บทเรียน 7 โมดูล** ครอบคลุมครบทุกโมดูลของ `itext7 7.2.6` (`kernel`, `layout`, `io`, `forms`, `barcodes`, `sign`, `svg`, `pdfa`) + `pdfCalligraph`:
  - **Module 1 (Typography — 8 บท):** Font (ภาษาไทย Sarabun), Text, Paragraph, Alignment, LineSeparator & TabStops, Text Effects (`STROKE`/`FILL_STROKE`/Skew/Badge), Multi-Column (`ColumnDocumentRenderer`), Thai Shaping Showcase (`pdfCalligraph`)
  - **Module 2 (Layout — 7 บท):** DIV, Header, Footer (หน้า X จาก Y), Page Size (A4, Landscape, A5, Custom 80mm), Fixed Positioning, Page Background & Certificate, Fixed Bottom Payment Slip & Auto-Overflow
  - **Module 3 (Tables — 6 บท):** Table, Column, Row, Cell, Merge Cell (`rowspan`, `colspan`), Multi-Page Large Table & Nested Table
  - **Module 4 (Security — 5 บท):** Encrypt (AES-256), Encrypt Permission (`ZapfDingbats` + Bitwise flags), Decrypt, Watermark (เหนือข้อความ / หลังข้อความ), Image Watermark & Rubber Stamp
  - **Module 5 (Digital Sign — 4 บท):** Digital Sign with `.p12` (รูป + ฟอนต์ไทย + เหตุผล/ตำแหน่ง + Lock), Multi-Sign (3 คนต่อเนื่อง), Verify Digital Signature (`SignatureUtil`), Custom Layer2 Signature Card (+ QR ในกรอบ)
  - **Module 6 (Media, Graphics & Barcodes — 9 บท):** Image, List & Nested List, Link & Bookmark (Outline), PDF Annotations (Sticky Note & Highlight), QR Code ภาษาไทย (UTF-8) & Barcode 128, QR มีโลโก้ตรงกลาง & Multi-Barcodes (EAN-13/Code39/PDF417), Vector Graphics Gallery 6 แบบ, PDF Template Overlay, SVG Vector to PDF (`itext.svg`)
  - **Module 7 (Advanced — 11 บท):** Interactive AcroForm, Fill & Flatten AcroForm, Merge & Split PDF, Extract Text & Metadata, PDF Version (`1.4`/`1.7`/`2.0`), File Attachment, Extract Attachment, Page Manipulation (2-Up & Rotate), PDF Layers / OCG, Capstone e-Tax Invoice ครบวงจร, PDF/A-3b Archival Standard (`itext.pdfa`)
- **แบบทดสอบ 12 ชุด** (ปรนัย + โจทย์ปฏิบัติสำหรับมือใหม่) และ **เฉลย 12 ชุด** ที่กดโหลดเข้า Editor รันได้ทันที
- **Monaco Editor (VS Code Engine):** แยกสี Syntax C# เหมือน VS Code พร้อมคอมไพล์และรันจริงด้วย **Roslyn**
- **Rich Text Editor (Quill.js):** พิมพ์จัดรูปแบบ แทรก DIV/Table ตั้งค่า Header/Footer/Watermark/Encrypt/Digital Sign แล้วสร้างไฟล์ PDF จริงพร้อมแปลงเป็นโค้ด C# ให้ดูได้
- **Decrypt PDF Tool:** อัปโหลดไฟล์ PDF ที่เข้ารหัสแล้วถอดรหัสในหน้าเว็บ
- **Live PDF Preview & Download:** แสดงผล PDF ทันทีในเบราว์เซอร์

## วิธีรันโปรเจ็ค

ต้องติดตั้ง [.NET 10 SDK](https://dotnet.microsoft.com/download) ก่อน จากนั้นรันคำสั่ง:

```bash
dotnet watch run --urls http://localhost:5088
```

เปิดเบราว์เซอร์ไปที่ `http://localhost:5088`

## การตั้งค่า iText License & `pdfCalligraph` (ภาษาไทย + Offline Local Reporting)
โปรเจ็คนี้ติดตั้ง `itext7.pdfcalligraph` (`3.0.2`) เพื่อรองรับการวางสระและวรรณยุกต์ภาษาไทยอย่างถูกต้อง และตั้งค่า **Local Reporting** เพื่อไม่ให้เชื่อมต่อออกอินเทอร์เน็ต:

1. นำไฟล์ License Key ของ iText (`.json`) ไปวางไว้ที่โฟลเดอร์ `Assets/License/` (ชื่อไฟล์ `.json` อะไรก็ได้ ระบบจะโหลดอัตโนมัติตอนสตาร์ท)
2. ระบบจะเรียก `LicenseKeyReportingConfigurer.UseLocalReporting("Assets/License/reports")` ก่อนโหลด License เพื่อเก็บ Usage Report แบบ Offline ในเครื่อง
3. ตรวจสอบสถานะ License ได้ที่ `GET http://localhost:5088/api/license/info`
4. ไฟล์ `Assets/License/*.json`, `*.xml` และ `Assets/License/reports/` ถูกเพิ่มไว้ใน `.gitignore` แล้วเพื่อความปลอดภัย

> **หมายเหตุ:** ระบบจะสร้างไฟล์ใบรับรองทดสอบ `Assets/Certs/demo.p12` (รหัสผ่าน `123456`) ให้อัตโนมัติตอนสตาร์ทแอป
