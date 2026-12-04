# iText Core 7.2.6 Learning Studio (.NET 10)

เว็บแอปพลิเคชันสำหรับเรียนรู้และฝึกปฏิบัติ **iText Core 7.2.6 (C# / .NET 10)** แบบโต้ตอบได้ รันง่ายในคำสั่งเดียวเหมือน Live Server

## ฟีเจอร์หลัก
- **28 บทเรียน 7 โมดูล** ครอบคลุมตั้งแต่พื้นฐานจนถึงระดับ Production:
  - **Module 1 (Typography):** Font (รองรับภาษาไทย Sarabun), Text, Paragraph, Alignment
  - **Module 2 (Layout):** DIV, Header, Footer (หน้า X จาก Y), Page Size (A4, Landscape, A5, Custom 80mm)
  - **Module 3 (Tables):** Table, Column, Row, Cell, Merge Cell (`rowspan`, `colspan`)
  - **Module 4 (Security):** Encrypt (AES-256), Encrypt Permission (Bitwise flags), Decrypt, Watermark (เหนือข้อความ / หลังข้อความ)
  - **Module 5 (Digital Sign):** Digital Sign with `.p12` (รูปภาพลายเซ็น, ฟอนต์ไทย, เหตุผล, ตำแหน่ง, CertificationLevel), Multi-Sign (เซ็นต่อเนื่อง 3 ลายเซ็นด้วย `UseAppendMode`)
  - **Module 6 (Media & Barcodes):** Image, List & Nested List, Link & Bookmark (Outline), QR Code & Barcode 128, Vector Graphics (`PdfCanvas`)
  - **Module 7 (Advanced):** Interactive AcroForm, Merge & Split PDF, Extract Text & Metadata, PDF Version (`1.4` / `1.7` / `2.0`)
- **แบบทดสอบ 8 ชุด** (ปรนัย + โจทย์ปฏิบัติ) และ **เฉลย 8 ชุด** ที่กดโหลดเข้า Editor รันได้ทันที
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

> **หมายเหตุ:** ระบบจะสร้างไฟล์ใบรับรองทดสอบ `Assets/Certs/demo.p12` (รหัสผ่าน `123456`) ให้อัตโนมัติตอนสตาร์ทแอป
