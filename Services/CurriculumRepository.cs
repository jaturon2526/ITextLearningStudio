using ITextLearningStudio.Models;

namespace ITextLearningStudio.Services;

public class CurriculumRepository
{
    public CurriculumResponse GetCurriculum() => new(GetLessons(), GetQuizzes(), GetSolutions());

    public List<LessonItem> GetLessons() => new()
    {
        // ==================== MODULE 1: TYPOGRAPHY & BASICS ====================
        new LessonItem(
            Id: "font",
            Order: 1,
            Module: "Module 1: พื้นฐานข้อความ (Typography)",
            Title: "1. Font (การจัดการฟอนต์ & ภาษาไทย)",
            ThaiSubtitle: "โหลดฟอนต์ TrueType (.ttf) และฝังฟอนต์ภาษาไทยใน iText 7.2.6",
            Summary: "เรียนรู้การสร้าง PdfFont ด้วย PdfFontFactory, การใช้ PdfEncodings.IDENTITY_H สำหรับภาษาไทย และความแตกต่างระหว่าง StandardFonts กับ Embedded Font",
            ExplanationHtml: """
                <p>ใน <strong>iText Core 7.2.6</strong> ฟอนต์มาตรฐานอย่าง <code>Helvetica</code> ไม่รองรับอักขระภาษาไทย หากต้องการแสดงผลภาษาไทยต้องโหลดไฟล์ <code>.ttf</code> ด้วย <code>PdfFontFactory.CreateFont</code> คู่กับ <code>PdfEncodings.IDENTITY_H</code> และ <code>EmbeddingStrategy.PREFER_EMBEDDED</code></p>
                <ul>
                    <li><strong>ข้อควรจำสำคัญ:</strong> <code>PdfFont</code> 1 อินสแตนซ์ ผูกกับ <code>PdfDocument</code> ได้เพียง 1 ไฟล์เท่านั้น ห้ามนำมาแชร์ข้ามเอกสาร</li>
                    <li>ใน Playground นี้มี helper <code>CreateThaiFont()</code>, <code>CreateThaiBoldFont()</code>, <code>CreateThaiItalicFont()</code> พร้อมใช้งาน</li>
                </ul>
                """,
            KeyApis: "PdfFontFactory.CreateFont(), PdfEncodings.IDENTITY_H, StandardFonts.HELVETICA_BOLD",
            SampleCode: """
                // บทเรียนที่ 1: Font - การโหลดฟอนต์มาตรฐานและฟอนต์ภาษาไทย (Sarabun)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    // 1. ฟอนต์มาตรฐานภาษาอังกฤษ (StandardFonts)
                    PdfFont helvetica = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                    // 2. ฟอนต์ภาษาไทยจากไฟล์ .ttf พร้อมฝังฟอนต์ (IDENTITY_H)
                    PdfFont thaiRegular = PdfFontFactory.CreateFont(
                        FontRegularPath,
                        PdfEncodings.IDENTITY_H,
                        PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);

                    PdfFont thaiBold = CreateThaiBoldFont();
                    PdfFont thaiItalic = CreateThaiItalicFont();

                    doc.Add(new Paragraph("iText Core 7.2.6 - Font Lesson")
                        .SetFont(helvetica).SetFontSize(20).SetFontColor(new DeviceRgb(30, 64, 175)));

                    doc.Add(new Paragraph("ตัวอย่างฟอนต์ภาษาไทย Sarabun Regular ขนาด 14pt")
                        .SetFont(thaiRegular).SetFontSize(14));

                    doc.Add(new Paragraph("ตัวอย่างฟอนต์ภาษาไทย Sarabun Bold (ตัวหนา) ขนาด 16pt")
                        .SetFont(thaiBold).SetFontSize(16));

                    doc.Add(new Paragraph("ตัวอย่างฟอนต์ภาษาไทย Sarabun Italic (ตัวเอียง) ขนาด 14pt")
                        .SetFont(thaiItalic).SetFontSize(14).SetFontColor(new DeviceRgb(100, 116, 139)));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":1,"align":"left","runs":[{"text":"บทเรียนที่ 1: การใช้งาน Font ภาษาไทย","bold":true,"color":"#1e40af"}]},{"type":"paragraph","align":"left","runs":[{"text":"ฟอนต์ Sarabun รองรับตัวปกติ ","bold":false},{"text":"ตัวหนา ","bold":true},{"text":"ตัวเอียง ","italic":true},{"text":"และขีดเส้นใต้","underline":true}]}]""",
            Tip: "ควรฝังฟอนต์ (PREFER_EMBEDDED) เสมอ เพื่อให้เปิดไฟล์ PDF บนเครื่องไหนก็ได้โดยที่ตัวอักษรภาษาไทยไม่เพี้ยน"
        ),

        new LessonItem(
            Id: "text",
            Order: 2,
            Module: "Module 1: พื้นฐานข้อความ (Typography)",
            Title: "2. Text (ตกแต่งข้อความระดับ Inline)",
            ThaiSubtitle: "กำหนดสี พื้นหลัง ขีดเส้นใต้ ตัวห้อย/ตัวยก และฟอนต์เฉพาะคำ",
            Summary: "คลาส Text คือหน่วยย่อยที่สุดของข้อความ ใช้ผสมหลายสไตล์ภายในย่อหน้า (Paragraph) เดียวกันได้",
            ExplanationHtml: """
                <p><code>Text</code> ใช้สำหรับกำหนดสไตล์เฉพาะบางคำในบรรทัดเดียวกัน เช่น สีตัวอักษร (<code>SetFontColor</code>), ไฮไลต์พื้นหลัง (<code>SetBackgroundColor</code>), ขีดเส้นใต้ (<code>SetUnderline</code>), ขีดฆ่า (<code>SetLineThrough</code>) หรือปรับระดับตัวยก/ตัวห้อย (<code>SetTextRise</code>)</p>
                """,
            KeyApis: "new Text(), SetFontColor(), SetBackgroundColor(), SetUnderline(), SetTextRise()",
            SampleCode: """
                // บทเรียนที่ 2: Text - การตกแต่งข้อความหลายสไตล์ในย่อหน้าเดียว
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(14);

                    var title = new Paragraph(new Text("บทเรียนที่ 2: คลาส Text (Inline Styling)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(15, 23, 42)));
                    doc.Add(title);

                    var p = new Paragraph();
                    p.Add(new Text("ข้อความปกติผสมกับ "));
                    p.Add(new Text("คำสำคัญสีแดงตัวหนา").SetFont(bold).SetFontColor(ColorConstants.RED));
                    p.Add(new Text(" และ "));
                    p.Add(new Text("คำที่มีไฮไลต์สีเหลือง").SetBackgroundColor(new DeviceRgb(254, 240, 138)));
                    p.Add(new Text(" พร้อม "));
                    p.Add(new Text("ขีดเส้นใต้").SetUnderline(1.2f, -2f));
                    p.Add(new Text(" หรือ "));
                    p.Add(new Text("ขีดฆ่า").SetLineThrough());
                    doc.Add(p);

                    var formula = new Paragraph()
                        .Add(new Text("สูตรทางคณิตศาสตร์: E = mc"))
                        .Add(new Text("2").SetFontSize(10).SetTextRise(5))
                        .Add(new Text(" และน้ำคือ H"))
                        .Add(new Text("2").SetFontSize(10).SetTextRise(-3))
                        .Add(new Text("O"));
                    doc.Add(formula);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"ตัวอย่างการใช้งาน Text หลายสไตล์","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"ข้อความปกติ "},{"text":"สีแดงตัวหนา ","bold":true,"color":"#dc2626"},{"text":"ไฮไลต์เหลือง ","background":"#fef08a"},{"text":"ขีดเส้นใต้","underline":true}]}]""",
            Tip: "ใช้ Text เมื่อต้องการตกแต่งเฉพาะคำ และนำหลายๆ Text มาใส่รวมกันใน Paragraph เดียว"
        ),

        new LessonItem(
            Id: "paragraph",
            Order: 3,
            Module: "Module 1: พื้นฐานข้อความ (Typography)",
            Title: "3. Paragraph (การจัดการย่อหน้า)",
            ThaiSubtitle: "ระยะห่างบรรทัด (Leading), ย่อหน้าบรรทัดแรก (FirstLineIndent), Margin",
            Summary: "เรียนรู้การควบคุมโครงสร้างย่อหน้า การเว้นระยะห่างระหว่างบรรทัด และการย่อหน้าบรรทัดแรกแบบเอกสารราชการ/รายงาน",
            ExplanationHtml: """
                <p><code>Paragraph</code> เป็น Block-level element ที่บรรจุ <code>Text</code> หลายตัวได้ สามารถปรับแต่งการอ่านให้น่าสนใจด้วย:</p>
                <ul>
                    <li><code>SetMultipliedLeading(1.5f)</code> — ระยะห่างระหว่างบรรทัด 1.5 เท่า</li>
                    <li><code>SetFirstLineIndent(30f)</code> — เยื้องบรรทัดแรกของย่อหน้า 30pt</li>
                    <li><code>SetMarginBottom(12f)</code> — เว้นช่องว่างก่อนขึ้นย่อหน้าถัดไป</li>
                </ul>
                """,
            KeyApis: "new Paragraph(), SetMultipliedLeading(), SetFirstLineIndent(), SetMarginBottom()",
            SampleCode: """
                // บทเรียนที่ 3: Paragraph - การจัดระยะบรรทัดและย่อหน้า
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 3: การจัดการ Paragraph")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(12));

                    var p1 = new Paragraph(
                        "ย่อหน้านี้ตั้งค่า FirstLineIndent = 32pt และ MultipliedLeading = 1.6 เท่า " +
                        "เพื่อให้ระยะห่างระหว่างบรรทัดอ่านสบายตา เหมาะสำหรับเอกสารรายงาน บทความ หรือเอกสารทางราชการในประเทศไทย")
                        .SetFirstLineIndent(32)
                        .SetMultipliedLeading(1.6f)
                        .SetMarginBottom(14);

                    var p2 = new Paragraph(
                        "ย่อหน้านี้มีการเยื้องซ้าย-ขวา (MarginLeft / MarginRight = 25pt) พร้อมเส้นขอบด้านซ้ายคล้าย Blockquote")
                        .SetMarginLeft(25)
                        .SetMarginRight(25)
                        .SetPaddingLeft(12)
                        .SetBorderLeft(new SolidBorder(new DeviceRgb(59, 130, 246), 3f))
                        .SetFontColor(new DeviceRgb(51, 65, 85));

                    doc.Add(p1);
                    doc.Add(p2);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"การจัดการย่อหน้า (Paragraph)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"ย่อหน้าแรก: ใช้สำหรับอธิบายรายละเอียดเนื้อหาหลักของเอกสาร สามารถเว้นระยะห่างและปรับสไตล์ได้อิสระ"}]},{"type":"paragraph","align":"left","runs":[{"text":"ย่อหน้าสอง: สังเกตระยะห่างระหว่างย่อหน้าที่ถูกจัดระเบียบโดยอัตโนมัติ"}]}]""",
            Tip: "สำหรับภาษาไทยที่มีสระบนและล่าง แนะนำให้ตั้ง SetMultipliedLeading(1.3f - 1.5f) เพื่อไม่ให้วรรณยุกต์ชนกันระหว่างบรรทัด"
        ),

        new LessonItem(
            Id: "alignment",
            Order: 4,
            Module: "Module 1: พื้นฐานข้อความ (Typography)",
            Title: "4. Alignment (การจัดตำแหน่งข้อความ)",
            ThaiSubtitle: "LEFT, CENTER, RIGHT, JUSTIFIED และ VerticalAlignment",
            Summary: "เปรียบเทียบการจัดแนวข้อความทั้ง 4 รูปแบบด้วย TextAlignment และการจัดตำแหน่งแนวนอน/แนวตั้งของ Element",
            ExplanationHtml: """
                <p>iText 7.2.6 แยกการจัดตำแหน่งออกเป็น 3 ชนิดที่ควรรู้จัก:</p>
                <ul>
                    <li><code>TextAlignment</code> (LEFT, CENTER, RIGHT, JUSTIFIED) — จัดแนวข้อความภายใน Paragraph/Cell</li>
                    <li><code>HorizontalAlignment</code> — จัดตำแหน่งกล่อง (เช่น Table หรือ Div) เทียบกับหน้ากระดาษ</li>
                    <li><code>VerticalAlignment</code> (TOP, MIDDLE, BOTTOM) — จัดแนวตั้งภายใน Cell หรือ Div</li>
                </ul>
                """,
            KeyApis: "SetTextAlignment(TextAlignment.*), SetHorizontalAlignment(), SetVerticalAlignment()",
            SampleCode: """
                // บทเรียนที่ 4: Alignment - การจัดตำแหน่งข้อความทั้ง 4 แบบ
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 4: TextAlignment")
                        .SetFont(bold).SetFontSize(18).SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(16));

                    doc.Add(new Paragraph("1. ชิดซ้าย (TextAlignment.LEFT) — ค่าเริ่มต้นของเอกสารทั่วไป")
                        .SetTextAlignment(TextAlignment.LEFT)
                        .SetBackgroundColor(new DeviceRgb(241, 245, 249)).SetPadding(6));

                    doc.Add(new Paragraph("2. กึ่งกลาง (TextAlignment.CENTER) — เหมาะกับหัวเรื่องและชื่อเอกสาร")
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBackgroundColor(new DeviceRgb(224, 242, 254)).SetPadding(6));

                    doc.Add(new Paragraph("3. ชิดขวา (TextAlignment.RIGHT) — เหมาะกับวันที่ ตัวเลข หรือลายเซ็น")
                        .SetTextAlignment(TextAlignment.RIGHT)
                        .SetBackgroundColor(new DeviceRgb(220, 252, 231)).SetPadding(6));

                    doc.Add(new Paragraph(
                        "4. กระจายเต็มบรรทัด (TextAlignment.JUSTIFIED) — iText will distribute spacing evenly across the full width of the line so both left and right edges align neatly like a book or newspaper column.")
                        .SetTextAlignment(TextAlignment.JUSTIFIED)
                        .SetBackgroundColor(new DeviceRgb(254, 249, 195)).SetPadding(6));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"paragraph","align":"left","runs":[{"text":"ข้อความจัดชิดซ้าย (LEFT)"}]},{"type":"paragraph","align":"center","runs":[{"text":"ข้อความจัดกึ่งกลาง (CENTER)","bold":true}]},{"type":"paragraph","align":"right","runs":[{"text":"ข้อความจัดชิดขวา (RIGHT)"}]}]""",
            Tip: "ถ้าต้องการจัด Table ที่กว้างไม่เต็มหน้าให้อยู่กึ่งกลางหน้ากระดาษ ให้ใช้ table.SetHorizontalAlignment(HorizontalAlignment.CENTER)"
        ),

        new LessonItem(
            Id: "line-tab",
            Order: 5,
            Module: "Module 1: พื้นฐานข้อความ (Typography)",
            Title: "4.2 LineSeparator & TabStops (เส้นคั่น & จัด Tab)",
            ThaiSubtitle: "วาดเส้นคั่นแนวนอน (ทึบ/ประ/จุดไข่ปลา) และจัดข้อความซ้าย-ขวาในบรรทัดเดียวแบบสารบัญ",
            Summary: "เทคนิคสำคัญในงานเอกสาร: ใช้ LineSeparator คั่นส่วนเนื้อหา และใช้ TabStop + DottedLine ทำสารบัญหรือเมนูราคาที่มีจุดไข่ปลาเชื่อมอัตโนมัติ",
            ExplanationHtml: """
                <p>ฟีเจอร์ที่ใช้บ่อยมากในงานจริง (เช่น สารบัญ, เมนูอาหาร, ใบเสร็จ, หัวจดหมาย) โดยไม่ต้องสร้าง Table ให้ยุ่งยาก:</p>
                <ul>
                    <li><code>new LineSeparator(new SolidLine(1f))</code> / <code>DashedLine</code> / <code>DottedLine</code> — วาดเส้นคั่นแนวนอนเต็มความกว้าง</li>
                    <li><code>p.AddTabStops(new TabStop(515, TabAlignment.RIGHT, new DottedLine()))</code> + <code>new Tab()</code> — ดันข้อความถัดไปชิดขวาพร้อมเส้นจุดไข่ปลาเชื่อมอัตโนมัติ!</li>
                </ul>
                """,
            KeyApis: "LineSeparator, SolidLine, DashedLine, DottedLine, AddTabStops(), new TabStop(), new Tab()",
            SampleCode: """
                // บทเรียนที่ 4.2: LineSeparator (เส้นคั่น) & TabStops (จัดซ้าย-ขวา + สารบัญจุดไข่ปลา)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 4.2: เส้นคั่น (LineSeparator) และการจัด Tab")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));

                    // 1. เส้นคั่นแบบทึบ (SolidLine)
                    var solid = new SolidLine(1.5f);
                    solid.SetColor(new DeviceRgb(59, 130, 246));
                    doc.Add(new LineSeparator(solid).SetMarginTop(4).SetMarginBottom(12));

                    // 2. จัดข้อความซ้าย-ขวาในบรรทัดเดียวด้วย TabStop (ไม่ต้องใช้ Table!)
                    var headerLine = new Paragraph()
                        .AddTabStops(new TabStop(520, TabAlignment.RIGHT))
                        .Add(new Text("ชื่อเอกสาร: รายงานประจำปี 2026").SetFont(bold))
                        .Add(new Tab())
                        .Add(new Text("วันที่: " + DateTime.Now.ToString("dd/MM/yyyy")).SetFontColor(ColorConstants.GRAY));
                    doc.Add(headerLine);

                    // เส้นคั่นแบบประ (DashedLine)
                    doc.Add(new LineSeparator(new DashedLine(1f)).SetMarginTop(8).SetMarginBottom(16));

                    // 3. สารบัญจุดไข่ปลา (DottedLine Leader Tab)
                    doc.Add(new Paragraph("ตัวอย่างสารบัญแบบจุดไข่ปลา (TabStop + DottedLine)").SetFont(bold).SetFontSize(15).SetMarginBottom(8));
                    var tocItems = new[]
                    {
                        ("บทที่ 1: การจัดการฟอนต์ภาษาไทยและข้อความ", "หน้า 1"),
                        ("บทที่ 2: โครงสร้างหน้า DIV, Header และ Footer", "หน้า 12"),
                        ("บทที่ 3: ตารางขั้นสูงและการผสานเซลล์ (Merge Cell)", "หน้า 25"),
                        ("บทที่ 4: การเข้ารหัสและลายเซ็นดิจิทัล (.p12)", "หน้า 40")
                    };
                    foreach (var (topic, pageNo) in tocItems)
                    {
                        var dotted = new DottedLine(1f, 3f);
                        dotted.SetColor(new DeviceRgb(148, 163, 184));
                        var tocRow = new Paragraph()
                            .AddTabStops(new TabStop(520, TabAlignment.RIGHT, dotted))
                            .Add(topic)
                            .Add(new Tab())
                            .Add(new Text(pageNo).SetFont(bold).SetFontColor(new DeviceRgb(30, 64, 175)));
                        doc.Add(tocRow);
                    }
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"LineSeparator & TabStops","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการทำเส้นคั่นและสารบัญจุดไข่ปลา"}]}]""",
            Tip: "ความกว้างเนื้อหาของ A4 (595pt) หักขอบซ้ายขวาฝั่งละ 36pt จะเหลือ ~523pt จึงตั้งตำแหน่ง TabStop ชิดขวาที่ 520pt ได้พอดี"
        ),

        // ==================== MODULE 2: LAYOUT & CONTAINERS ====================
        new LessonItem(
            Id: "div",
            Order: 5,
            Module: "Module 2: โครงสร้างหน้า (Layout)",
            Title: "5. DIV (กล่องจัดวางเนื้อหา)",
            ThaiSubtitle: "Box Model: Padding, Margin, Border, BorderRadius, KeepTogether",
            Summary: "ใช้ Div เพื่อจัดกลุ่มข้อความหรือองค์ประกอบหลายชิ้นเข้าด้วยกัน ตกแต่งกรอบ พื้นหลัง และป้องกันการตัดหน้ากลางกล่อง",
            ExplanationHtml: """
                <p><code>Div</code> ใน iText 7.2.6 ทำงานคล้าย <code>&lt;div&gt;</code> ใน HTML/CSS สามารถกำหนดขอบ (<code>SolidBorder</code>, <code>DashedBorder</code>), มุมโค้ง (<code>SetBorderRadius</code>), สีพื้นหลัง และใช้ <code>SetKeepTogether(true)</code> เพื่อไม่ให้เนื้อหาในกล่องถูกตัดแยกข้ามหน้า</p>
                """,
            KeyApis: "new Div(), SetBorder(), SetBorderRadius(), SetPadding(), SetKeepTogether(true)",
            SampleCode: """
                // บทเรียนที่ 5: DIV - การสร้างกล่องเนื้อหาและ Card UI ใน PDF
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 5: การใช้ Div Container")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(12));

                    // กล่อง Card แบบมีมุมโค้งและพื้นหลัง
                    var infoCard = new Div()
                        .SetPadding(14)
                        .SetMarginBottom(14)
                        .SetBackgroundColor(new DeviceRgb(239, 246, 255))
                        .SetBorder(new SolidBorder(new DeviceRgb(59, 130, 246), 1.5f))
                        .SetBorderRadius(new BorderRadius(8))
                        .SetKeepTogether(true);

                    infoCard.Add(new Paragraph("กล่องข้อมูลสำคัญ (Info Card)")
                        .SetFont(bold).SetFontSize(15).SetFontColor(new DeviceRgb(30, 64, 175)));
                    infoCard.Add(new Paragraph("Div ช่วยรวมหลาย Paragraph ไว้ในกล่องเดียว พร้อมคุม KeepTogether ไม่ให้แตกข้ามหน้า"));
                    doc.Add(infoCard);

                    // กล่องขอบประ (DashedBorder)
                    var dashedBox = new Div()
                        .SetWidth(320)
                        .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                        .SetPadding(12)
                        .SetBorder(new DashedBorder(new DeviceRgb(234, 88, 12), 1.5f))
                        .SetBackgroundColor(new DeviceRgb(255, 247, 237));
                    dashedBox.Add(new Paragraph("กล่องกว้าง 320pt จัดกึ่งกลาง พร้อมเส้นขอบประ (DashedBorder)")
                        .SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(dashedBox);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"div","align":"left","backgroundColor":"#eff6ff","borderColor":"#3b82f6","runs":[{"text":"ข้อความภายในกล่อง DIV ที่มีพื้นหลังและเส้นขอบสวยงาม","bold":true}]}]""",
            Tip: "SetKeepTogether(true) บน Div มีประโยชน์มากเวลาทำใบเสร็จหรือกล่องสรุปที่ไม่อยากให้หัวกล่องอยู่หน้า 1 แต่เนื้อหาไปโผล่หน้า 2"
        ),

        new LessonItem(
            Id: "header",
            Order: 6,
            Module: "Module 2: โครงสร้างหน้า (Layout)",
            Title: "6. Header (หัวกระดาษทุกหน้า)",
            ThaiSubtitle: "สร้าง Page Header อัตโนมัติทุกหน้าด้วย IEventHandler (END_PAGE)",
            Summary: "เรียนรู้การดักจับเหตุการณ์ PdfDocumentEvent.END_PAGE เพื่อวาดหัวกระดาษและเส้นคั่นให้ปรากฏซ้ำทุกหน้าอัตโนมัติ",
            ExplanationHtml: """
                <p>การสร้างหัวกระดาษ (Page Header) ใน iText 7.2.6 ใช้รูปแบบ <strong>Event Handler</strong> โดยสร้างคลาสที่ implement <code>IEventHandler</code> แล้วลงทะเบียนด้วย <code>pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, handler)</code></p>
                <p>อย่าลืมเว้นขอบด้านบนของเอกสารด้วย <code>doc.SetTopMargin(65)</code> เพื่อไม่ให้เนื้อหาทับหัวกระดาษ</p>
                """,
            KeyApis: "IEventHandler, PdfDocumentEvent.END_PAGE, PdfCanvas, Canvas.ShowTextAligned()",
            SampleCode: """
                // บทเรียนที่ 6: Header - หัวกระดาษอัตโนมัติทุกหน้าด้วย IEventHandler
                class MyHeaderHandler : IEventHandler
                {
                    private readonly PdfFont _bold;
                    public MyHeaderHandler(PdfFont bold) => _bold = bold;

                    public void HandleEvent(Event currentEvent)
                    {
                        var docEvent = (PdfDocumentEvent)currentEvent;
                        var pdf = docEvent.GetDocument();
                        var page = docEvent.GetPage();
                        var size = page.GetPageSize();

                        var canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdf);
                        // วาดเส้นคั่นใต้ Header
                        canvas.SetStrokeColor(new DeviceRgb(59, 130, 246))
                              .SetLineWidth(1.5f)
                              .MoveTo(40, size.GetTop() - 45)
                              .LineTo(size.GetWidth() - 40, size.GetTop() - 45)
                              .Stroke();

                        using var layoutCanvas = new Canvas(canvas, size);
                        layoutCanvas.SetFont(_bold).SetFontSize(11).SetFontColor(new DeviceRgb(30, 64, 175));
                        layoutCanvas.ShowTextAligned("บริษัท ไอเท็กซ์ เลิร์นนิ่ง สตูดิโอ จำกัด", 40, size.GetTop() - 36, TextAlignment.LEFT);
                        layoutCanvas.ShowTextAligned("เอกสารคู่มือ iText 7.2.6", size.GetWidth() - 40, size.GetTop() - 36, TextAlignment.RIGHT);
                    }
                }

                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new MyHeaderHandler(bold));

                    using var doc = new Document(pdf, PageSize.A4);
                    doc.SetMargins(65, 40, 40, 40);
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("หน้า 1: สังเกตหัวกระดาษด้านบนที่ถูกวาดอัตโนมัติ").SetFont(bold).SetFontSize(15));
                    doc.Add(new Paragraph("เนื้อหาในหน้าที่ 1 ของเอกสาร..."));
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("หน้า 2: หัวกระดาษจะปรากฏซ้ำในทุกหน้าโดยอัตโนมัติ!").SetFont(bold).SetFontSize(15));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"ทดสอบ Header ทุกหน้า","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สามารถตั้งค่าข้อความ Header ได้ที่แถบตั้งค่า PDF ด้านล่าง Editor"}]}]""",
            Tip: "ใช้ AreaBreak(AreaBreakType.NEXT_PAGE) เพื่อขึ้นหน้าใหม่และทดสอบว่า Header ปรากฏซ้ำครบทุกหน้า"
        ),

        new LessonItem(
            Id: "footer",
            Order: 7,
            Module: "Module 2: โครงสร้างหน้า (Layout)",
            Title: "7. Footer (ท้ายกระดาษ & เลขหน้า)",
            ThaiSubtitle: "สร้าง Footer พร้อมเลขหน้า 'หน้า X จาก Y' ด้วย IEventHandler",
            Summary: "สร้างท้ายกระดาษพร้อมเลขหน้า และเรียนรู้เทคนิคใส่จำนวนหน้าทั้งหมด (Page X of Y) หลังสร้างเนื้อหาเสร็จ",
            ExplanationHtml: """
                <p>นอกจากแสดงเลขหน้าปัจจุบันใน <code>END_PAGE</code> แล้ว ถ้าต้องการแสดง <strong>"หน้า X จาก Y"</strong> (จำนวนหน้ารวม) ใน iText 7.2.6 ให้สร้างเอกสารด้วย <code>Document(pdf, PageSize.A4, false)</code> (ยังไม่ flush หน้าทิ้ง) แล้ววนลูปทุกหน้าก่อนปิดเอกสารเพื่อพิมพ์ <code>หน้า i จาก n</code></p>
                """,
            KeyApis: "new Document(pdf, PageSize.A4, false), pdf.GetNumberOfPages(), doc.ShowTextAligned()",
            SampleCode: """
                // บทเรียนที่ 7: Footer - ท้ายกระดาษพร้อมเลขหน้า "หน้า X จาก Y"
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                // immediateFlush = false เพื่อให้ย้อนกลับไปเติมเลขหน้ารวมทีหลังได้
                using (var doc = new Document(pdf, PageSize.A4, false))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetMargins(40, 40, 60, 40);
                    doc.SetFont(regular).SetFontSize(13);

                    for (int pageIdx = 1; pageIdx <= 3; pageIdx++)
                    {
                        if (pageIdx > 1) doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                        doc.Add(new Paragraph($"เนื้อหาหน้าที่ {pageIdx}")
                            .SetFont(bold).SetFontSize(16));
                        doc.Add(new Paragraph("เลื่อนลงไปดูท้ายกระดาษด้านล่าง จะเห็นเลขหน้าแบบ 'หน้า X จาก 3' ที่คำนวณอัตโนมัติ"));
                    }

                    int totalPages = pdf.GetNumberOfPages();
                    for (int i = 1; i <= totalPages; i++)
                    {
                        var pageSize = pdf.GetPage(i).GetPageSize();
                        doc.ShowTextAligned(
                            new Paragraph("เอกสารสงวนลิขสิทธิ์ - iText Learning Studio").SetFontSize(9).SetFontColor(ColorConstants.GRAY),
                            40, 25, i, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);

                        doc.ShowTextAligned(
                            new Paragraph($"หน้า {i} จาก {totalPages}").SetFont(bold).SetFontSize(9).SetFontColor(new DeviceRgb(30, 64, 175)),
                            pageSize.GetWidth() - 40, 25, i, TextAlignment.RIGHT, VerticalAlignment.BOTTOM, 0);
                    }
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"ทดสอบ Footer และเลขหน้า","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"เปิดใช้งาน Footer และเลขหน้าได้จากแถบตั้งค่า PDF ด้านล่าง"}]}]""",
            Tip: "การส่ง immediateFlush = false ใน constructor ของ Document เป็นวิธีที่ง่ายและสะอาดที่สุดในการใส่ 'Page X of Y'"
        ),

        new LessonItem(
            Id: "page-size",
            Order: 8,
            Module: "Module 2: โครงสร้างหน้า (Layout)",
            Title: "7.2 Page Size (ขนาดกระดาษ & ผสมหลายขนาด)",
            ThaiSubtitle: "A4, A5, Letter, Landscape (Rotate) และขนาดกำหนดเอง (มม. -> pt) ในไฟล์เดียวกัน",
            Summary: "เรียนรู้การกำหนดขนาดหน้ากระดาษมาตรฐาน การคำนวณขนาดเองจากมิลลิเมตรเป็นพอยต์ (1 นิ้ว = 25.4 มม. = 72 pt) และการเปลี่ยนขนาดหน้ากลางเอกสารด้วย AreaBreak(PageSize)",
            ExplanationHtml: """
                <p>iText Core 7.2.6 มีขนาดกระดาษมาตรฐานครบในคลาส <code>PageSize</code> เช่น <code>A4</code>, <code>A5</code>, <code>A3</code>, <code>LETTER</code>, <code>LEGAL</code> และทำแนวนอนได้ด้วย <code>.Rotate()</code></p>
                <ul>
                    <li><strong>แปลงมิลลิเมตรเป็น Point:</strong> <code>float pt = mm / 25.4f * 72f;</code> (เช่น กระดาษใบเสร็จความร้อนกว้าง 80mm ≈ 226.8 pt)</li>
                    <li><strong>ผสมหลายขนาดในไฟล์เดียว:</strong> ใช้ <code>doc.Add(new AreaBreak(PageSize.A5))</code> เพื่อขึ้นหน้าใหม่ด้วยขนาดที่ต้องการทันที</li>
                </ul>
                """,
            KeyApis: "PageSize.A4, PageSize.A4.Rotate(), PageSize.A5, new PageSize(w, h), new AreaBreak(PageSize)",
            SampleCode: """
                // บทเรียนที่ 7.2: Page Size - ผสม 4 ขนาดกระดาษในไฟล์ PDF เดียว (A4, A4 แนวนอน, A5, ใบเสร็จ 80mm)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    // หน้า 1: A4 แนวตั้ง (595 x 842 pt)
                    doc.Add(new Paragraph("หน้า 1: ขนาดมาตรฐาน PageSize.A4 (แนวตั้ง)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));
                    doc.Add(new Paragraph($"ขนาด: {PageSize.A4.GetWidth():0} x {PageSize.A4.GetHeight():0} pt (210 x 297 mm)"));

                    // หน้า 2: A4 แนวนอน (Landscape)
                    doc.Add(new AreaBreak(PageSize.A4.Rotate()));
                    doc.Add(new Paragraph("หน้า 2: ขนาด PageSize.A4.Rotate() (แนวนอน / Landscape)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(5, 150, 105)));
                    doc.Add(new Paragraph($"ขนาด: {PageSize.A4.Rotate().GetWidth():0} x {PageSize.A4.Rotate().GetHeight():0} pt — เหมาะกับตารางกว้างๆ"));

                    // หน้า 3: A5 (ครึ่งหนึ่งของ A4)
                    doc.Add(new AreaBreak(PageSize.A5));
                    doc.Add(new Paragraph("หน้า 3: ขนาด PageSize.A5")
                        .SetFont(bold).SetFontSize(16).SetFontColor(new DeviceRgb(124, 58, 237)));
                    doc.Add(new Paragraph($"ขนาด: {PageSize.A5.GetWidth():0} x {PageSize.A5.GetHeight():0} pt (148 x 210 mm)"));

                    // หน้า 4: Custom Size - ใบเสร็จสลิปความร้อนกว้าง 80mm สูง 120mm
                    float width80mm = 80f / 25.4f * 72f;
                    float height120mm = 120f / 25.4f * 72f;
                    var receiptSize = new PageSize(width80mm, height120mm);

                    doc.Add(new AreaBreak(receiptSize));
                    doc.SetMargins(12, 12, 12, 12);
                    doc.Add(new Paragraph("หน้า 4: ใบเสร็จ Custom 80mm").SetFont(bold).SetFontSize(12).SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(new Paragraph("---------------------------").SetTextAlignment(TextAlignment.CENTER));
                    doc.Add(new Paragraph("กาแฟอเมริกาโน่      65.00").SetFontSize(10));
                    doc.Add(new Paragraph("ครัวซองต์เนยสด     85.00").SetFontSize(10));
                    doc.Add(new Paragraph("รวมทั้งสิ้น          150.00").SetFont(bold).SetFontSize(11));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Page Size (ขนาดหน้ากระดาษ)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดสอบผสม A4, Landscape, A5 และใบเสร็จ 80mm ในไฟล์เดียว"}]}]""",
            Tip: "สูตรจำง่าย: 1 นิ้ว = 72 pt = 25.4 mm ดังนั้นถ้าต้องการแปลงมิลลิเมตรเป็น pt ให้ใช้ mm / 25.4f * 72f"
        ),

        new LessonItem(
            Id: "fixed-position",
            Order: 9,
            Module: "Module 2: โครงสร้างหน้า (Layout)",
            Title: "7.3 Fixed Positioning (วางพิกัด X, Y เป๊ะๆ)",
            ThaiSubtitle: "วาง Paragraph / Div / Image ลงพิกัดแน่นอนด้วย SetFixedPosition() สำหรับพิมพ์ลงฟอร์มกระดาษ",
            Summary: "เรียนรู้การวางองค์ประกอบลงบนตำแหน่งพิกัด (x, y) ที่แน่นอน เหมาะกับการพิมพ์ข้อมูลลงบนแบบฟอร์มที่มีช่องอยู่แล้ว เช่น ใบ 50 ทวิ, เช็คธนาคาร หรือใบประกาศนียบัตร",
            ExplanationHtml: """
                <p>เมื่อต้องการพิมพ์ข้อความลงตำแหน่งที่กำหนดเป๊ะๆ (Absolute Positioning) ให้ใช้ <code>SetFixedPosition(pageNumber, left, bottom, width)</code></p>
                <ul>
                    <li><strong>จุดกำเนิด (0, 0)</strong> อยู่ที่มุมซ้ายล่างของหน้ากระดาษ</li>
                    <li>ใช้ได้กับ <code>Paragraph</code>, <code>Div</code>, <code>Table</code> และ <code>Image</code></li>
                    <li>เหมาะมากเวลาพิมพ์ข้อมูลทับลงแบบฟอร์มราชการ หรือวางป้ายชื่อ/ตราประทับที่มุมใดมุมหนึ่งของหน้า</li>
                </ul>
                """,
            KeyApis: "SetFixedPosition(pageNumber, left, bottom, width), PdfCanvas.Rectangle()",
            SampleCode: """
                // บทเรียนที่ 7.3: Fixed Positioning - วางข้อความลงพิกัด X, Y เป๊ะๆ (จำลองแบบฟอร์ม/ใบประกาศ)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 7.3: Fixed Positioning (วางพิกัด X, Y แน่นอน)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));
                    doc.Add(new Paragraph("กรอบสี่เหลี่ยมด้านล่างจำลองช่องแบบฟอร์มกระดาษ และใช้ SetFixedPosition() วางข้อมูลลงตรงช่องเป๊ะๆ"));

                    // วาดกรอบช่องแบบฟอร์มจำลองด้วย PdfCanvas (ความสูง 64pt ให้ข้อความอยู่กลางช่องไม่ชิดเส้นขอบ)
                    var canvas = new PdfCanvas(pdf.GetFirstPage());
                    canvas.SaveState()
                          .SetStrokeColor(new DeviceRgb(148, 163, 184))
                          .SetLineWidth(1f)
                          .Rectangle(40, 625, 245, 64)
                          .Rectangle(300, 625, 255, 64)
                          .Rectangle(40, 540, 515, 68)
                          .Stroke()
                          .RestoreState();

                    // วางข้อความลงพิกัด (x, y) ภายในแต่ละช่องด้วย SetFixedPosition(page, left, bottom, width)
                    doc.Add(new Paragraph("ช่องที่ 1 (x=50, y=640)\nชื่อ-สกุล: นายสมชาย ใจดี")
                        .SetFont(bold).SetFontSize(12).SetMargin(0)
                        .SetFixedPosition(1, 50, 640, 225));

                    doc.Add(new Paragraph("ช่องที่ 2 (x=310, y=640)\nเลขผู้เสียภาษี: 1-1002-00345-67-8")
                        .SetFont(bold).SetFontSize(12).SetFontColor(new DeviceRgb(30, 64, 175)).SetMargin(0)
                        .SetFixedPosition(1, 310, 640, 235));

                    doc.Add(new Paragraph("ช่องที่ 3 (x=50, y=560)\nที่อยู่: 99/1 ถนนสุขุมวิท แขวงคลองตัน เขตคลองเตย กรุงเทพมหานคร 10110")
                        .SetFontSize(12).SetMargin(0)
                        .SetFixedPosition(1, 50, 558, 495));

                    // ป้ายตราประทับมุมขวาล่าง
                    var stamp = new Div()
                        .SetFixedPosition(1, 390, 460, 165)
                        .SetPadding(8)
                        .SetBorder(new SolidBorder(new DeviceRgb(220, 38, 38), 2f))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph("APPROVED / อนุมัติแล้ว").SetFont(bold).SetMargin(0).SetFontColor(new DeviceRgb(220, 38, 38)));
                    doc.Add(stamp);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Fixed Positioning (X, Y)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดลองปรับพิกัด SetFixedPosition(1, x, y, width)"}]}]""",
            Tip: "จำไว้ว่าใน SetFixedPosition(page, left, bottom, width) ค่า y คือระยะจาก 'ขอบล่างสุด' ของหน้ากระดาษขึ้นมาด้านบน"
        ),

        // ==================== MODULE 3: TABLES MASTERY ====================
        new LessonItem(
            Id: "table",
            Order: 8,
            Module: "Module 3: ตารางขั้นสูง (Tables)",
            Title: "8. Table (การสร้างตารางพื้นฐาน)",
            ThaiSubtitle: "สร้าง Table, UseAllAvailableWidth, AddHeaderCell และ AddFooterCell",
            Summary: "พื้นฐานการสร้างตารางใน iText 7.2.6 พร้อมหัวตารางที่ซ้ำอัตโนมัติเมื่อขึ้นหน้าใหม่และท้ายตารางสรุปผล",
            ExplanationHtml: """
                <p>ตารางใน iText 7.2.6 สร้างด้วยคลาส <code>Table</code> โดยกำหนดจำนวนคอลัมน์หรือสัดส่วนความกว้าง แล้วเติมข้อมูลด้วย <code>AddHeaderCell()</code> (หัวตารางซ้ำอัตโนมัติเมื่อล้นหน้า), <code>AddCell()</code> และ <code>AddFooterCell()</code></p>
                """,
            KeyApis: "new Table(), UseAllAvailableWidth(), AddHeaderCell(), AddCell(), AddFooterCell()",
            SampleCode: """
                // บทเรียนที่ 8: Table - การสร้างตารางพร้อม Header และ Footer ของตาราง
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    doc.Add(new Paragraph("บทเรียนที่ 8: การสร้าง Table ใน iText 7.2.6")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(12));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 15, 55, 30 }))
                        .UseAllAvailableWidth();

                    // หัวตาราง (Header Cells)
                    string[] headers = { "ลำดับ", "รายการสินค้า", "ราคา (บาท)" };
                    foreach (var h in headers)
                    {
                        table.AddHeaderCell(new Cell()
                            .SetBackgroundColor(new DeviceRgb(30, 41, 59))
                            .SetFontColor(ColorConstants.WHITE)
                            .SetFont(bold).SetPadding(7)
                            .Add(new Paragraph(h)));
                    }

                    // ข้อมูลในตาราง
                    var items = new[] { ("1", "คอร์สเรียน iText 7.2.6", "1,500.00"), ("2", "คู่มือ PDF Security", "450.00"), ("3", "ชุดตัวอย่างโค้ด .NET", "350.00") };
                    foreach (var (no, name, price) in items)
                    {
                        table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph(no)));
                        table.AddCell(new Cell().SetPadding(6).Add(new Paragraph(name)));
                        table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph(price)));
                    }

                    // ท้ายตาราง (Footer Cells)
                    table.AddFooterCell(new Cell(1, 2).SetPadding(7).SetBackgroundColor(new DeviceRgb(241, 245, 249))
                        .SetFont(bold).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("รวมทั้งสิ้น")));
                    table.AddFooterCell(new Cell().SetPadding(7).SetBackgroundColor(new DeviceRgb(241, 245, 249))
                        .SetFont(bold).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("2,300.00")));

                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"ตัวอย่างตารางสินค้า","bold":true}]},{"type":"table","tableRows":[["ลำดับ","รายการ","ราคา"],["1","คอร์ส iText 7.2.6","1,500"],["2","คู่มือ PDF","450"]]}]""",
            Tip: "AddHeaderCell() จะแสดงหัวตารางซ้ำอัตโนมัติทุกครั้งที่ตารางยาวเกิน 1 หน้ากระดาษ"
        ),

        new LessonItem(
            Id: "column",
            Order: 9,
            Module: "Module 3: ตารางขั้นสูง (Tables)",
            Title: "9. Column (การกำหนดขนาดคอลัมน์)",
            ThaiSubtitle: "PercentArray vs PointArray และ FixedLayout vs AutoLayout",
            Summary: "เปรียบเทียบการกำหนดความกว้างคอลัมน์แบบเปอร์เซ็นต์ แบบพิกเซล/พอยต์คงที่ และการล็อกเลย์เอาต์ด้วย SetFixedLayout()",
            ExplanationHtml: """
                <p>iText 7.2.6 รองรับการกำหนดความกว้างคอลัมน์ได้ 2 แบบหลัก:</p>
                <ul>
                    <li><code>UnitValue.CreatePercentArray(new float[] { 1, 3, 2 })</code> — แบ่งสัดส่วนเป็นเปอร์เซ็นต์เทียบความกว้างตาราง</li>
                    <li><code>UnitValue.CreatePointArray(new float[] { 60, 200, 120 })</code> — กำหนดขนาดคงที่หน่วย Point (1 นิ้ว = 72pt)</li>
                    <li><code>table.SetFixedLayout()</code> — บังคับให้คอลัมน์กว้างตามที่กำหนดเป๊ะๆ แม้ข้อความจะยาว</li>
                </ul>
                """,
            KeyApis: "UnitValue.CreatePercentArray(), UnitValue.CreatePointArray(), SetFixedLayout()",
            SampleCode: """
                // บทเรียนที่ 9: Column - การควบคุมขนาดคอลัมน์แบบ Percent และ Point
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    doc.Add(new Paragraph("1. ตารางแบบสัดส่วนเปอร์เซ็นต์ (10% : 60% : 30%)")
                        .SetFont(bold).SetMarginBottom(6));

                    var percentTable = new Table(UnitValue.CreatePercentArray(new float[] { 10, 60, 30 }))
                        .UseAllAvailableWidth().SetFixedLayout().SetMarginBottom(18);
                    percentTable.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(219, 234, 254)).Add(new Paragraph("10%").SetFont(bold)));
                    percentTable.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(219, 234, 254)).Add(new Paragraph("60% (คอลัมน์รายละเอียดกว้างสุด)").SetFont(bold)));
                    percentTable.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(219, 234, 254)).Add(new Paragraph("30%").SetFont(bold)));
                    percentTable.AddCell("A1");
                    percentTable.AddCell("ข้อความยาวจะตัดบรรทัดภายในคอลัมน์ 60% โดยไม่ดันคอลัมน์อื่นเพราะใช้ SetFixedLayout()");
                    percentTable.AddCell("หมายเหตุ");
                    doc.Add(percentTable);

                    doc.Add(new Paragraph("2. ตารางแบบกำหนดขนาดคงที่ (80pt : 180pt : 100pt)")
                        .SetFont(bold).SetMarginBottom(6));

                    var pointTable = new Table(UnitValue.CreatePointArray(new float[] { 80, 180, 100 }))
                        .SetHorizontalAlignment(HorizontalAlignment.CENTER);
                    pointTable.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(241, 245, 249)).Add(new Paragraph("80 pt")));
                    pointTable.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(241, 245, 249)).Add(new Paragraph("180 pt")));
                    pointTable.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(241, 245, 249)).Add(new Paragraph("100 pt")));
                    doc.Add(pointTable);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"table","tableRows":[["คอลัมน์ 1","คอลัมน์ 2","คอลัมน์ 3"],["ข้อมูล A","ข้อมูล B","ข้อมูล C"]]}]""",
            Tip: "หากใช้ตารางที่มีข้อมูลเยอะ แนะนำให้เรียก SetFixedLayout() เพื่อความเร็วในการเรนเดอร์และควบคุมความกว้างให้แม่นยำ"
        ),

        new LessonItem(
            Id: "row",
            Order: 10,
            Module: "Module 3: ตารางขั้นสูง (Tables)",
            Title: "10. Row (การจัดการแถวในตาราง)",
            ThaiSubtitle: "Zebra Striping (สลับสีแถว), StartNewRow() และความสูงแถว",
            Summary: "เรียนรู้การควบคุมแถวในตาราง การทำสีสลับแถวให้อ่านง่าย และการสั่งขึ้นแถวใหม่ด้วย StartNewRow()",
            ExplanationHtml: """
                <p>ใน iText 7.2.6 ตารางจะจัดเรียง Cell ลงแถวให้อัตโนมัติเมื่อครบจำนวนคอลัมน์ แต่เราสามารถควบคุมแถวเพิ่มเติมได้ เช่น:</p>
                <ul>
                    <li><strong>Zebra Striping:</strong> สลับสีพื้นหลังแถวคู่/คี่เพื่อให้อ่านตารางข้อมูลยาวๆ ได้ง่าย</li>
                    <li><code>table.StartNewRow()</code> — บังคับขึ้นแถวใหม่ทันทีแม้แถวเดิมยังไม่เต็มคอลัมน์</li>
                    <li><code>cell.SetHeight(30)</code> หรือ <code>SetMinHeight(28)</code> — กำหนดความสูงขั้นต่ำของแถว</li>
                </ul>
                """,
            KeyApis: "table.StartNewRow(), SetMinHeight(), SetKeepTogether(true)",
            SampleCode: """
                // บทเรียนที่ 10: Row - การทำแถวสลับสี (Zebra Striping) และ StartNewRow()
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    doc.Add(new Paragraph("บทเรียนที่ 10: การจัดการ Row และแถวสลับสี")
                        .SetFont(bold).SetFontSize(17).SetMarginBottom(10));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 15, 50, 35 }))
                        .UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(15, 23, 42)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("รหัส")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(15, 23, 42)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("ชื่อพนักงาน")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(15, 23, 42)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("แผนก")));

                    var rows = new[]
                    {
                        ("EMP-01", "สมชาย ใจดี", "วิศวกรรมซอฟต์แวร์"),
                        ("EMP-02", "สมหญิง รักเรียน", "ออกแบบ UX/UI"),
                        ("EMP-03", "อนันต์ พัฒนา", "ความปลอดภัยไซเบอร์"),
                        ("EMP-04", "นภา สดใส", "วิเคราะห์ข้อมูล"),
                        ("EMP-05", "กิตติ ประสบผล", "บริหารโครงการ")
                    };

                    for (int i = 0; i < rows.Length; i++)
                    {
                        Color bg = (i % 2 == 1) ? new DeviceRgb(241, 245, 249) : ColorConstants.WHITE;
                        var (id, name, dept) = rows[i];

                        table.AddCell(new Cell().SetBackgroundColor(bg).SetMinHeight(24).SetVerticalAlignment(VerticalAlignment.MIDDLE).SetPadding(5).Add(new Paragraph(id)));
                        table.AddCell(new Cell().SetBackgroundColor(bg).SetMinHeight(24).SetVerticalAlignment(VerticalAlignment.MIDDLE).SetPadding(5).Add(new Paragraph(name)));
                        table.AddCell(new Cell().SetBackgroundColor(bg).SetMinHeight(24).SetVerticalAlignment(VerticalAlignment.MIDDLE).SetPadding(5).Add(new Paragraph(dept)));
                    }

                    // ตัวอย่าง StartNewRow(): ใส่แค่ 1 เซลล์แล้วบังคับขึ้นแถวใหม่
                    table.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(254, 243, 199)).SetPadding(6).Add(new Paragraph("หมายเหตุ")));
                    table.StartNewRow();
                    table.AddCell(new Cell(1, 3).SetBackgroundColor(new DeviceRgb(254, 249, 195)).SetPadding(6).Add(new Paragraph("แถวนี้ขึ้นใหม่ด้วยคำสั่ง table.StartNewRow()")));

                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"table","tableRows":[["รหัส","ชื่อ","แผนก"],["01","สมชาย","ไอที"],["02","สมหญิง","ออกแบบ"],["03","อนันต์","ความปลอดภัย"]]}]""",
            Tip: "การกำหนด SetVerticalAlignment(VerticalAlignment.MIDDLE) คู่กับ SetMinHeight() จะทำให้ข้อความในแถวอยู่กึ่งกลางแนวตั้งอย่างสวยงาม"
        ),

        new LessonItem(
            Id: "cell",
            Order: 11,
            Module: "Module 3: ตารางขั้นสูง (Tables)",
            Title: "11. Cell (การตกแต่งเซลล์)",
            ThaiSubtitle: "Border เฉพาะด้าน, Border.NO_BORDER, Padding และ Alignment ใน Cell",
            Summary: "ปรับแต่ง Cell ให้สวยงามระดับเอกสารมืออาชีพ เช่น ตารางสไตล์มินิมอลที่มีเฉพาะเส้นขอบล่าง หรือเน้นสีเฉพาะเซลล์สำคัญ",
            ExplanationHtml: """
                <p>ทุก <code>Cell</code> สามารถกำหนดเส้นขอบแยกทั้ง 4 ด้านได้อิสระ (<code>SetBorderTop</code>, <code>SetBorderBottom</code>, <code>SetBorderLeft</code>, <code>SetBorderRight</code>) หรือลบเส้นขอบทั้งหมดด้วย <code>SetBorder(Border.NO_BORDER)</code></p>
                """,
            KeyApis: "SetBorder(Border.NO_BORDER), SetBorderBottom(), SetPadding(), SetBackgroundColor()",
            SampleCode: """
                // บทเรียนที่ 11: Cell - การตกแต่งเส้นขอบสไตล์มินิมอลและ Padding
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    doc.Add(new Paragraph("บทเรียนที่ 11: ตารางสไตล์มินิมอล (Borderless + เส้นขอบล่าง)")
                        .SetFont(bold).SetFontSize(17).SetMarginBottom(12));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 40, 30, 30 }))
                        .UseAllAvailableWidth();

                    var headerBorder = new SolidBorder(new DeviceRgb(30, 64, 175), 2f);
                    var rowBorder = new SolidBorder(new DeviceRgb(226, 232, 240), 1f);

                    string[] cols = { "หัวข้อการประเมิน", "คะแนนที่ได้", "สถานะ" };
                    foreach (var c in cols)
                    {
                        table.AddHeaderCell(new Cell()
                            .SetBorder(Border.NO_BORDER)
                            .SetBorderBottom(headerBorder)
                            .SetPaddingTop(8).SetPaddingBottom(8)
                            .Add(new Paragraph(c).SetFont(bold).SetFontColor(new DeviceRgb(30, 64, 175))));
                    }

                    void AddMinimalRow(string topic, string score, string status, bool pass)
                    {
                        table.AddCell(new Cell().SetBorder(Border.NO_BORDER).SetBorderBottom(rowBorder).SetPadding(8).Add(new Paragraph(topic)));
                        table.AddCell(new Cell().SetBorder(Border.NO_BORDER).SetBorderBottom(rowBorder).SetPadding(8).Add(new Paragraph(score)));
                        table.AddCell(new Cell().SetBorder(Border.NO_BORDER).SetBorderBottom(rowBorder).SetPadding(8)
                            .SetBackgroundColor(pass ? new DeviceRgb(220, 252, 231) : new DeviceRgb(254, 226, 226))
                            .SetFontColor(pass ? new DeviceRgb(22, 101, 52) : new DeviceRgb(153, 27, 27))
                            .SetFont(bold).SetTextAlignment(TextAlignment.CENTER)
                            .Add(new Paragraph(status)));
                    }

                    AddMinimalRow("ความรู้เรื่อง Font & Text", "95 / 100", "ผ่านดีเยี่ยม", true);
                    AddMinimalRow("การออกแบบ Table & Cell", "88 / 100", "ผ่าน", true);
                    AddMinimalRow("ความปลอดภัย Encrypt/Sign", "55 / 100", "ควรทบทวน", false);

                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"table","tableRows":[["หัวข้อ","คะแนน","สถานะ"],["Font & Text","95","ผ่าน"],["Table & Cell","88","ผ่าน"]]}]""",
            Tip: "การลบเส้นขอบแนวตั้งด้วย SetBorder(Border.NO_BORDER) แล้วเหลือเฉพาะ SetBorderBottom() จะทำให้ตารางดูทันสมัยและสะอาดตาขึ้นมาก"
        ),

        new LessonItem(
            Id: "merge-cell",
            Order: 12,
            Module: "Module 3: ตารางขั้นสูง (Tables)",
            Title: "12. Merge Cell (การผสานเซลล์)",
            ThaiSubtitle: "ผสานแนวนอน (Colspan) และแนวตั้ง (Rowspan) ด้วย new Cell(rowspan, colspan)",
            Summary: "สร้างตารางที่ซับซ้อน เช่น ใบแจ้งหนี้ ตารางเรียน หรือรายงานสรุปยอด โดยใช้ rowspan และ colspan",
            ExplanationHtml: """
                <p>การผสานเซลล์ใน iText 7.2.6 ทำได้ง่ายมากผ่าน Constructor ของ <code>Cell</code>:</p>
                <ul>
                    <li><code>new Cell(1, 3)</code> — ผสาน <strong>3 คอลัมน์</strong> ในแถวเดียวกัน (Colspan = 3)</li>
                    <li><code>new Cell(2, 1)</code> — ผสาน <strong>2 แถว</strong> ในคอลัมน์เดียวกัน (Rowspan = 2)</li>
                    <li><code>new Cell(2, 2)</code> — ผสานทั้ง 2 แถวและ 2 คอลัมน์พร้อมกัน</li>
                </ul>
                """,
            KeyApis: "new Cell(int rowspan, int colspan)",
            SampleCode: """
                // บทเรียนที่ 12: Merge Cell - การผสานเซลล์ทั้ง Colspan และ Rowspan
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    doc.Add(new Paragraph("บทเรียนที่ 12: Merge Cell (Rowspan & Colspan)")
                        .SetFont(bold).SetFontSize(17).SetMarginBottom(12));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 25, 25, 25, 25 }))
                        .UseAllAvailableWidth();

                    // Colspan = 4: หัวตารางรวมทั้ง 4 คอลัมน์
                    table.AddCell(new Cell(1, 4)
                        .SetBackgroundColor(new DeviceRgb(30, 58, 138))
                        .SetFontColor(ColorConstants.WHITE)
                        .SetFont(bold).SetFontSize(14).SetPadding(8)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph("รายงานยอดขายประจำไตรมาส (Colspan = 4)")));

                    // Rowspan = 2 สำหรับคอลัมน์แรก และ Colspan = 2 สำหรับคอลัมน์กลาง
                    table.AddCell(new Cell(2, 1)
                        .SetBackgroundColor(new DeviceRgb(219, 234, 254))
                        .SetFont(bold).SetTextAlignment(TextAlignment.CENTER)
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .Add(new Paragraph("ภูมิภาค\n(Rowspan = 2)")));

                    table.AddCell(new Cell(1, 2)
                        .SetBackgroundColor(new DeviceRgb(224, 231, 255))
                        .SetFont(bold).SetTextAlignment(TextAlignment.CENTER).SetPadding(6)
                        .Add(new Paragraph("ยอดขาย (Colspan = 2)")));

                    table.AddCell(new Cell(2, 1)
                        .SetBackgroundColor(new DeviceRgb(219, 234, 254))
                        .SetFont(bold).SetTextAlignment(TextAlignment.CENTER)
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .Add(new Paragraph("รวมทั้งสิ้น\n(Rowspan = 2)")));

                    // แถวย่อยใต้ "ยอดขาย"
                    table.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(241, 245, 249)).SetFont(bold).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("ออนไลน์")));
                    table.AddCell(new Cell().SetBackgroundColor(new DeviceRgb(241, 245, 249)).SetFont(bold).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("หน้าร้าน")));

                    // ข้อมูลแถวปกติ
                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("กรุงเทพฯ")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("120,000")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("85,000")));
                    table.AddCell(new Cell().SetPadding(6).SetFont(bold).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("205,000")));

                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("ต่างจังหวัด")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("95,000")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("60,000")));
                    table.AddCell(new Cell().SetPadding(6).SetFont(bold).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("155,000")));

                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"ตัวอย่าง Merge Cell","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่แท็บ C# Code Editor เพื่อดูและลองแก้ค่า new Cell(rowspan, colspan) ได้เลยครับ"}]}]""",
            Tip: "จำลำดับพารามิเตอร์ให้แม่น: new Cell(rowspan, colspan) — แถว (Row) มาก่อน คอลัมน์ (Col) เสมอ!"
        ),

        // ==================== MODULE 4: SECURITY & PROTECTION ====================
        new LessonItem(
            Id: "encrypt",
            Order: 13,
            Module: "Module 4: ความปลอดภัย (Security)",
            Title: "13. Encrypt (การเข้ารหัสไฟล์ PDF)",
            ThaiSubtitle: "ตั้งรหัสผ่านเปิดไฟล์ (User/Owner Password) และสิทธิ์ด้วย AES-256",
            Summary: "ปกป้องไฟล์ PDF ความลับด้วย WriterProperties.SetStandardEncryption() พร้อมกำหนดสิทธิ์การพิมพ์และห้ามคัดลอกข้อความ",
            ExplanationHtml: """
                <p>การเข้ารหัส PDF ใน iText 7.2.6 ใช้ <code>WriterProperties().SetStandardEncryption(...)</code> โดยกำหนดได้ 4 ส่วน:</p>
                <ul>
                    <li><strong>User Password:</strong> รหัสผ่านที่ต้องกรอกก่อนเปิดอ่านไฟล์ (ลองรันโค้ดนี้แล้วกรอกรหัส <code>1234</code>)</li>
                    <li><strong>Owner Password:</strong> รหัสผ่านระดับผู้ดูแลเพื่อปลดล็อกสิทธิ์ทั้งหมด</li>
                    <li><strong>Permissions:</strong> เช่น <code>EncryptionConstants.ALLOW_PRINTING</code> (อนุญาตพิมพ์ แต่ห้ามคัดลอกข้อความ)</li>
                    <li><strong>Algorithm:</strong> แนะนำ <code>EncryptionConstants.ENCRYPTION_AES_256</code></li>
                </ul>
                """,
            KeyApis: "WriterProperties().SetStandardEncryption(), EncryptionConstants.ENCRYPTION_AES_256, ALLOW_PRINTING",
            SampleCode: """
                // บทเรียนที่ 13: Encrypt - เข้ารหัสไฟล์ PDF ด้วย AES-256 (รหัสเปิดไฟล์: 1234)
                var ms = new MemoryStream();

                var writerProps = new WriterProperties().SetStandardEncryption(
                    Encoding.UTF8.GetBytes("1234"),       // User Password (รหัสเปิดอ่าน)
                    Encoding.UTF8.GetBytes("admin9999"),  // Owner Password (รหัสผู้ดูแล)
                    EncryptionConstants.ALLOW_PRINTING,   // อนุญาตให้พิมพ์ได้ แต่ห้ามคัดลอก/แก้ไข
                    EncryptionConstants.ENCRYPTION_AES_256
                );

                using (var writer = new PdfWriter(ms, writerProps))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(14);

                    doc.Add(new Paragraph("เอกสารลับ (Encrypted PDF - AES 256)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(185, 28, 28)));
                    doc.Add(new Paragraph("ไฟล์นี้ถูกเข้ารหัสด้วย User Password = \"1234\" และ Owner Password = \"admin9999\""));
                    doc.Add(new Paragraph("สิทธิ์ที่อนุญาต: ALLOW_PRINTING เท่านั้น (ไม่อนุญาตให้ Copy หรือ Modify)"));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"เอกสารที่ต้องการเข้ารหัส","bold":true,"color":"#b91c1c"}]},{"type":"paragraph","align":"left","runs":[{"text":"ติ๊กเลือก 'เข้ารหัส PDF (Encrypt)' ในแถบตั้งค่า PDF ด้านล่างเพื่อใส่รหัสผ่าน"}]}]""",
            Tip: "ถ้าเบราว์เซอร์ถามรหัสผ่านตอนแสดง Preview ให้พิมพ์ 1234 เพื่อปลดล็อกดูเอกสารครับ"
        ),

        new LessonItem(
            Id: "encrypt-permission",
            Order: 14,
            Module: "Module 4: ความปลอดภัย (Security)",
            Title: "13.2 Encrypt Permission (กำหนดสิทธิ์ PDF ละเอียด)",
            ThaiSubtitle: "ควบคุมสิทธิ์พิมพ์, คัดลอก, แก้ไข, กรอกฟอร์ม และเปิดดูได้โดยไม่ต้องใส่รหัสผ่าน (Owner-only)",
            Summary: "เจาะลึกการรวมสิทธิ์ด้วย Bitwise OR (|) ใน EncryptionConstants เช่น อนุญาตให้เปิดอ่านได้ทันทีโดยไม่ถามรหัส แต่ห้าม Copy และห้ามแก้ไข!",
            ExplanationHtml: """
                <p>เทคนิคที่นิยมมากในองค์กรคือ <strong>ตั้ง User Password เป็น <code>null</code> และตั้งเฉพาะ Owner Password</strong> เพื่อที่ผู้ใช้เปิดอ่าน PDF ได้ทันทีโดยไม่ต้องกรอกรหัสผ่าน แต่ถูกจำกัดสิทธิ์ตาม Flags ที่กำหนดด้วยตัวดำเนินการ <code>|</code>:</p>
                <ul>
                    <li><code>EncryptionConstants.ALLOW_PRINTING</code> — อนุญาตพิมพ์ความละเอียดสูง</li>
                    <li><code>EncryptionConstants.ALLOW_COPY</code> — อนุญาตคัดลอกข้อความ/รูปภาพ</li>
                    <li><code>EncryptionConstants.ALLOW_MODIFY_CONTENTS</code> — อนุญาตแก้ไขเนื้อหา</li>
                    <li><code>EncryptionConstants.ALLOW_FILL_IN</code> — อนุญาตกรอกฟอร์ม AcroForm</li>
                    <li><code>EncryptionConstants.ALLOW_MODIFY_ANNOTATIONS</code> — อนุญาตคอมเมนต์/ไฮไลต์</li>
                    <li><code>0</code> — ปิดทุกสิทธิ์ (เปิดอ่านได้อย่างเดียว ห้ามพิมพ์ ห้ามคัดลอก ห้ามแก้)</li>
                </ul>
                """,
            KeyApis: "SetStandardEncryption(null, ownerPwd, permissions, ENCRYPTION_AES_256), ALLOW_PRINTING | ALLOW_FILL_IN",
            SampleCode: """
                // บทเรียนที่ 13.2: Encrypt Permission - เปิดอ่านได้ทันที (UserPwd = null) แต่ควบคุมสิทธิ์ละเอียด!
                var ms = new MemoryStream();

                // รวมหลายสิทธิ์ด้วยตัวดำเนินการ | (Bitwise OR)
                // ตัวอย่างนี้: อนุญาตให้ "พิมพ์" และ "กรอกฟอร์ม" เท่านั้น (ห้าม Copy ข้อความ และห้ามแก้ไขเนื้อหา)
                int permissions =
                    EncryptionConstants.ALLOW_PRINTING |
                    EncryptionConstants.ALLOW_FILL_IN |
                    EncryptionConstants.ALLOW_SCREENREADERS;

                // ถ้าส่ง userPassword = null จะเปิดอ่านได้ทันทีโดยไม่ถามรหัส แต่ติดล็อกสิทธิ์ทั้งหมด!
                var writerProps = new WriterProperties().SetStandardEncryption(
                    null,                                 // User Password = null (เปิดดูได้ทันที)
                    Encoding.UTF8.GetBytes("owner@2026"), // Owner Password (ใช้ปลดล็อกสิทธิ์)
                    permissions,
                    EncryptionConstants.ENCRYPTION_AES_256
                );

                using (var writer = new PdfWriter(ms, writerProps))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12.5f);

                    doc.Add(new Paragraph("บทเรียนที่ 13.2: การกำหนดสิทธิ์เอกสาร PDF (Encrypt Permissions)")
                        .SetFont(bold).SetFontSize(17).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(8));
                    doc.Add(new Paragraph("ไฟล์นี้ตั้ง User Password = null จึงเปิดอ่านได้ทันทีโดยไม่ถามรหัส แต่จำกัดสิทธิ์ดังตารางด้านล่าง:").SetMarginBottom(10));

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 42, 38, 20 })).UseAllAvailableWidth();
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("Constant (EncryptionConstants)")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("ความหมาย")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph("สถานะไฟล์นี้")));

                    var rows = new[]
                    {
                        ("ALLOW_PRINTING", "อนุญาตให้พิมพ์เอกสาร", "✅ อนุญาต"),
                        ("ALLOW_FILL_IN", "อนุญาตให้กรอกแบบฟอร์ม", "✅ อนุญาต"),
                        ("ALLOW_SCREENREADERS", "โปรแกรมอ่านหน้าจอ (Accessibility)", "✅ อนุญาต"),
                        ("ALLOW_COPY", "คัดลอกข้อความและรูปภาพ", "❌ ห้าม"),
                        ("ALLOW_MODIFY_CONTENTS", "แก้ไขเนื้อหาในไฟล์", "❌ ห้าม"),
                        ("ALLOW_ASSEMBLY", "แทรก/ลบ/หมุนหน้าเอกสาร", "❌ ห้าม")
                    };
                    foreach (var (flag, desc, st) in rows)
                    {
                        table.AddCell(new Cell().SetPadding(5).Add(new Paragraph(flag).SetFont(bold).SetFontSize(11)));
                        table.AddCell(new Cell().SetPadding(5).Add(new Paragraph(desc)));
                        table.AddCell(new Cell().SetPadding(5).SetTextAlignment(TextAlignment.CENTER).Add(new Paragraph(st)));
                    }
                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Encrypt Permissions","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดลองปรับ Bitwise Permissions ใน EncryptionConstants"}]}]""",
            Tip: "ถ้าต้องการล็อกไม่ให้คัดลอกข้อความแต่ยังให้ลูกค้าเปิดใบแจ้งหนี้อ่านได้ทันที ให้ส่ง userPassword = null และกำหนดเฉพาะ ownerPassword + permissions ครับ"
        ),

        new LessonItem(
            Id: "decrypt",
            Order: 14,
            Module: "Module 4: ความปลอดภัย (Security)",
            Title: "14. Decrypt (การถอดรหัสไฟล์ PDF)",
            ThaiSubtitle: "เปิดอ่านไฟล์ที่เข้ารหัสด้วย ReaderProperties.SetPassword() และบันทึกเป็นไฟล์ไร้รหัส",
            Summary: "เรียนรู้วิธีใช้ Owner/User Password เปิดไฟล์ PDF ที่ถูกเข้ารหัส เพื่อถอดรหัส (Decrypt) หรืออ่านข้อความออกมา",
            ExplanationHtml: """
                <p>การถอดรหัส PDF ทำได้โดยส่งรหัสผ่านเข้าไปใน <code>ReaderProperties().SetPassword(...)</code> แล้วสร้าง <code>PdfDocument(reader, writer)</code> โดยที่ <code>writer</code> ไม่ได้ตั้ง Encryption — ผลลัพธ์ที่ได้คือไฟล์ PDF ที่ถอดรหัสสมบูรณ์แล้ว</p>
                <p>โค้ดตัวอย่างด้านล่างจะสาธิตครบวงจร: สร้างไฟล์ที่เข้ารหัส -> ถอดรหัสด้วย Owner Password -> เพิ่มข้อความยืนยันว่าถอดรหัสสำเร็จ!</p>
                """,
            KeyApis: "ReaderProperties().SetPassword(), new PdfReader(stream, readerProps), PdfDocument(reader, writer)",
            SampleCode: """
                // บทเรียนที่ 14: Decrypt - สร้างไฟล์เข้ารหัสแล้วถอดรหัสกลับเป็นไฟล์เปิดได้ทันที
                // ขั้นที่ 1: จำลองไฟล์ PDF ที่ถูกเข้ารหัสไว้ด้วยรหัส "secret123"
                byte[] encryptedPdf;
                using (var encMs = new MemoryStream())
                {
                    var encProps = new WriterProperties().SetStandardEncryption(
                        Encoding.UTF8.GetBytes("user123"),
                        Encoding.UTF8.GetBytes("secret123"),
                        EncryptionConstants.ALLOW_PRINTING,
                        EncryptionConstants.ENCRYPTION_AES_256);

                    using (var encWriter = new PdfWriter(encMs, encProps))
                    using (var encPdf = new PdfDocument(encWriter))
                    using (var encDoc = new Document(encPdf, PageSize.A4))
                    {
                        encDoc.SetFont(CreateThaiFont()).SetFontSize(14);
                        encDoc.Add(new Paragraph("ข้อความต้นฉบับที่เคยถูกเข้ารหัสด้วย AES-256").SetFont(CreateThaiBoldFont()).SetFontSize(16));
                        encDoc.Add(new Paragraph("ก่อนหน้านี้ไฟล์นี้ต้องใช้รหัสผ่านเพื่อเปิดอ่าน"));
                    }
                    encryptedPdf = encMs.ToArray();
                }

                // ขั้นที่ 2: ถอดรหัส (Decrypt) ด้วย ReaderProperties.SetPassword()
                var decMs = new MemoryStream();
                var readerProps = new ReaderProperties()
                    .SetPassword(Encoding.UTF8.GetBytes("secret123"));

                using (var reader = new PdfReader(new MemoryStream(encryptedPdf), readerProps))
                using (var writer = new PdfWriter(decMs)) // ไม่ใส่ Encryption = ถอดรหัส!
                using (var pdf = new PdfDocument(reader, writer))
                using (var doc = new Document(pdf))
                {
                    doc.SetFont(CreateThaiFont()).SetFontSize(13);
                    doc.Add(new Paragraph("\n[สถานะ: ถอดรหัส (Decrypt) สำเร็จแล้ว!]")
                        .SetFont(CreateThaiBoldFont())
                        .SetFontColor(new DeviceRgb(22, 163, 74)));
                    doc.Add(new Paragraph("ไฟล์นี้สามารถเปิดอ่านได้ทันทีโดยไม่ต้องกรอกรหัสผ่านอีกต่อไป"));
                }
                return decMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"การถอดรหัส PDF (Decrypt)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่แท็บ C# Code Editor เพื่อรันตัวอย่างการ Encrypt -> Decrypt แบบครบวงจร"}]}]""",
            Tip: "การถอดรหัสเพื่อบันทึกใหม่โดยไม่มีรหัสผ่าน ควรใช้ Owner Password ใน ReaderProperties เพื่อให้มีสิทธิ์แก้ไขเอกสารสมบูรณ์"
        ),

        new LessonItem(
            Id: "watermark",
            Order: 15,
            Module: "Module 4: ความปลอดภัย (Security)",
            Title: "15. Watermark (ลายน้ำเหนือข้อความ / หลังข้อความ)",
            ThaiSubtitle: "เปรียบเทียบลายน้ำอยู่ด้านหน้า (NewContentStreamAfter) vs ด้านหลังข้อความ (NewContentStreamBefore)",
            Summary: "สร้างลายน้ำเอียง 45 องศา โปร่งแสงด้วย PdfExtGState พร้อมเทคนิคเลือกว่าจะให้ลายน้ำอยู่เหนือข้อความหรือซ่อนอยู่ด้านหลังข้อความ",
            ExplanationHtml: """
                <p>ใน iText 7.2.6 เราเลือกตำแหน่งชั้น (Layer) ของลายน้ำได้ 2 แบบ:</p>
                <ul>
                    <li><strong>เหนือข้อความ (Foreground):</strong> ใช้ <code>page.NewContentStreamAfter()</code> — ลายน้ำจะวาดทับด้านบนข้อความและตาราง (นิยมใช้คู่กับ <code>SetFillOpacity(0.18f)</code> เพื่อไม่ให้บังจนอ่านไม่ออก)</li>
                    <li><strong>หลังข้อความ (Background):</strong> ใช้ <code>page.NewContentStreamBefore()</code> — ลายน้ำจะวาดก่อนเนื้อหา ทำให้ตัวหนังสือและกล่องสีทับอยู่ด้านบนลายน้ำ อ่านเนื้อหาได้คมชัด 100%</li>
                </ul>
                """,
            KeyApis: "page.NewContentStreamAfter(), page.NewContentStreamBefore(), PdfExtGState.SetFillOpacity(), ShowTextAligned()",
            SampleCode: """
                // บทเรียนที่ 15: Watermark - เปรียบเทียบ "เหนือข้อความ (หน้า 1)" vs "หลังข้อความ (หน้า 2)"
                class WatermarkEventHandler : IEventHandler
                {
                    private readonly PdfFont _bold;
                    public WatermarkEventHandler(PdfFont bold) => _bold = bold;

                    public void HandleEvent(Event currentEvent)
                    {
                        var docEvent = (PdfDocumentEvent)currentEvent;
                        var pdf = docEvent.GetDocument();
                        var page = docEvent.GetPage();
                        var size = page.GetPageSize();
                        int pageNum = pdf.GetPageNumber(page);

                        // หน้า 1 = เหนือข้อความ (After), หน้า 2 = หลังข้อความ (Before)
                        bool putBehindText = (pageNum == 2);
                        var stream = putBehindText
                            ? page.NewContentStreamBefore()   // วาดด้านหลังข้อความ
                            : page.NewContentStreamAfter();   // วาดทับด้านหน้าข้อความ

                        string label = putBehindText ? "หลังข้อความ (BEHIND)" : "เหนือข้อความ (OVER)";
                        var color = putBehindText ? new DeviceRgb(37, 99, 235) : new DeviceRgb(220, 38, 38);

                        var pdfCanvas = new PdfCanvas(stream, page.GetResources(), pdf);
                        pdfCanvas.SaveState();
                        pdfCanvas.SetExtGState(new PdfExtGState().SetFillOpacity(putBehindText ? 0.25f : 0.22f));

                        using var canvas = new Canvas(pdfCanvas, size);
                        canvas.SetFont(_bold).SetFontSize(46).SetFontColor(color);
                        canvas.ShowTextAligned(
                            new Paragraph(label),
                            size.GetWidth() / 2,
                            size.GetHeight() / 2,
                            pageNum,
                            TextAlignment.CENTER,
                            VerticalAlignment.MIDDLE,
                            (float)(Math.PI / 4) // เอียง 45 องศา
                        );
                        pdfCanvas.RestoreState();
                    }
                }

                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new WatermarkEventHandler(bold));

                    using var doc = new Document(pdf, PageSize.A4);
                    doc.SetFont(regular).SetFontSize(14);

                    // หน้า 1: ทดสอบลายน้ำเหนือข้อความ (NewContentStreamAfter)
                    doc.Add(new Paragraph("หน้า 1: ลายน้ำอยู่ 'เหนือข้อความ' (NewContentStreamAfter)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(185, 28, 28)));
                    doc.Add(new Paragraph("สังเกตกล่องสีด้านล่าง: ลายน้ำสีแดงจะวาดทับอยู่ด้านบนของกล่องสีและข้อความ").SetMarginBottom(160));
                    doc.Add(new Div()
                        .SetPadding(24)
                        .SetBackgroundColor(new DeviceRgb(254, 240, 138))
                        .SetBorder(new SolidBorder(new DeviceRgb(202, 138, 4), 1.5f))
                        .Add(new Paragraph("กล่องทดสอบ Layer (หน้า 1): ลายน้ำจะทับอยู่ด้านหน้ากล่องนี้").SetFont(bold).SetTextAlignment(TextAlignment.CENTER)));

                    // หน้า 2: ทดสอบลายน้ำหลังข้อความ (NewContentStreamBefore)
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("หน้า 2: ลายน้ำอยู่ 'หลังข้อความ' (NewContentStreamBefore)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));
                    doc.Add(new Paragraph("สังเกตกล่องสีด้านล่าง: ลายน้ำสีน้ำเงินจะถูกซ่อนอยู่ด้านหลังกล่องสีและตัวหนังสือ!").SetMarginBottom(160));
                    doc.Add(new Div()
                        .SetPadding(24)
                        .SetBackgroundColor(new DeviceRgb(219, 234, 254))
                        .SetBorder(new SolidBorder(new DeviceRgb(37, 99, 235), 1.5f))
                        .Add(new Paragraph("กล่องทดสอบ Layer (หน้า 2): กล่องและข้อความนี้บังลายน้ำที่อยู่ด้านหลัง").SetFont(bold).SetTextAlignment(TextAlignment.CENTER)));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"เอกสารตัวอย่างพร้อมลายน้ำ","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"กรอกข้อความลายน้ำในช่อง 'Watermark' ด้านล่าง Editor แล้วกดรันเพื่อดูผลลัพธ์"}]}]""",
            Tip: "NewContentStreamAfter() = ลายน้ำทับบนข้อความ (เหมาะกับเอกสารห้ามคัดลอก/สำเนา), NewContentStreamBefore() = ลายน้ำอยู่ด้านหลัง (เหมาะกับหัวกระดาษ/พื้นหลังเอกสาร)"
        ),

        // ==================== MODULE 5: DIGITAL SIGNATURE ====================
        new LessonItem(
            Id: "digital-sign",
            Order: 16,
            Module: "Module 5: ลายเซ็นดิจิทัล (Digital Sign)",
            Title: "16. Digital Sign with .p12 file",
            ThaiSubtitle: "ลงนามดิจิทัลด้วย .p12 พร้อมใส่รูปภาพลายเซ็น ฟอนต์ไทย เหตุผล ตำแหน่ง และล็อกเอกสาร",
            Summary: "เรียนรู้การอ่าน Private Key จากไฟล์ .p12 และปรับแต่งกรอบลายเซ็นแบบมืออาชีพ: ใส่รูปภาพลายเซ็น (GRAPHIC_AND_DESCRIPTION), เปลี่ยนฟอนต์ภาษาไทย (SetLayer2Font), ระบุเหตุผล/สถานที่/ตำแหน่ง/วันที่ และตั้ง CertificationLevel",
            ExplanationHtml: """
                <p>การลงลายมือชื่อดิจิทัลแบบมืออาชีพใน <strong>iText Core 7.2.6</strong> ด้วยไฟล์ <code>.p12</code> มีองค์ประกอบสำคัญที่ต้องใช้ในงานจริง:</p>
                <ol>
                    <li><strong>รูปภาพลายเซ็น:</strong> ใช้ <code>SetSignatureGraphic(ImageData)</code> คู่กับ <code>SetRenderingMode(RenderingMode.GRAPHIC_AND_DESCRIPTION)</code> เพื่อแสดงรูปลายเซ็นฝั่งซ้ายและรายละเอียดฝั่งขวา</li>
                    <li><strong>เปลี่ยนฟอนต์ภาษาไทยในกรอบลายเซ็น:</strong> ค่าเริ่มต้นของกรอบลายเซ็นคือ Helvetica (ไม่แสดงภาษาไทย!) ต้องเรียก <code>SetLayer2Font(CreateThaiFont())</code> และ <code>SetLayer2FontSize(9.5f)</code></li>
                    <li><strong>เหตุผล สถานที่ ตำแหน่ง และวันที่:</strong> กำหนดผ่าน <code>SetReason()</code>, <code>SetLocation()</code>, <code>SetContact()</code>, <code>SetLayer2Text()</code> และ <code>signer.SetSignDate()</code></li>
                    <li><strong>ระดับการรับรองเอกสาร (Certification Level):</strong> ใช้ <code>signer.SetCertificationLevel(PdfSigner.CERTIFIED_NO_CHANGES_ALLOWED)</code> เพื่อล็อกห้ามแก้ไขหลังลงนาม (หรือใช้ <code>NOT_CERTIFIED</code> หากต้องให้ผู้อื่นเซ็นต่อ)</li>
                </ol>
                <p><strong>พิเศษ:</strong> โปรเจ็คนี้มีไฟล์ <code>demo.p12</code> (รหัส <code>123456</code>) และรูปลายเซ็นตัวอย่าง <code>SampleSignaturePath</code> พร้อมให้ทดสอบทันที รวมถึงอัปโหลดไฟล์ <code>.p12</code> ของคุณเองได้ด้วย!</p>
                """,
            KeyApis: "Pkcs12Store, PdfSigner, SetSignatureGraphic(), RenderingMode.GRAPHIC_AND_DESCRIPTION, SetLayer2Font(), SetLayer2Text(), SetCertificationLevel(), SignDetached()",
            SampleCode: """
                // บทเรียนที่ 16: Digital Sign with .p12 (ใส่รูปภาพลายเซ็น + ฟอนต์ไทย + เหตุผล + ตำแหน่ง + ล็อกเอกสาร)
                // ขั้นที่ 1: สร้างเอกสาร PDF ต้นฉบับก่อนลงนาม
                byte[] unsignedPdf;
                using (var rawMs = new MemoryStream())
                {
                    using (var writer = new PdfWriter(rawMs))
                    using (var pdf = new PdfDocument(writer))
                    using (var doc = new Document(pdf, PageSize.A4))
                    {
                        var regular = CreateThaiFont();
                        var bold = CreateThaiBoldFont();
                        doc.SetFont(regular).SetFontSize(14);

                        doc.Add(new Paragraph("เอกสารอนุมัติสัญญาอิเล็กทรอนิกส์ (Digital Signature)")
                            .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(10));
                        doc.Add(new Paragraph("เอกสารฉบับนี้ถูกลงลายมือชื่อดิจิทัลด้วยไฟล์ใบรับรอง .p12 (PKCS#12) ผ่าน iText Core 7.2.6"));
                        doc.Add(new Paragraph("สังเกตกรอบลายเซ็นด้านขวาล่าง: มีทั้งรูปภาพลายเซ็น, ฟอนต์ภาษาไทย (Sarabun), ชื่อ-ตำแหน่ง, เหตุผล, สถานที่ และวันที่ลงนาม"));
                    }
                    unsignedPdf = rawMs.ToArray();
                }

                // ขั้นที่ 2: อ่าน Private Key และ Certificate Chain จากไฟล์ .p12
                // (ใช้ไฟล์ .p12 ที่อัปโหลด หรือใช้ demo.p12 อัตโนมัติ)
                byte[] p12Bytes = GetActiveP12Bytes();
                string p12Password = GetActiveP12Password();

                var p12Stream = new MemoryStream(p12Bytes);
                var store = new Pkcs12Store(p12Stream, p12Password.ToCharArray());
                string alias = store.Aliases.Cast<string>().First(a => store.IsKeyEntry(a));
                ICipherParameters privateKey = store.GetKey(alias).Key;
                X509Certificate[] chain = store.GetCertificateChain(alias).Select(c => c.Certificate).ToArray();

                // ขั้นที่ 3: ตั้งค่ากรอบลายเซ็น (รูปภาพ + ฟอนต์ไทย + เหตุผล + ตำแหน่ง + วันที่) และลงนาม
                var signedMs = new MemoryStream();
                var reader = new PdfReader(new MemoryStream(unsignedPdf));
                var signer = new PdfSigner(reader, signedMs, new StampingProperties().UseAppendMode());

                // โหลดรูปภาพลายเซ็น และฟอนต์ภาษาไทยสำหรับแสดงในกรอบลายเซ็น
                ImageData sigImage = ImageDataFactory.Create(SampleSignaturePath);
                PdfFont thaiSigFont = CreateThaiFont();

                string signerName = "นายสมชาย ใจดี";
                string position = "ผู้อำนวยการฝ่ายเทคโนโลยีสารสนเทศ";
                string reason = "อนุมัติและยืนยันความถูกต้องของเอกสาร";
                string location = "กรุงเทพมหานคร, ประเทศไทย";
                DateTime signDate = DateTime.Now;

                signer.GetSignatureAppearance()
                    .SetReason(reason)
                    .SetLocation(location)
                    .SetContact("somchai@itextstudio.dev")
                    // 1. ใส่รูปภาพลายเซ็น + แสดงรายละเอียดข้อความคู่กัน
                    .SetSignatureGraphic(sigImage)
                    .SetRenderingMode(PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION)
                    // 2. เปลี่ยนฟอนต์ในกรอบลายเซ็นเป็นฟอนต์ไทย (Sarabun) และกำหนดขนาด
                    .SetLayer2Font(thaiSigFont)
                    .SetLayer2FontSize(9.5f)
                    // 3. กำหนดข้อความที่แสดงในกรอบลายเซ็น (รองรับภาษาไทยครบถ้วน)
                    .SetLayer2Text(
                        $"ลงนามโดย: {signerName}\n" +
                        $"ตำแหน่ง: {position}\n" +
                        $"เหตุผล: {reason}\n" +
                        $"สถานที่: {location}\n" +
                        $"วันที่: {signDate:dd/MM/yyyy HH:mm:ss}")
                    // 4. ตำแหน่งและขนาดกรอบลายเซ็นบนหน้า 1 (x, y, width, height)
                    .SetPageRect(new Rectangle(250, 90, 305, 95))
                    .SetPageNumber(1);

                signer.SetFieldName("DigitalSignature1");
                signer.SetSignDate(signDate);

                // 5. กำหนดระดับการรับรอง (CERTIFIED_NO_CHANGES_ALLOWED = ล็อกห้ามแก้ไขหลังเซ็น)
                signer.SetCertificationLevel(PdfSigner.CERTIFIED_NO_CHANGES_ALLOWED);

                IExternalSignature pks = new PrivateKeySignature(privateKey, DigestAlgorithms.SHA256);
                signer.SignDetached(pks, chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);

                return signedMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"เอกสารลงลายมือชื่อดิจิทัล (.p12)","bold":true,"color":"#1e40af"}]},{"type":"paragraph","align":"left","runs":[{"text":"ติ๊กเลือก 'ลงนามดิจิทัล (.p12)' ด้านล่าง (ระบบจะใส่รูปภาพลายเซ็น + ฟอนต์ไทย + เหตุผล + สถานที่ให้อัตโนมัติ)"}]}]""",
            Tip: "หากไม่ตั้ง SetLayer2Font(CreateThaiFont()) ข้อความภาษาไทยในกรอบลายเซ็นจะหายไปเพราะค่าเริ่มต้นเป็น Helvetica และหากต้องการเซ็นหลายคนบนไฟล์เดียวกันให้ใช้ NOT_CERTIFIED คู่กับ UseAppendMode()"
        ),

        new LessonItem(
            Id: "multi-sign",
            Order: 17,
            Module: "Module 5: ลายเซ็นดิจิทัล (Digital Sign)",
            Title: "16.2 Multi-Sign (ลงนามต่อเนื่อง 3 คน)",
            ThaiSubtitle: "เซ็นเอกสารต่อเนื่อง 3 ลายเซ็น (ผู้จัดทำ → ผู้ตรวจสอบ → ผู้อนุมัติ) โดยไม่ทำให้ลายเซ็นก่อนหน้าเสีย",
            Summary: "เรียนรู้หลักการลงลายมือชื่อดิจิทัลหลายลำดับด้วย UseAppendMode(), การตั้งชื่อ Signature Field ไม่ซ้ำ และการวางกรอบ 3 ลายเซ็นเรียงกันอย่างสวยงาม",
            ExplanationHtml: """
                <p>การเซ็นเอกสาร PDF มากกว่า 1 คน (Sequential Signing) ใน <strong>iText Core 7.2.6</strong> มีกฎเหล็ก 4 ข้อเพื่อไม่ให้ลายเซ็นก่อนหน้าขึ้นสถานะ <em>Invalid</em>:</p>
                <ol>
                    <li><strong>ต้องใช้ <code>new StampingProperties().UseAppendMode()</code> ทุกรอบ:</strong> เพื่อให้ iText เขียนต่อท้ายไฟล์เดิมแบบ Incremental Update โดยไม่แก้ไบต์เดิมของลายเซ็นก่อนหน้า</li>
                    <li><strong>ห้ามล็อกด้วย <code>CERTIFIED_NO_CHANGES_ALLOWED</code> ในคนแรก:</strong> ใช้ <code>PdfSigner.NOT_CERTIFIED</code> (Approval Signature) เพื่อให้ผู้ลงนามลำดับถัดไปเซ็นเพิ่มได้</li>
                    <li><strong>ชื่อ Field ต้องไม่ซ้ำกัน:</strong> เช่น <code>Signature_Prepared</code>, <code>Signature_Reviewed</code>, <code>Signature_Approved</code></li>
                    <li><strong>สร้าง <code>PdfFont</code> ใหม่ทุกครั้งที่เปิด <code>PdfSigner</code>:</strong> เพราะ <code>PdfFont</code> 1 ตัวใช้ได้กับ 1 <code>PdfDocument</code> เท่านั้น</li>
                </ol>
                """,
            KeyApis: "StampingProperties().UseAppendMode(), PdfSigner.NOT_CERTIFIED, SetFieldName(), SetPageRect(), SignDetached()",
            SampleCode: """
                // บทเรียนที่ 16.2: Multi-Sign - เซ็นเอกสารต่อเนื่อง 3 ลายเซ็น (ผู้จัดทำ -> ผู้ตรวจสอบ -> ผู้อนุมัติ)
                // ขั้นที่ 1: สร้างเอกสารใบขออนุมัติจัดซื้อต้นฉบับ
                byte[] currentPdf;
                using (var rawMs = new MemoryStream())
                {
                    using (var writer = new PdfWriter(rawMs))
                    using (var pdf = new PdfDocument(writer))
                    using (var doc = new Document(pdf, PageSize.A4))
                    {
                        var regular = CreateThaiFont();
                        var bold = CreateThaiBoldFont();
                        doc.SetFont(regular).SetFontSize(13);

                        doc.Add(new Paragraph("ใบขออนุมัติจัดซื้อจัดจ้าง (Multi-Signature Workflow)")
                            .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(8));
                        doc.Add(new Paragraph("เลขที่เอกสาร: PR-2026-0042   |   วันที่: " + DateTime.Now.ToString("dd/MM/yyyy"))
                            .SetFontColor(ColorConstants.GRAY).SetMarginBottom(14));

                        var table = new Table(UnitValue.CreatePercentArray(new float[] { 15, 60, 25 })).UseAllAvailableWidth();
                        table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("ลำดับ")));
                        table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("รายการ")));
                        table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("งบประมาณ (บาท)")));
                        table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("1")));
                        table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("ระบบออกเอกสารอิเล็กทรอนิกส์ (iText Core 7.2.6)")));
                        table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("150,000.00")));
                        doc.Add(table);

                        doc.Add(new Paragraph("\nเอกสารนี้ผ่านการลงลายมือชื่อดิจิทัลต่อเนื่อง 3 ลำดับด้านล่าง (UseAppendMode + NOT_CERTIFIED):")
                            .SetFont(bold).SetMarginTop(20));
                    }
                    currentPdf = rawMs.ToArray();
                }

                // ขั้นที่ 2: โหลดใบรับรอง .p12 (ในระบบจริงแต่ละคนจะใช้ไฟล์ .p12 ของตัวเอง)
                byte[] p12Bytes = GetActiveP12Bytes();
                string p12Password = GetActiveP12Password();
                var store = new Pkcs12Store(new MemoryStream(p12Bytes), p12Password.ToCharArray());
                string alias = store.Aliases.Cast<string>().First(a => store.IsKeyEntry(a));
                ICipherParameters privateKey = store.GetKey(alias).Key;
                X509Certificate[] chain = store.GetCertificateChain(alias).Select(c => c.Certificate).ToArray();

                // ฟังก์ชันช่วยเซ็น 1 ลำดับแบบ Incremental Update (UseAppendMode)
                byte[] AppendSignature(byte[] inputPdf, string fieldName, string signerName, string position, string reason, string location, Rectangle rect)
                {
                    var outMs = new MemoryStream();
                    using (var reader = new PdfReader(new MemoryStream(inputPdf)))
                    {
                        // หัวใจสำคัญ: UseAppendMode() เพื่อให้ลายเซ็นก่อนหน้ายังคง Valid!
                        var signer = new PdfSigner(reader, outMs, new StampingProperties().UseAppendMode());
                        var now = DateTime.Now;

                        signer.GetSignatureAppearance()
                            .SetReason(reason)
                            .SetLocation(location)
                            .SetSignatureGraphic(ImageDataFactory.Create(SampleSignaturePath))
                            .SetRenderingMode(PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION)
                            .SetLayer2Font(CreateThaiFont()) // ต้องสร้าง PdfFont ใหม่ทุกครั้งต่อ 1 PdfSigner
                            .SetLayer2FontSize(8.5f)
                            .SetLayer2Text(
                                $"{signerName}\n" +
                                $"ตำแหน่ง: {position}\n" +
                                $"เหตุผล: {reason}\n" +
                                $"วันที่: {now:dd/MM/yyyy HH:mm}")
                            .SetPageRect(rect)
                            .SetPageNumber(1);

                        signer.SetFieldName(fieldName);
                        signer.SetSignDate(now);
                        signer.SetCertificationLevel(PdfSigner.NOT_CERTIFIED);

                        IExternalSignature pks = new PrivateKeySignature(privateKey, DigestAlgorithms.SHA256);
                        signer.SignDetached(pks, chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);
                    }
                    return outMs.ToArray();
                }

                // ขั้นที่ 3: ลงนามต่อเนื่อง 3 คน เรียง 3 กล่องด้านล่างหน้ากระดาษ (ไม่ทับซ้อนกัน)
                // คนที่ 1: ผู้จัดทำเอกสาร (ซ้าย)
                currentPdf = AppendSignature(
                    currentPdf, "Signature_1_Prepared",
                    "1. นายสมชาย ใจดี", "ผู้จัดทำเอกสาร",
                    "จัดทำและตรวจสอบข้อมูลเบื้องต้น", "Bangkok, TH",
                    new Rectangle(35, 110, 170, 90));

                // คนที่ 2: ผู้ตรวจสอบ (กลาง)
                currentPdf = AppendSignature(
                    currentPdf, "Signature_2_Reviewed",
                    "2. นางสาวสมหญิง รักเรียน", "ผู้ตรวจสอบบัญชี",
                    "ตรวจสอบงบประมาณถูกต้อง", "Bangkok, TH",
                    new Rectangle(212, 110, 170, 90));

                // คนที่ 3: ผู้อนุมัติ (ขวา)
                currentPdf = AppendSignature(
                    currentPdf, "Signature_3_Approved",
                    "3. นายอนันต์ พัฒนา", "ผู้อำนวยการฝ่าย",
                    "อนุมัติตามเสนอ", "Bangkok, TH",
                    new Rectangle(389, 110, 170, 90));

                return currentPdf;
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Multi-Sign (ลงนามต่อเนื่อง 3 คน)","bold":true,"color":"#1e40af"}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูและรันตัวอย่างการเซ็นต่อเนื่อง 3 ลายเซ็นด้วย UseAppendMode()"}]}]""",
            Tip: "หากเปิดไฟล์ PDF ที่ได้ใน Adobe Acrobat Reader และเปิดแท็บ Signatures จะเห็นครบทั้ง 3 ลายเซ็น (Signature_1_Prepared, Signature_2_Reviewed, Signature_3_Approved) โดยทุกลายเซ็นไม่ทำลายกัน"
        ),

        new LessonItem(
            Id: "verify-sign",
            Order: 18,
            Module: "Module 5: ลายเซ็นดิจิทัล (Digital Sign)",
            Title: "16.3 Verify Digital Signature (ตรวจสอบลายเซ็น)",
            ThaiSubtitle: "ตรวจความถูกต้องของลายเซ็นดิจิทัลด้วย SignatureUtil และ PdfPKCS7",
            Summary: "เรียนรู้การอ่านลายเซ็นทั้งหมดในไฟล์ PDF ตรวจสอบว่าเอกสารถูกแก้ไขหลังลงนามหรือไม่ (Integrity Check) และดึงข้อมูลผู้ลงนาม เหตุผล สถานที่ และวันที่",
            ExplanationHtml: """
                <p>เมื่อระบบรับไฟล์ PDF ที่มีลายเซ็นดิจิทัลเข้ามา สามารถตรวจสอบความน่าเชื่อถือใน <strong>iText Core 7.2.6</strong> ด้วย <code>SignatureUtil</code>:</p>
                <ol>
                    <li><code>var signUtil = new SignatureUtil(pdf);</code> และดึงรายชื่อลายเซ็นทั้งหมดด้วย <code>signUtil.GetSignatureNames()</code></li>
                    <li><code>PdfPKCS7 pkcs7 = signUtil.ReadSignatureData(name);</code> เพื่ออ่านโครงสร้างลายเซ็น</li>
                    <li><code>pkcs7.VerifySignatureIntegrityAndAuthenticity()</code> — คืนค่า <code>true</code> หากเอกสารถูกต้องและไม่ถูกแอบแก้ไขหลังลงนาม!</li>
                    <li><code>signUtil.SignatureCoversWholeDocument(name)</code> — ตรวจสอบว่าลายเซ็นครอบคลุมเนื้อหาทั้งหมดถึงท้ายไฟล์หรือไม่</li>
                </ol>
                """,
            KeyApis: "SignatureUtil, GetSignatureNames(), ReadSignatureData(), VerifySignatureIntegrityAndAuthenticity(), SignatureCoversWholeDocument()",
            SampleCode: """
                // บทเรียนที่ 16.3: Verify Digital Signature - เซ็นเอกสารแล้วตรวจสอบลายเซ็นด้วย SignatureUtil
                // ขั้นที่ 1: สร้างและเซ็นไฟล์ PDF ต้นฉบับด้วย demo.p12
                byte[] signedPdf;
                using (var rawMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(rawMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.SetFont(CreateThaiFont()).SetFontSize(13);
                        d.Add(new Paragraph("เอกสารสัญญาต้นฉบับสำหรับทดสอบการตรวจสอบลายเซ็น"));
                    }

                    var store = new Pkcs12Store(new MemoryStream(GetActiveP12Bytes()), GetActiveP12Password().ToCharArray());
                    string alias = store.Aliases.Cast<string>().First(a => store.IsKeyEntry(a));
                    var privateKey = store.GetKey(alias).Key;
                    var chain = store.GetCertificateChain(alias).Select(c => c.Certificate).ToArray();

                    var sigMs = new MemoryStream();
                    using (var r = new PdfReader(new MemoryStream(rawMs.ToArray())))
                    {
                        var signer = new PdfSigner(r, sigMs, new StampingProperties().UseAppendMode());
                        signer.GetSignatureAppearance()
                            .SetReason("ยืนยันความถูกต้องเพื่อส่งตรวจสอบ")
                            .SetLocation("Bangkok, Thailand")
                            .SetPageRect(new Rectangle(300, 60, 220, 65))
                            .SetPageNumber(1);
                        signer.SetFieldName("ContractSignature1");
                        signer.SetSignDate(DateTime.Now);
                        signer.SignDetached(new PrivateKeySignature(privateKey, DigestAlgorithms.SHA256),
                            chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);
                    }
                    signedPdf = sigMs.ToArray();
                }

                // ขั้นที่ 2: ตรวจสอบลายเซ็นทั้งหมดในไฟล์ด้วย SignatureUtil & PdfPKCS7
                var reportLines = new List<(string Field, bool IntegrityOk, bool WholeDoc, string Subject, string Reason, string Location, DateTime SignDate)>();
                using (var verifyPdf = new PdfDocument(new PdfReader(new MemoryStream(signedPdf))))
                {
                    var signUtil = new SignatureUtil(verifyPdf);
                    foreach (string name in signUtil.GetSignatureNames())
                    {
                        PdfPKCS7 pkcs7 = signUtil.ReadSignatureData(name);
                        bool integrityOk = pkcs7.VerifySignatureIntegrityAndAuthenticity();
                        bool coversWhole = signUtil.SignatureCoversWholeDocument(name);
                        string subject = pkcs7.GetSigningCertificate().SubjectDN.ToString();
                        reportLines.Add((name, integrityOk, coversWhole, subject, pkcs7.GetReason() ?? "-", pkcs7.GetLocation() ?? "-", pkcs7.GetSignDate()));
                    }
                }

                // ขั้นที่ 3: สร้างรายงานผลการตรวจสอบลายเซ็น
                var outMs = new MemoryStream();
                using (var writer = new PdfWriter(outMs))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12.5f);

                    doc.Add(new Paragraph("บทเรียนที่ 16.3: รายงานผลการตรวจสอบลายเซ็นดิจิทัล (Verify Signature)")
                        .SetFont(bold).SetFontSize(17).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(12));

                    foreach (var item in reportLines)
                    {
                        var card = new Div()
                            .SetPadding(14)
                            .SetBackgroundColor(item.IntegrityOk ? new DeviceRgb(240, 253, 244) : new DeviceRgb(254, 242, 242))
                            .SetBorder(new SolidBorder(item.IntegrityOk ? new DeviceRgb(22, 163, 74) : new DeviceRgb(220, 38, 38), 1.5f));

                        card.Add(new Paragraph($"ชื่อฟิลด์ลายเซ็น: {item.Field}").SetFont(bold).SetFontSize(14));
                        card.Add(new Paragraph($"ความถูกต้องของเอกสาร (Integrity): {(item.IntegrityOk ? "✅ VALID (ไม่ถูกแก้ไขหลังลงนาม)" : "❌ INVALID")}").SetFont(bold));
                        card.Add(new Paragraph($"ครอบคลุมทั้งเอกสาร (Whole Document): {(item.WholeDoc ? "✅ ใช่" : "⚠️ มีการแก้ไข/เซ็นต่อท้าย")}"));
                        card.Add(new Paragraph($"ใบรับรองผู้ลงนาม (Subject DN): {item.Subject}"));
                        card.Add(new Paragraph($"เหตุผล (Reason): {item.Reason}"));
                        card.Add(new Paragraph($"สถานที่ (Location): {item.Location}"));
                        card.Add(new Paragraph($"วันที่ลงนาม: {item.SignDate:dd/MM/yyyy HH:mm:ss}"));
                        doc.Add(card);
                    }
                }
                return outMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Verify Digital Signature","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการตรวจสอบลายเซ็นด้วย SignatureUtil และ PdfPKCS7"}]}]""",
            Tip: "VerifySignatureIntegrityAndAuthenticity() ตรวจสอบว่าเนื้อหาไม่ถูกปลอมแปลง ส่วนการตรวจสอบว่าใบรับรองออกโดย CA ที่เชื่อถือได้หรือไม่ ต้องตรวจ Certificate Chain กับ Root CA เพิ่มเติม"
        ),

        // ==================== MODULE 6: MEDIA, GRAPHICS & BARCODES ====================
        new LessonItem(
            Id: "image",
            Order: 17,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "17. Image (การแทรกรูปภาพ & จัดขนาด)",
            ThaiSubtitle: "โหลดรูปภาพด้วย ImageDataFactory, ScaleToFit, จัดตำแหน่งและใส่กรอบ",
            Summary: "เรียนรู้การแทรกรูปภาพ PNG/JPEG ลงใน PDF ปรับขนาดให้พอดีโดยไม่เสียสัดส่วน และจัดวางร่วมกับตารางหรือข้อความ",
            ExplanationHtml: """
                <p>การแทรกรูปภาพใน iText Core 7.2.6 ใช้ <code>ImageDataFactory.Create(path)</code> แล้วนำไปสร้าง <code>new Image(imageData)</code></p>
                <ul>
                    <li><code>ScaleToFit(width, height)</code> — ย่อ/ขยายรูปให้พอดีกรอบโดยรักษาสัดส่วน (Aspect Ratio)</li>
                    <li><code>SetHorizontalAlignment(HorizontalAlignment.CENTER)</code> — จัดรูปให้อยู่กึ่งกลางหน้า</li>
                    <li>ใน Playground นี้มีไฟล์โลโก้ตัวอย่าง <code>SampleLogoPath</code> พร้อมใช้งานทันที</li>
                </ul>
                """,
            KeyApis: "ImageDataFactory.Create(), new Image(), ScaleToFit(), SetHorizontalAlignment(), SetBorder()",
            SampleCode: """
                // บทเรียนที่ 17: Image - การแทรกรูปภาพ ย่อขยาย และจัดวางในเอกสาร
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 17: การแทรกรูปภาพ (Image)")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(12));

                    ImageData imgData = ImageDataFactory.Create(SampleLogoPath);

                    // 1. รูปขนาดปกติจัดกึ่งกลางพร้อมกรอบ
                    var logoCenter = new Image(imgData)
                        .ScaleToFit(220, 90)
                        .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                        .SetBorder(new SolidBorder(new DeviceRgb(148, 163, 184), 1f))
                        .SetPadding(4)
                        .SetMarginBottom(14);
                    doc.Add(logoCenter);

                    // 2. วางรูปภาพร่วมกับข้อความในตารางไร้ขอบ (ทำหัวเอกสารบริษัท)
                    var headerTable = new Table(UnitValue.CreatePercentArray(new float[] { 30, 70 }))
                        .UseAllAvailableWidth();
                    headerTable.AddCell(new Cell().SetBorder(Border.NO_BORDER)
                        .Add(new Image(imgData).ScaleToFit(120, 50)));
                    headerTable.AddCell(new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .Add(new Paragraph("บริษัท ไอเท็กซ์ เลิร์นนิ่ง สตูดิโอ จำกัด").SetFont(bold).SetFontSize(15))
                        .Add(new Paragraph("ตัวอย่างการจัดวางโลโก้คู่กับชื่อบริษัทด้วย Table ไร้ขอบ").SetFontSize(11).SetFontColor(ColorConstants.GRAY)));
                    doc.Add(headerTable);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"บทเรียน Image","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่แท็บ C# Code Editor เพื่อดูตัวอย่างการโหลด ImageDataFactory และจัดวางรูปภาพ"}]}]""",
            Tip: "ถ้าต้องการวางรูปภาพซ้าย-ข้อความขวาแบบหัวจดหมาย การใช้ Table 2 คอลัมน์ไร้ขอบ (Border.NO_BORDER) เป็นวิธีที่จัดง่ายและแม่นยำที่สุด"
        ),

        new LessonItem(
            Id: "list",
            Order: 18,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "18. List (รายการ Bullet & Numbered)",
            ThaiSubtitle: "สร้างรายการแบบจุด สัญลักษณ์กำหนดเอง ตัวเลข และรายการซ้อน (Nested List)",
            Summary: "สร้างรายการหัวข้อย่อยที่เป็นระเบียบด้วย iText.Layout.Element.List รองรับทั้งตัวเลข สัญลักษณ์ และรายการซ้อนหลายระดับ",
            ExplanationHtml: """
                <p>คลาส <code>iText.Layout.Element.List</code> ใช้สร้างรายการ Bullet และตัวเลขได้ง่าย โดยกำหนดได้ทั้ง <code>ListNumberingType.DECIMAL</code> (1, 2, 3), <code>ROMAN_UPPER</code> (I, II, III) หรือกำหนดสัญลักษณ์เองด้วย <code>SetListSymbol("• ")</code></p>
                """,
            KeyApis: "iText.Layout.Element.List, ListItem, ListNumberingType.DECIMAL, SetListSymbol(), SetSymbolIndent()",
            SampleCode: """
                // บทเรียนที่ 18: List - รายการ Bullet, ตัวเลข และรายการซ้อน (Nested List)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 18: การสร้าง List และ Nested List")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(10));

                    // 1. รายการแบบตัวเลข (Numbered List)
                    doc.Add(new Paragraph("ขั้นตอนการสร้างเอกสาร PDF:").SetFont(bold));
                    var ordered = new iText.Layout.Element.List(ListNumberingType.DECIMAL)
                        .SetSymbolIndent(12)
                        .SetMarginLeft(16)
                        .SetMarginBottom(14);
                    ordered.Add(new ListItem("สร้าง PdfWriter เพื่อระบุปลายทางไฟล์หรือ MemoryStream"));
                    ordered.Add(new ListItem("สร้าง PdfDocument ครอบ PdfWriter"));
                    ordered.Add(new ListItem("สร้าง Document และเพิ่มองค์ประกอบ (Paragraph, Table, Image)"));
                    doc.Add(ordered);

                    // 2. รายการซ้อน (Nested Bullet List)
                    doc.Add(new Paragraph("โครงสร้างหลักสูตร iText 7.2.6:").SetFont(bold));
                    var mainList = new iText.Layout.Element.List()
                        .SetListSymbol("▪ ")
                        .SetSymbolIndent(10)
                        .SetMarginLeft(16);

                    var item1 = new ListItem("พื้นฐานและโครงสร้างหน้า");
                    var subList = new iText.Layout.Element.List()
                        .SetListSymbol("– ")
                        .SetSymbolIndent(8)
                        .SetMarginLeft(20);
                    subList.Add(new ListItem("Font ภาษาไทย & Text"));
                    subList.Add(new ListItem("Paragraph, Alignment & DIV"));
                    item1.Add(subList);

                    mainList.Add(item1);
                    mainList.Add(new ListItem("ตารางขั้นสูง & Merge Cell"));
                    mainList.Add(new ListItem("ความปลอดภัย (Encrypt, Decrypt, Watermark, Digital Sign)"));
                    doc.Add(mainList);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"รายการหัวข้อ (List)","bold":true}]},{"type":"list","align":"left","runs":[{"text":"หัวข้อย่อยที่ 1"}]},{"type":"list","align":"left","runs":[{"text":"หัวข้อย่อยที่ 2"}]}]""",
            Tip: "ใน C# เมื่อมีการ using System.Collections.Generic อยู่แล้ว ให้เรียกชื่อเต็ม iText.Layout.Element.List เพื่อไม่ให้ชนกับ List<T>"
        ),

        new LessonItem(
            Id: "link-bookmark",
            Order: 19,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "19. Link & Bookmark (ลิงก์ & สารบัญ Outline)",
            ThaiSubtitle: "ลิงก์เปิดเว็บไซต์ (URI), ลิงก์กระโดดข้ามหน้า (GoTo) และสารบัญด้านซ้าย (PdfOutline)",
            Summary: "เพิ่มความสะดวกให้เอกสารยาวๆ ด้วยลิงก์คลิกได้ (Link) และสารบัญ Bookmark (PdfOutline) ที่แสดงในแถบด้านข้างของโปรแกรมอ่าน PDF",
            ExplanationHtml: """
                <p>iText 7.2.6 รองรับการนำทางในเอกสารครบ 3 แบบ:</p>
                <ul>
                    <li><code>new Link("ข้อความ", PdfAction.CreateURI("https://..."))</code> — ลิงก์เปิดเว็บไซต์</li>
                    <li><code>SetDestination("sec3")</code> + <code>PdfAction.CreateGoTo("sec3")</code> — ลิงก์กระโดดข้ามหน้าภายในไฟล์แบบ Named Destination</li>
                    <li><code>pdf.GetOutlines(false).AddOutline("ชื่อบท")</code> — สารบัญ Bookmark ด้านซ้าย (รองรับหัวข้อย่อยซ้อนกัน, ตัวหนา/สี และสั่งเปิดแถบอัตโนมัติด้วย <code>pdf.GetCatalog().SetPageMode(PdfName.UseOutlines)</code>)</li>
                </ul>
                """,
            KeyApis: "new Link(), PdfAction.CreateURI(), SetDestination(), pdf.GetOutlines(), AddOutline(), SetPageMode(PdfName.UseOutlines)",
            SampleCode: """
                // บทเรียนที่ 19: Link, Named Destination & Nested Bookmark Outline
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4, false))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    // สั่งให้ PDF Viewer เปิดแถบ Bookmark/Outline ด้านซ้ายอัตโนมัติเมื่อเปิดไฟล์!
                    pdf.GetCatalog().SetPageMode(PdfName.UseOutlines);

                    doc.Add(new Paragraph("บทเรียนที่ 19: ลิงก์ (Link) และสารบัญ Bookmark (PdfOutline)")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(12));

                    // 1. External URI Link
                    var extLink = new Link("คลิกเพื่อเปิดเว็บไซต์ iText Documentation ↗",
                        PdfAction.CreateURI("https://itextpdf.com"))
                        .SetFontColor(new DeviceRgb(37, 99, 235))
                        .SetUnderline();
                    doc.Add(new Paragraph("1. ลิงก์ภายนอก (URI): ").Add(extLink).SetMarginBottom(8));

                    // 2. Internal Link แบบ Named Destination (กระโดดไปหน้า 3)
                    var jumpToCh3 = new Link("คลิกเพื่อกระโดดไปบทที่ 3 (Named Destination) →",
                        PdfAction.CreateGoTo("chapter3"))
                        .SetFont(bold).SetFontColor(new DeviceRgb(5, 150, 105)).SetUnderline();
                    doc.Add(new Paragraph("2. ลิงก์ข้ามหน้า (GoTo): ").Add(jumpToCh3).SetMarginBottom(10));

                    doc.Add(new Paragraph("3. ดูแถบ Document Outline / Bookmarks ด้านซ้ายของ PDF Viewer เพื่อคลิกสลับหน้า 1, 2, 2.1 และ 3")
                        .SetFontColor(ColorConstants.GRAY));

                    // หน้าที่ 2
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("บทที่ 2: รายละเอียดเพิ่มเติม (หน้าที่ 2)").SetFont(bold).SetFontSize(16));
                    doc.Add(new Paragraph("หัวข้อย่อย 2.1: ตัวอย่างการสร้าง Nested Bookmark ซ้อนใต้บทที่ 2").SetMarginTop(12));

                    // หน้าที่ 3 (กำหนด Named Destination ชื่อ "chapter3")
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("บทที่ 3: บทสรุป (หน้าที่ 3)")
                        .SetFont(bold).SetFontSize(16)
                        .SetDestination("chapter3"));
                    doc.Add(new Paragraph("คุณกระโดดมาที่หน้านี้ผ่าน Named Destination ('chapter3') หรือแถบ Bookmark!"));

                    // 3. สร้างสารบัญ Bookmark (Outline) แบบมีหัวข้อหลัก + หัวข้อย่อย + ตัวหนา/สี
                    PdfOutline root = pdf.GetOutlines(false);

                    PdfOutline ch1 = root.AddOutline("1. หน้าหลักและลิงก์");
                    ch1.AddDestination(PdfExplicitDestination.CreateFit(pdf.GetPage(1)));
                    ch1.SetStyle(PdfOutline.FLAG_BOLD);

                    PdfOutline ch2 = root.AddOutline("2. รายละเอียดเพิ่มเติม");
                    ch2.AddDestination(PdfExplicitDestination.CreateFit(pdf.GetPage(2)));
                    ch2.SetColor(new DeviceRgb(30, 64, 175));
                    // หัวข้อย่อย (Nested Bookmark) ใต้บทที่ 2
                    PdfOutline ch2Sub = ch2.AddOutline("2.1 ตัวอย่าง Nested Bookmark");
                    ch2Sub.AddDestination(PdfExplicitDestination.CreateFit(pdf.GetPage(2)));

                    PdfOutline ch3 = root.AddOutline("3. บทสรุป (Named Destination)");
                    ch3.AddDestination(PdfExplicitDestination.CreateFit(pdf.GetPage(3)));
                    ch3.SetStyle(PdfOutline.FLAG_BOLD);
                    ch3.SetColor(new DeviceRgb(5, 150, 105));
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Link & Bookmark Outline","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดสอบสร้างลิงก์คลิกได้และสารบัญ Bookmark"}]}]""",
            Tip: "เปิดแถบ Document Outline (ไอคอนสารบัญมุมซ้ายบนของ PDF Preview) เพื่อดู Bookmark ที่สร้างจากโค้ดนี้"
        ),

        new LessonItem(
            Id: "qrcode-barcode",
            Order: 20,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "20. QR Code (รองรับภาษาไทย UTF-8) & Barcode",
            ThaiSubtitle: "สร้าง QR Code ข้อความภาษาไทยด้วย EncodeHintType.CHARACTER_SET = UTF-8 และ Barcode 128",
            Summary: "สร้าง QR Code ที่สแกนอ่านภาษาไทยได้ถูกต้อง 100% (ไม่เพี้ยนเป็น ????) พร้อม Error Correction และ Barcode Code-128 คมชัดระดับ Vector",
            ExplanationHtml: """
                <p><strong>ข้อควรระวังสำคัญสำหรับ QR Code ภาษาไทยใน iText 7.2.6:</strong> ค่าเริ่มต้นของ <code>BarcodeQRCode</code> ใช้รหัส <code>ISO-8859-1</code> ซึ่งจะทำให้ข้อความภาษาไทยกลายเป็น <code>????</code> เมื่อสแกน!</p>
                <p>วิธีแก้ให้รองรับภาษาไทยสมบูรณ์คือส่ง <code>Dictionary&lt;EncodeHintType, object&gt;</code> (ใน namespace <code>iText.Barcodes.Qrcode</code>) กำหนด:</p>
                <ul>
                    <li><code>[EncodeHintType.CHARACTER_SET] = "UTF-8"</code> — เข้ารหัสข้อความภาษาไทย</li>
                    <li><code>[EncodeHintType.ERROR_CORRECTION] = ErrorCorrectionLevel.M</code> — ระดับการกู้คืนข้อมูล (L / M / Q / H)</li>
                </ul>
                """,
            KeyApis: "BarcodeQRCode(text, hints), EncodeHintType.CHARACTER_SET, ErrorCorrectionLevel.M, Barcode128, CreateFormXObject()",
            SampleCode: """
                // บทเรียนที่ 20: QR Code ภาษาไทย (UTF-8) & Barcode 128 (คมชัดระดับ Vector)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 20: QR Code ภาษาไทย (UTF-8) & Barcode 128")
                        .SetFont(bold).SetFontSize(18).SetMarginBottom(14));

                    // 1. ตั้งค่า Hints เพื่อให้ QR Code รองรับข้อความภาษาไทย (UTF-8)
                    var qrHints = new Dictionary<EncodeHintType, object>
                    {
                        { EncodeHintType.CHARACTER_SET, "UTF-8" },
                        { EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.M }
                    };

                    string thaiQrText = "สวัสดี iText Core 7.2.6!\nใบแจ้งหนี้เลขที่: INV-2026-0099\nยอดชำระ: 1,500.00 บาท";
                    var qr = new BarcodeQRCode(thaiQrText, qrHints);
                    var qrObj = qr.CreateFormXObject(ColorConstants.BLACK, pdf);
                    var qrImage = new Image(qrObj).SetWidth(145).SetHeight(145);

                    // 2. สร้าง Barcode 128 (รองรับตัวเลข/ภาษาอังกฤษ)
                    var code128 = new Barcode128(pdf);
                    code128.SetCodeType(Barcode128.CODE128);
                    code128.SetCode("INV-2026-0099");
                    code128.SetBarHeight(45f);
                    var barObj = code128.CreateFormXObject(ColorConstants.BLACK, ColorConstants.BLACK, pdf);
                    var barImage = new Image(barObj).SetWidth(220);

                    // จัดวางคู่กันในตารางสวยงาม
                    var cardTable = new Table(UnitValue.CreatePercentArray(new float[] { 45, 55 }))
                        .UseAllAvailableWidth();
                    cardTable.AddCell(new Cell().SetPadding(12).SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph("สแกน QR Code (ข้อความภาษาไทย)").SetFont(bold))
                        .Add(qrImage.SetHorizontalAlignment(HorizontalAlignment.CENTER))
                        .Add(new Paragraph("ลองใช้มือถือสแกนดู จะอ่านภาษาไทยได้ครบ!").SetFontSize(10).SetFontColor(ColorConstants.GRAY)));
                    cardTable.AddCell(new Cell().SetPadding(12).SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .Add(new Paragraph("บาร์โค้ดอ้างอิงเอกสาร (Code 128)").SetFont(bold).SetMarginBottom(8))
                        .Add(barImage)
                        .Add(new Paragraph("ข้อมูลใน QR:\n" + thaiQrText).SetFontSize(10.5f).SetFontColor(new DeviceRgb(51, 65, 85)).SetMarginTop(10)));

                    doc.Add(cardTable);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"QR Code ภาษาไทย (UTF-8) & Barcode 128","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการตั้ง EncodeHintType.CHARACTER_SET = UTF-8 สำหรับ QR ภาษาไทย"}]}]""",
            Tip: "ถ้าต้องการใส่โลโก้เล็กๆ ตรงกลาง QR Code ให้เปลี่ยน ErrorCorrectionLevel เป็น ErrorCorrectionLevel.H (ทนความเสียหายได้ถึง 30%)"
        ),

        new LessonItem(
            Id: "vector-canvas",
            Order: 21,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "21. Vector Graphics (กราฟ, โดนัท, Bézier & Flowchart)",
            ThaiSubtitle: "วาด Bar Chart, Donut Chart, Line/Area Chart, Bézier Curve, รูปดาว และผังงานด้วย PdfCanvas",
            Summary: "เจาะลึกความสามารถของ PdfCanvas ในการวาดกราฟิก Vector คมชัดทุกขนาด: รูปทรงโปร่งแสง, กราฟแท่ง, กราฟโดนัท, กราฟเส้น+พื้นที่, เส้นโค้ง Bézier, รูปดาว Polygon และผังงานพร้อมลูกศร",
            ExplanationHtml: """
                <p>ใน PDF จุดกำเนิด <code>(x=0, y=0)</code> อยู่ที่ <strong>มุมซ้ายล่าง</strong> <code>PdfCanvas</code> สามารถวาดกราฟิก Vector ได้หลากหลายระดับ Infographic:</p>
                <ul>
                    <li><strong>รูปทรง &amp; ความโปร่งแสง:</strong> <code>RoundRectangle()</code>, <code>Circle()</code> + <code>PdfExtGState.SetFillOpacity()</code></li>
                    <li><strong>แผนภูมิธุรกิจ:</strong> Bar Chart, Donut/Pie Chart (คำนวณพิกัดมุมด้วย <code>Math.Cos</code>/<code>Math.Sin</code>) และ Line/Area Chart</li>
                    <li><strong>เส้นโค้ง &amp; ผังงาน:</strong> <code>CurveTo()</code> (Cubic Bézier), Polygon (รูปดาว 5 แฉก) และกล่อง Flowchart พร้อมหัวลูกศร</li>
                </ul>
                """,
            KeyApis: "PdfCanvas, RoundRectangle(), Circle(), CurveTo(), ClosePathFillStroke(), SetLineDash(), PdfExtGState",
            SampleCode: """
                // บทเรียนที่ 21: Vector Graphics Showcase (2 หน้า — 6 ตัวอย่างกราฟิก Vector ด้วย PdfCanvas)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    // ==================== หน้า 1: Shapes + Bar Chart + Donut Chart ====================
                    doc.Add(new Paragraph("บทเรียนที่ 21 (หน้า 1/2): รูปทรงโปร่งแสง, กราฟแท่ง และกราฟโดนัท")
                        .SetFont(bold).SetFontSize(17).SetFontColor(new DeviceRgb(30, 64, 175)));

                    var page1 = pdf.GetFirstPage();
                    var c1 = new PdfCanvas(page1);

                    // 1. วงกลมโปร่งแสงซ้อนกัน (Venn Diagram ด้วย PdfExtGState)
                    doc.ShowTextAligned(new Paragraph("1. วงกลมโปร่งแสง (Opacity + RoundRect)").SetFont(bold).SetFontSize(11), 40, 745, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    c1.SaveState()
                      .SetFillColor(new DeviceRgb(248, 250, 252)).SetStrokeColor(new DeviceRgb(203, 213, 225)).SetLineWidth(1f)
                      .RoundRectangle(40, 610, 230, 128, 10).FillStroke()
                      .SetExtGState(new PdfExtGState().SetFillOpacity(0.55f))
                      .SetFillColor(new DeviceRgb(59, 130, 246)).Circle(125, 675, 42).Fill()
                      .SetFillColor(new DeviceRgb(236, 72, 153)).Circle(175, 675, 42).Fill()
                      .SetFillColor(new DeviceRgb(16, 185, 129)).Circle(150, 642, 34).Fill()
                      .RestoreState();

                    // 2. Bar Chart (กราฟแท่ง + เส้น Grid + ตัวเลขกำกับ)
                    doc.ShowTextAligned(new Paragraph("2. กราฟแท่งรายไตรมาส (Bar Chart)").SetFont(bold).SetFontSize(11), 300, 745, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    float bx = 310, by = 625;
                    c1.SaveState();
                    // เส้น Grid ประแนวนอน
                    c1.SetStrokeColor(new DeviceRgb(226, 232, 240)).SetLineWidth(0.7f).SetLineDash(3, 3);
                    for (int g = 1; g <= 4; g++)
                        c1.MoveTo(bx, by + g * 25).LineTo(bx + 235, by + g * 25);
                    c1.Stroke();
                    // แกน X, Y
                    c1.SetLineDash(0).SetStrokeColor(ColorConstants.DARK_GRAY).SetLineWidth(1f)
                      .MoveTo(bx, by).LineTo(bx + 235, by)
                      .MoveTo(bx, by).LineTo(bx, by + 110).Stroke();

                    int[] barVals = { 48, 82, 65, 96 };
                    string[] quarters = { "Q1", "Q2", "Q3", "Q4" };
                    DeviceRgb[] palette = {
                        new DeviceRgb(59, 130, 246), new DeviceRgb(16, 185, 129),
                        new DeviceRgb(245, 158, 11), new DeviceRgb(139, 92, 246)
                    };
                    for (int i = 0; i < barVals.Length; i++)
                    {
                        float xPos = bx + 22 + i * 52;
                        c1.SetFillColor(palette[i]).Rectangle(xPos, by + 1, 32, barVals[i]).Fill();
                        doc.ShowTextAligned(new Paragraph(barVals[i].ToString()).SetFont(bold).SetFontSize(9), xPos + 16, by + barVals[i] + 4, 1, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);
                        doc.ShowTextAligned(new Paragraph(quarters[i]).SetFontSize(9), xPos + 16, by - 13, 1, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);
                    }
                    c1.RestoreState();

                    // 3. Donut / Pie Chart (กราฟโดนัทแบ่งสัดส่วน 4 หมวด)
                    doc.ShowTextAligned(new Paragraph("3. กราฟโดนัท (Donut / Pie Chart ด้วย Polygon Arc)").SetFont(bold).SetFontSize(12), 40, 560, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    double[] slices = { 40, 25, 20, 15 };
                    string[] sliceNames = { "Web App (40%)", "Mobile App (25%)", "Desktop (20%)", "API/CLI (15%)" };
                    float cx = 160, cy = 445, outerR = 88, innerR = 46;
                    double startDeg = 90;

                    c1.SaveState();
                    for (int s = 0; s < slices.Length; s++)
                    {
                        double sweep = slices[s] / 100.0 * 360.0;
                        int steps = Math.Max(12, (int)(sweep / 3));
                        c1.SetFillColor(palette[s]).MoveTo(cx, cy);
                        for (int k = 0; k <= steps; k++)
                        {
                            double rad = (startDeg - sweep * k / steps) * Math.PI / 180.0;
                            c1.LineTo(cx + outerR * Math.Cos(rad), cy + outerR * Math.Sin(rad));
                        }
                        c1.ClosePathFillStroke();
                        startDeg -= sweep;

                        // Legend ด้านขวา
                        float ly = 490 - s * 28;
                        c1.SetFillColor(palette[s]).RoundRectangle(290, ly, 14, 14, 3).Fill();
                        doc.ShowTextAligned(new Paragraph(sliceNames[s]).SetFontSize(11), 312, ly + 1, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    }
                    // เจาะรูตรงกลางให้เป็น Donut Chart
                    c1.SetFillColor(ColorConstants.WHITE).Circle(cx, cy, innerR).Fill();
                    c1.RestoreState();
                    doc.ShowTextAligned(new Paragraph("100%").SetFont(bold).SetFontSize(16).SetFontColor(new DeviceRgb(30, 41, 59)), cx, cy - 6, 1, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                    // ==================== หน้า 2: Line/Area Chart + Bézier & Star + Flowchart ====================
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("บทเรียนที่ 21 (หน้า 2/2): กราฟเส้น+พื้นที่, Bézier Curve, รูปดาว และ Flowchart")
                        .SetFont(bold).SetFontSize(17).SetFontColor(new DeviceRgb(30, 64, 175)));

                    var page2 = pdf.GetPage(2);
                    var c2 = new PdfCanvas(page2);

                    // 4. Line & Area Chart (กราฟเส้นพร้อมพื้นที่โปร่งแสงใต้กราฟ)
                    doc.ShowTextAligned(new Paragraph("4. กราฟเส้นและพื้นที่ใต้กราฟ (Line & Area Chart)").SetFont(bold).SetFontSize(12), 40, 745, 2, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    float lx = 55, ly0 = 620;
                    float[] ptsY = { 30, 58, 45, 82, 74, 102 };
                    string[] months = { "ม.ค.", "ก.พ.", "มี.ค.", "เม.ย.", "พ.ค.", "มิ.ย." };
                    c2.SaveState();
                    c2.SetStrokeColor(ColorConstants.GRAY).SetLineWidth(1f)
                      .MoveTo(lx, ly0).LineTo(lx + 475, ly0)
                      .MoveTo(lx, ly0).LineTo(lx, ly0 + 115).Stroke();

                    // พื้นที่โปร่งแสงใต้กราฟ
                    c2.SaveState().SetExtGState(new PdfExtGState().SetFillOpacity(0.20f))
                      .SetFillColor(new DeviceRgb(37, 99, 235)).MoveTo(lx + 20, ly0);
                    for (int i = 0; i < ptsY.Length; i++)
                        c2.LineTo(lx + 20 + i * 86, ly0 + ptsY[i]);
                    c2.LineTo(lx + 20 + (ptsY.Length - 1) * 86, ly0).ClosePath().Fill().RestoreState();

                    // เส้นกราฟ + จุด Data Points
                    c2.SetStrokeColor(new DeviceRgb(37, 99, 235)).SetLineWidth(2.2f);
                    for (int i = 0; i < ptsY.Length; i++)
                    {
                        float px = lx + 20 + i * 86, py = ly0 + ptsY[i];
                        if (i == 0) c2.MoveTo(px, py); else c2.LineTo(px, py);
                    }
                    c2.Stroke();
                    for (int i = 0; i < ptsY.Length; i++)
                    {
                        float px = lx + 20 + i * 86, py = ly0 + ptsY[i];
                        c2.SetFillColor(ColorConstants.WHITE).SetStrokeColor(new DeviceRgb(37, 99, 235)).SetLineWidth(2f).Circle(px, py, 4.5f).FillStroke();
                        doc.ShowTextAligned(new Paragraph(months[i]).SetFontSize(9.5f), px, ly0 - 14, 2, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);
                    }
                    c2.RestoreState();

                    // 5. Cubic Bézier Curve (CurveTo) & 5-Pointed Star (Polygon)
                    doc.ShowTextAligned(new Paragraph("5. เส้นโค้ง Bézier (CurveTo) และรูปดาว 5 แฉก (Polygon)").SetFont(bold).SetFontSize(12), 40, 560, 2, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    c2.SaveState()
                      .SetStrokeColor(new DeviceRgb(14, 165, 233)).SetLineWidth(3f)
                      .MoveTo(45, 480).CurveTo(115, 550, 185, 410, 265, 480).Stroke()
                      .SetStrokeColor(new DeviceRgb(139, 92, 246)).SetLineWidth(2f).SetLineDash(4, 3)
                      .MoveTo(45, 465).CurveTo(115, 535, 185, 395, 265, 465).Stroke()
                      .RestoreState();

                    // รูปดาว 5 แฉก
                    float sx = 400, sy = 480, rOut = 48, rIn = 20;
                    c2.SaveState().SetFillColor(new DeviceRgb(250, 204, 21)).SetStrokeColor(new DeviceRgb(202, 138, 4)).SetLineWidth(1.8f);
                    for (int i = 0; i < 10; i++)
                    {
                        double rad = (90 + i * 36) * Math.PI / 180.0;
                        float r = (i % 2 == 0) ? rOut : rIn;
                        float px = sx + (float)(r * Math.Cos(rad));
                        float py = sy + (float)(r * Math.Sin(rad));
                        if (i == 0) c2.MoveTo(px, py); else c2.LineTo(px, py);
                    }
                    c2.ClosePathFillStroke().RestoreState();

                    // 6. Flowchart Diagram (กล่อง 3 ขั้นตอน + ลูกศร Vector)
                    doc.ShowTextAligned(new Paragraph("6. ผังงาน Flowchart พร้อมลูกศรเชื่อมต่อ").SetFont(bold).SetFontSize(12), 40, 385, 2, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    string[] flowSteps = { "1. รับข้อมูล JSON", "2. สร้างไฟล์ PDF", "3. ลงนาม .p12" };
                    DeviceRgb[] flowColors = { new DeviceRgb(219, 234, 254), new DeviceRgb(220, 252, 231), new DeviceRgb(243, 232, 255) };
                    DeviceRgb[] flowBorders = { new DeviceRgb(37, 99, 235), new DeviceRgb(22, 163, 74), new DeviceRgb(147, 51, 234) };

                    c2.SaveState();
                    for (int i = 0; i < 3; i++)
                    {
                        float fx = 45 + i * 180, fy = 310, fw = 140, fh = 52;
                        c2.SetFillColor(flowColors[i]).SetStrokeColor(flowBorders[i]).SetLineWidth(1.5f)
                          .RoundRectangle(fx, fy, fw, fh, 8).FillStroke();
                        doc.ShowTextAligned(new Paragraph(flowSteps[i]).SetFont(bold).SetFontSize(11), fx + fw / 2, fy + 20, 2, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        if (i < 2)
                        {
                            float ax1 = fx + fw + 3, ax2 = fx + 177, ay = fy + fh / 2;
                            c2.SetStrokeColor(ColorConstants.DARK_GRAY).SetLineWidth(1.6f).MoveTo(ax1, ay).LineTo(ax2 - 7, ay).Stroke();
                            c2.SetFillColor(ColorConstants.DARK_GRAY).MoveTo(ax2, ay).LineTo(ax2 - 9, ay + 5).LineTo(ax2 - 9, ay - 5).ClosePath().Fill();
                        }
                    }
                    c2.RestoreState();
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Vector Graphics & PdfCanvas","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการวาดสี่เหลี่ยม วงกลม และกราฟแท่งด้วย PdfCanvas"}]}]""",
            Tip: "ควรครอบคำสั่งวาดด้วย SaveState() และ RestoreState() เสมอ เพื่อไม่ให้สีหรือเส้นประที่ตั้งไว้ไปกระทบส่วนอื่นของหน้า"
        ),

        new LessonItem(
            Id: "pdf-overlay",
            Order: 22,
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด (Media & Barcodes)",
            Title: "21.2 PDF Template Overlay (ซ้อนพื้นหลัง PDF)",
            ThaiSubtitle: "นำไฟล์ PDF หัวจดหมาย/Template มาวางเป็นพื้นหลังด้วย CopyAsFormXObject แล้วพิมพ์ข้อมูลทับ",
            Summary: "เทคนิคยอดนิยมในองค์กร: ออกแบบหัวจดหมาย/พื้นหลังใบเสร็จเป็นไฟล์ PDF 1 หน้า แล้วใช้ CopyAsFormXObject() ปั๊มเป็นพื้นหลังทุกหน้าของเอกสารใหม่",
            ExplanationHtml: """
                <p>แทนที่จะเขียนโค้ดวาดกรอบและโลโก้บริษัทใหม่ทุกครั้ง เราสามารถโหลดไฟล์ <strong>PDF Template</strong> (เช่น หัวกระดาษบริษัทจากทีมกราฟิก) มาแปลงเป็น <code>PdfFormXObject</code> ด้วย <code>templatePage.CopyAsFormXObject(destPdf)</code> แล้ววางเป็นพื้นหลังด้วย <code>pdfCanvas.AddXObjectAt(templateObj, 0, 0)</code></p>
                """,
            KeyApis: "templatePage.CopyAsFormXObject(pdf), PdfCanvas.AddXObjectAt(xObj, 0, 0), PdfDocumentEvent.START_PAGE",
            SampleCode: """
                // บทเรียนที่ 21.2: PDF Template Overlay - นำ PDF หัวจดหมายมาซ้อนเป็นพื้นหลังแล้วพิมพ์เนื้อหาทับ
                // ขั้นที่ 1: จำลองไฟล์ PDF Template (หัวจดหมายบริษัท + เส้นกรอบ + ท้ายกระดาษ)
                byte[] letterheadTemplate;
                using (var tplMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(tplMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        var bold = CreateThaiBoldFont();
                        var canvas = new PdfCanvas(p.AddNewPage());
                        // แถบหัวกระดาษสีน้ำเงินเข้ม + เส้นกรอบ
                        canvas.SetFillColor(new DeviceRgb(30, 58, 138)).Rectangle(0, 775, 595, 67).Fill();
                        canvas.SetStrokeColor(new DeviceRgb(203, 213, 225)).SetLineWidth(1f).Rectangle(24, 24, 547, 740).Stroke();

                        d.ShowTextAligned(new Paragraph("ITEXT LEARNING STUDIO CO., LTD. (PDF LETTERHEAD TEMPLATE)")
                            .SetFont(bold).SetFontSize(14).SetFontColor(ColorConstants.WHITE),
                            36, 800, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                        d.ShowTextAligned(new Paragraph("99/1 ถนนสุขุมวิท กรุงเทพฯ • www.itextstudio.dev")
                            .SetFont(CreateThaiFont()).SetFontSize(9).SetFontColor(ColorConstants.GRAY),
                            297, 32, 1, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);
                    }
                    letterheadTemplate = tplMs.ToArray();
                }

                // ขั้นที่ 2: สร้างเอกสารจริงโดยนำ PDF Template มาวางเป็นพื้นหลังด้วย CopyAsFormXObject()
                var outMs = new MemoryStream();
                using (var writer = new PdfWriter(outMs))
                using (var destPdf = new PdfDocument(writer))
                using (var tplPdf = new PdfDocument(new PdfReader(new MemoryStream(letterheadTemplate))))
                {
                    // แปลงหน้า Template เป็น FormXObject เพื่อปั๊มซ้ำได้ทุกหน้า
                    PdfFormXObject templateXObj = tplPdf.GetFirstPage().CopyAsFormXObject(destPdf);

                    using (var doc = new Document(destPdf, PageSize.A4))
                    {
                        doc.SetMargins(90, 45, 55, 45);
                        doc.SetFont(CreateThaiFont()).SetFontSize(13);

                        // ปั๊มพื้นหลังลงหน้า 1 ก่อนใส่เนื้อหา
                        var page1 = destPdf.AddNewPage();
                        new PdfCanvas(page1).AddXObjectAt(templateXObj, 0, 0);

                        doc.Add(new Paragraph("เรื่อง: แจ้งผลการทดสอบ PDF Template Overlay")
                            .SetFont(CreateThaiBoldFont()).SetFontSize(16).SetMarginBottom(10));
                        doc.Add(new Paragraph("ข้อความนี้ถูกพิมพ์ทับลงบนไฟล์ PDF Letterhead Template ที่โหลดเข้ามาด้วยเมธอด CopyAsFormXObject()"));
                        doc.Add(new Paragraph("ข้อดีคือทีมออกแบบสามารถแก้หัวกระดาษ PDF ได้อิสระ โดยไม่ต้องแก้โค้ด C# เลย!"));
                    }
                }
                return outMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"PDF Template Overlay","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการซ้อน PDF Template เป็นพื้นหลังด้วย CopyAsFormXObject()"}]}]""",
            Tip: "สามารถนำ templateXObj ไปใส่ใน IEventHandler (START_PAGE) เพื่อให้ทุกหน้าที่สร้างใหม่อัตโนมัติมีพื้นหลังหัวจดหมายบริษัทครบทุกหน้า"
        ),

        // ==================== MODULE 7: FORMS, MERGE/SPLIT & REAL-WORLD ====================
        new LessonItem(
            Id: "acroform",
            Order: 22,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "22. AcroForm (แบบฟอร์ม PDF กรอกข้อมูลได้)",
            ThaiSubtitle: "สร้างช่องกรอกข้อความ (TextField), Checkbox และ Dropdown ใน PDF",
            Summary: "สร้างไฟล์ PDF แบบ Interactive Form ที่ผู้รับสามารถพิมพ์กรอกข้อมูล ติ๊กเลือก และบันทึกส่งกลับมาได้จริง",
            ExplanationHtml: """
                <p>โมดูล <code>iText.Forms</code> ช่วยสร้างช่องกรอกข้อมูล (AcroForm) ลงบนหน้า PDF ได้โดยตรง เช่น:</p>
                <ul>
                    <li><code>PdfFormField.CreateText(...)</code> — ช่องพิมพ์ข้อความ</li>
                    <li><code>PdfFormField.CreateCheckBox(...)</code> — กล่องติ๊กเลือก</li>
                    <li><code>PdfFormField.CreateComboBox(...)</code> — เมนู Dropdown เลือกตัวเลือก</li>
                </ul>
                <p>ลองกดรันแล้วคลิกพิมพ์ข้อความลงในช่องบนหน้า PDF Preview ด้านขวาได้เลย!</p>
                """,
            KeyApis: "PdfAcroForm.GetAcroForm(), PdfFormField.CreateText(), CreateCheckBox(), CreateComboBox()",
            SampleCode: """
                // บทเรียนที่ 22: AcroForm - สร้างแบบฟอร์มที่พิมพ์กรอกข้อมูลได้จริงใน PDF
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 22: แบบฟอร์มกรอกข้อมูลได้ (Interactive AcroForm)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));
                    doc.Add(new Paragraph("ลองคลิกที่ช่องด้านล่างบนหน้า PDF Preview แล้วพิมพ์ข้อความหรือติ๊กเลือกได้เลยครับ!"));

                    PdfAcroForm form = PdfAcroForm.GetAcroForm(pdf, true);

                    // เว้นระยะ y ลงมาจากหัวข้อชัดเจน (660, 615, 570) และวางกล่องที่ x = 180 เพื่อไม่ให้ทับข้อความภาษาไทย
                    doc.ShowTextAligned(new Paragraph("ชื่อ-นามสกุล:").SetFont(bold), 40, 665, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    var nameField = PdfFormField.CreateText(pdf, new Rectangle(180, 660, 290, 24), "fullName", "Somchai Jaidee");
                    nameField.SetBackgroundColor(new DeviceRgb(248, 250, 252)).SetBorderColor(new DeviceRgb(59, 130, 246));
                    form.AddField(nameField);

                    doc.ShowTextAligned(new Paragraph("ตำแหน่งงาน:").SetFont(bold), 40, 620, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    var roleField = PdfFormField.CreateComboBox(pdf, new Rectangle(180, 615, 290, 24), "role", "Software Engineer",
                        new[] { "Software Engineer", "System Analyst", "QA Engineer", "Project Manager" });
                    roleField.SetBackgroundColor(new DeviceRgb(248, 250, 252)).SetBorderColor(new DeviceRgb(59, 130, 246));
                    form.AddField(roleField);

                    doc.ShowTextAligned(new Paragraph("ยอมรับเงื่อนไข:").SetFont(bold), 40, 573, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                    var checkField = PdfFormField.CreateCheckBox(pdf, new Rectangle(180, 572, 18, 18), "agree", "Yes", PdfFormField.TYPE_CHECK);
                    checkField.SetBorderColor(new DeviceRgb(30, 64, 175));
                    form.AddField(checkField);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Interactive AcroForm","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อสร้างและทดลองกรอกแบบฟอร์ม PDF"}]}]""",
            Tip: "หากต้องการล็อกแบบฟอร์มหลังกรอกเสร็จไม่ให้แก้ไขได้อีก สามารถเรียก form.FlattenFields() ก่อนปิดเอกสาร"
        ),

        new LessonItem(
            Id: "fill-flatten-form",
            Order: 24,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "22.2 Fill & Flatten AcroForm (เติมฟอร์ม & ล็อก)",
            ThaiSubtitle: "เปิดไฟล์แบบฟอร์ม PDF -> เติมข้อมูลอัตโนมัติด้วยโค้ด -> ล็อกด้วย FlattenFields()",
            Summary: "เรียนรู้ขั้นตอนการกรอกแบบฟอร์ม PDF อัตโนมัติจากฐานข้อมูลด้วย form.GetField(name).SetValue() พร้อมรองรับฟอนต์ไทยและล็อกฟอร์มด้วย FlattenFields()",
            ExplanationHtml: """
                <p>ในระบบจริงมักมีไฟล์ PDF แบบฟอร์มเปล่าอยู่แล้ว แล้วให้ Backend เติมข้อมูลลูกค้าลงไปอัตโนมัติ:</p>
                <ol>
                    <li>เปิดแบบฟอร์มด้วย <code>new PdfDocument(new PdfReader(template), new PdfWriter(output))</code></li>
                    <li>ดึงฟอร์มด้วย <code>PdfAcroForm form = PdfAcroForm.GetAcroForm(pdf, false);</code></li>
                    <li>เติมค่าพร้อมฟอนต์ไทย: <code>form.GetField("fullName").SetValue("นายสมชาย ใจดี", thaiFont, 12f);</code></li>
                    <li>ล็อกข้อความให้เป็นส่วนหนึ่งของ PDF (แก้ไขไม่ได้อีก): <code>form.FlattenFields();</code></li>
                </ol>
                """,
            KeyApis: "PdfAcroForm.GetAcroForm(pdf, false), form.GetField().SetValue(val, font, size), form.FlattenFields()",
            SampleCode: """
                // บทเรียนที่ 22.2: Fill & Flatten AcroForm - เติมค่าลงแบบฟอร์ม PDF อัตโนมัติแล้วล็อกไม่ให้แก้ไข
                // ขั้นที่ 1: จำลองไฟล์แบบฟอร์มเปล่าที่มีฟิลด์ "fullName", "department", "approved"
                byte[] blankFormPdf;
                using (var formMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(formMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        var bold = CreateThaiBoldFont();
                        d.SetFont(CreateThaiFont()).SetFontSize(13);
                        d.Add(new Paragraph("แบบฟอร์มคำขอรับรอง (Fill & Flatten AcroForm)")
                            .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)));
                        d.Add(new Paragraph("ข้อมูลในช่องด้านล่างถูกเติมอัตโนมัติด้วยโค้ด และถูกล็อกด้วย form.FlattenFields() แล้ว (คลิกแก้ไขไม่ได้อีก):"));

                        var form = PdfAcroForm.GetAcroForm(p, true);
                        d.ShowTextAligned(new Paragraph("ชื่อผู้ยื่นคำขอ:").SetFont(bold), 40, 665, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                        form.AddField(PdfFormField.CreateText(p, new Rectangle(180, 660, 290, 24), "fullName", ""));

                        d.ShowTextAligned(new Paragraph("ฝ่าย / แผนก:").SetFont(bold), 40, 620, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                        form.AddField(PdfFormField.CreateText(p, new Rectangle(180, 615, 290, 24), "department", ""));

                        d.ShowTextAligned(new Paragraph("สถานะตรวจสอบ:").SetFont(bold), 40, 573, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                        form.AddField(PdfFormField.CreateCheckBox(p, new Rectangle(180, 572, 18, 18), "approved", "Off", PdfFormField.TYPE_CHECK));
                    }
                    blankFormPdf = formMs.ToArray();
                }

                // ขั้นที่ 2: เปิดไฟล์แบบฟอร์มเปล่า -> เติมค่าภาษาไทย -> เรียก FlattenFields() ล็อกฟอร์ม!
                var filledMs = new MemoryStream();
                using (var reader = new PdfReader(new MemoryStream(blankFormPdf)))
                using (var writer = new PdfWriter(filledMs))
                using (var pdf = new PdfDocument(reader, writer))
                {
                    var thaiFont = CreateThaiFont();
                    PdfAcroForm form = PdfAcroForm.GetAcroForm(pdf, false);

                    // เติมข้อความภาษาไทยพร้อมระบุฟอนต์และขนาด
                    form.GetField("fullName").SetValue("นางสาวนภา สดใส (เติมอัตโนมัติ)", thaiFont, 12f);
                    form.GetField("department").SetValue("ฝ่ายพัฒนาซอฟต์แวร์องค์กร", thaiFont, 12f);
                    form.GetField("approved").SetValue("Yes");

                    // FlattenFields() จะเปลี่ยนช่องฟอร์มทั้งหมดเป็นข้อความ/กราฟิกถาวร ไม่สามารถแก้ไขได้อีก
                    form.FlattenFields();
                }
                return filledMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Fill & Flatten AcroForm","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการเติมข้อมูลลงฟอร์มและล็อกด้วย FlattenFields()"}]}]""",
            Tip: "การส่ง thaiFont เข้าไปใน SetValue(value, thaiFont, 12f) เป็นเคล็ดลับสำคัญเพื่อให้ข้อความภาษาไทยในช่อง AcroForm แสดงผลได้ครบถ้วนหลัง Flatten"
        ),

        new LessonItem(
            Id: "merge-split",
            Order: 23,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "23. Merge & Split PDF (รวมไฟล์ & แยกหน้า)",
            ThaiSubtitle: "รวมหลายเอกสาร PDF ด้วย PdfMerger และเลือกดึงเฉพาะบางหน้า",
            Summary: "เรียนรู้การนำไฟล์ PDF หลายไฟล์มารวมเป็นเล่มเดียวด้วย PdfMerger และการคัดลอกเฉพาะช่วงหน้าที่ต้องการ",
            ExplanationHtml: """
                <p><code>PdfMerger</code> ใน <code>iText.Kernel.Utils</code> ทำให้การรวมไฟล์ PDF หลายไฟล์ (หรือดึงเฉพาะบางหน้าจากแต่ละไฟล์) ทำได้ในไม่กี่บรรทัด:</p>
                <ul>
                    <li><code>merger.Merge(sourcePdf, 1, sourcePdf.GetNumberOfPages())</code> — รวมทุกหน้าจากไฟล์ต้นทาง</li>
                    <li><code>merger.Merge(sourcePdf, 2, 2)</code> — ดึงเฉพาะหน้าที่ 2 (Split / Extract Page)</li>
                </ul>
                """,
            KeyApis: "PdfMerger, merger.Merge(srcPdf, fromPage, toPage), pdf.GetNumberOfPages()",
            SampleCode: """
                // บทเรียนที่ 23: Merge & Split PDF - สร้าง 2 เอกสารแล้วรวมเข้าด้วยกันด้วย PdfMerger
                byte[] CreateMiniPdf(string title, string body, DeviceRgb color)
                {
                    var tmp = new MemoryStream();
                    using (var w = new PdfWriter(tmp))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.SetFont(CreateThaiFont()).SetFontSize(14);
                        d.Add(new Paragraph(title).SetFont(CreateThaiBoldFont()).SetFontSize(20).SetFontColor(color));
                        d.Add(new Paragraph(body));
                    }
                    return tmp.ToArray();
                }

                byte[] docA = CreateMiniPdf("เอกสารที่ 1 (หน้าปก)", "เนื้อหาจากไฟล์ A ที่ถูกนำมารวมเป็นหน้าที่ 1", new DeviceRgb(30, 64, 175));
                byte[] docB = CreateMiniPdf("เอกสารที่ 2 (ภาคผนวก)", "เนื้อหาจากไฟล์ B ที่ถูกนำมารวมเป็นหน้าที่ 2 ด้วย PdfMerger!", new DeviceRgb(5, 150, 105));

                // รวมไฟล์ A + ไฟล์ B เข้าเป็นไฟล์เดียว
                var mergedMs = new MemoryStream();
                using (var writer = new PdfWriter(mergedMs))
                using (var mergedPdf = new PdfDocument(writer))
                {
                    var merger = new PdfMerger(mergedPdf);

                    using (var srcA = new PdfDocument(new PdfReader(new MemoryStream(docA))))
                        merger.Merge(srcA, 1, srcA.GetNumberOfPages());

                    using (var srcB = new PdfDocument(new PdfReader(new MemoryStream(docB))))
                        merger.Merge(srcB, 1, srcB.GetNumberOfPages());
                }
                return mergedMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Merge & Split PDF","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการรวมเอกสารด้วย PdfMerger"}]}]""",
            Tip: "ถ้าต้องการแยก (Split) เฉพาะหน้า 2-4 ออกเป็นไฟล์ใหม่ ก็ใช้คำสั่งเดียวกันคือ merger.Merge(srcPdf, 2, 4)"
        ),

        new LessonItem(
            Id: "extract-metadata",
            Order: 24,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "24. Extract Text, Metadata & Landscape",
            ThaiSubtitle: "อ่านข้อความออกจาก PDF, ตั้งค่า Document Metadata และกระดาษแนวนอน A4.Rotate()",
            Summary: "เรียนรู้การสกัดข้อความจากไฟล์ PDF ด้วย PdfTextExtractor, การตั้งค่า Title/Author/Keywords และการใช้หน้ากระดาษแนวนอน (Landscape)",
            ExplanationHtml: """
                <p>บทเรียนนี้รวม 3 เทคนิคที่เจอบ่อยในระบบจริง:</p>
                <ul>
                    <li><strong>Landscape Page:</strong> ใช้ <code>PageSize.A4.Rotate()</code> สำหรับรายงานหรือตารางกว้างๆ</li>
                    <li><strong>Document Metadata:</strong> ตั้งค่า Title, Author, Subject, Keywords ผ่าน <code>pdf.GetDocumentInfo()</code></li>
                    <li><strong>Extract Text:</strong> ดึงข้อความจากหน้า PDF ด้วย <code>PdfTextExtractor.GetTextFromPage(page)</code></li>
                </ul>
                """,
            KeyApis: "PageSize.A4.Rotate(), pdf.GetDocumentInfo(), PdfTextExtractor.GetTextFromPage()",
            SampleCode: """
                // บทเรียนที่ 24: Extract Text + Metadata + Landscape (A4 แนวนอน)
                // ขั้นที่ 1: สร้าง PDF ต้นฉบับที่มีข้อความเพื่อทดสอบสกัดข้อความ
                byte[] sourcePdf;
                using (var srcMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(srcMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.SetFont(CreateThaiFont()).SetFontSize(14);
                        d.Add(new Paragraph("Invoice #2026-888 | Customer: Somchai | Total: 4,500 THB"));
                    }
                    sourcePdf = srcMs.ToArray();
                }

                // ขั้นที่ 2: สกัดข้อความออกมาด้วย PdfTextExtractor
                string extractedText;
                using (var readerPdf = new PdfDocument(new PdfReader(new MemoryStream(sourcePdf))))
                {
                    extractedText = PdfTextExtractor.GetTextFromPage(readerPdf.GetPage(1));
                }

                // ขั้นที่ 3: สร้างรายงานแนวนอน (Landscape) พร้อม Metadata และแสดงข้อความที่สกัดได้
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                {
                    // ตั้งค่า Document Metadata
                    var info = pdf.GetDocumentInfo();
                    info.SetTitle("รายงานผลการสกัดข้อความ iText 7.2.6");
                    info.SetAuthor("iText Learning Studio");
                    info.SetSubject("Extract Text & Landscape Demo");
                    info.SetKeywords("iText7, PDF, C#, .NET");

                    // ใช้กระดาษ A4 แนวนอน (Landscape)
                    using (var doc = new Document(pdf, PageSize.A4.Rotate()))
                    {
                        var regular = CreateThaiFont();
                        var bold = CreateThaiBoldFont();
                        doc.SetFont(regular).SetFontSize(14);

                        doc.Add(new Paragraph("บทเรียนที่ 24: หน้ากระดาษแนวนอน (A4 Landscape) + Metadata + Extract Text")
                            .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(12));

                        var resultBox = new Div()
                            .SetPadding(14)
                            .SetBackgroundColor(new DeviceRgb(240, 253, 244))
                            .SetBorder(new SolidBorder(new DeviceRgb(22, 163, 74), 1.5f));
                        resultBox.Add(new Paragraph("ข้อความที่สกัดได้จาก PDF ต้นฉบับด้วย PdfTextExtractor:").SetFont(bold));
                        resultBox.Add(new Paragraph(extractedText).SetFontSize(15).SetFontColor(new DeviceRgb(21, 128, 61)));
                        doc.Add(resultBox);

                        doc.Add(new Paragraph("\nMetadata ที่บันทึกไว้ในไฟล์: Title, Author, Subject, Keywords (ดูได้ใน Document Properties)")
                            .SetFontSize(12).SetFontColor(ColorConstants.GRAY));
                    }
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Extract Text, Metadata & Landscape","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดสอบ A4 แนวนอนและการอ่านข้อความจาก PDF"}]}]""",
            Tip: "PageSize.A4.Rotate() จะสลับความกว้างและความสูงของหน้ากระดาษให้เป็นแนวนอน (842 x 595 pt) เหมาะกับใบกำกับภาษีและตารางข้อมูลขนาดใหญ่"
        ),

        new LessonItem(
            Id: "pdf-version",
            Order: 26,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "25. PDF Version (กำหนดเวอร์ชัน PDF 1.4 / 1.7 / 2.0)",
            ThaiSubtitle: "ตั้งค่า WriterProperties.SetPdfVersion() และเลือกเวอร์ชันให้เหมาะกับงาน",
            Summary: "เรียนรู้การกำหนดเวอร์ชันไฟล์ PDF ด้วย WriterProperties().SetPdfVersion() (เช่น PDF 1.7 และ PDF 2.0) พร้อมตรวจสอบเวอร์ชันจริงจาก Header ของไฟล์",
            ExplanationHtml: """
                <p>iText Core 7.2.6 ค่าเริ่มต้นจะสร้างไฟล์เป็น <strong>PDF 1.7</strong> แต่สามารถระบุเวอร์ชันเองได้ผ่าน <code>new WriterProperties().SetPdfVersion(PdfVersion.PDF_2_0)</code></p>
                <ul>
                    <li><strong>PDF 1.4:</strong> รองรับระบบเก่ามาก / PDF/A-1b (รองรับความโปร่งแสงเบื้องต้น)</li>
                    <li><strong>PDF 1.7 (ISO 32000-1):</strong> มาตรฐานยอดนิยม รองรับแทบทุกโปรแกรมอ่าน PDF และเบราว์เซอร์</li>
                    <li><strong>PDF 2.0 (ISO 32000-2):</strong> มาตรฐานยุคใหม่ รองรับการเข้ารหัส AES-256 แบบเนทีฟ, PAdES Digital Signature และ Unicode ที่ทันสมัยขึ้น</li>
                </ul>
                """,
            KeyApis: "WriterProperties().SetPdfVersion(), PdfVersion.PDF_1_7, PdfVersion.PDF_2_0, pdf.GetPdfVersion()",
            SampleCode: """
                // บทเรียนที่ 25: PDF Version - ตั้งค่าและตรวจสอบเวอร์ชันไฟล์ PDF (ลองเปลี่ยนเป็น PDF_1_4, PDF_1_7, PDF_2_0)
                var ms = new MemoryStream();

                // กำหนดเวอร์ชัน PDF ที่ต้องการ (เช่น PdfVersion.PDF_2_0 หรือ PdfVersion.PDF_1_7)
                var writerProps = new WriterProperties()
                    .SetPdfVersion(PdfVersion.PDF_2_0)
                    .SetFullCompressionMode(true); // บีบอัด Cross-Reference Stream ให้ไฟล์เล็กลง

                using (var writer = new PdfWriter(ms, writerProps))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    string activeVersion = pdf.GetPdfVersion().ToString();

                    doc.Add(new Paragraph("บทเรียนที่ 25: การกำหนด PDF Version")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(10));

                    var badge = new Div()
                        .SetPadding(12)
                        .SetMarginBottom(14)
                        .SetBackgroundColor(new DeviceRgb(239, 246, 255))
                        .SetBorder(new SolidBorder(new DeviceRgb(59, 130, 246), 1.5f));
                    badge.Add(new Paragraph($"เวอร์ชันของไฟล์ PDF นี้คือ: {activeVersion}")
                        .SetFont(bold).SetFontSize(15).SetFontColor(new DeviceRgb(30, 64, 175)));
                    badge.Add(new Paragraph("เปิดใช้งาน FullCompressionMode = true เพื่อช่วยลดขนาดไฟล์"));
                    doc.Add(badge);

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 22, 28, 50 })).UseAllAvailableWidth();
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("PDF Version")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("มาตรฐาน")));
                    table.AddHeaderCell(new Cell().SetBackgroundColor(new DeviceRgb(30, 41, 59)).SetFontColor(ColorConstants.WHITE).SetFont(bold).SetPadding(6).Add(new Paragraph("การใช้งานที่แนะนำ")));

                    var versions = new[]
                    {
                        ("PDF_1_4", "Adobe 1.4", "ระบบองค์กรรุ่นเก่า หรือมาตรฐาน PDF/A-1"),
                        ("PDF_1_7", "ISO 32000-1", "ค่าเริ่มต้นของ iText 7 ใช้งานได้ครอบคลุมทุกอุปกรณ์"),
                        ("PDF_2_0", "ISO 32000-2", "มาตรฐานล่าสุด รองรับ AES-256 และลายเซ็นดิจิทัลสมัยใหม่")
                    };
                    foreach (var (v, std, use) in versions)
                    {
                        table.AddCell(new Cell().SetPadding(6).SetFont(bold).Add(new Paragraph(v)));
                        table.AddCell(new Cell().SetPadding(6).Add(new Paragraph(std)));
                        table.AddCell(new Cell().SetPadding(6).Add(new Paragraph(use)));
                    }
                    doc.Add(table);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"PDF Version (1.4 / 1.7 / 2.0)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อทดลองเปลี่ยน PdfVersion.PDF_2_0 / PDF_1_7"}]}]""",
            Tip: "หากดาวน์โหลดไฟล์ที่สร้างด้วย PDF_2_0 ไปเปิดดูด้วย Text Editor จะเห็นบรรทัดแรกของไฟล์ขึ้นต้นด้วย %PDF-2.0 ครับ"
        ),

        new LessonItem(
            Id: "file-attachment",
            Order: 27,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "26. File Attachment (การแนบไฟล์ใน PDF)",
            ThaiSubtitle: "แนบไฟล์ XML / CSV / TXT เข้าไปใน PDF (แบบ Document Attachment และคลิปหนีบกระดาษ)",
            Summary: "เรียนรู้การฝังไฟล์แนบเข้าไปในเอกสาร PDF เช่น การแนบไฟล์ XML สำหรับใบกำกับภาษีอิเล็กทรอนิกส์ (e-Tax Invoice) หรือแนบตาราง CSV พร้อมไอคอนคลิกดาวน์โหลด",
            ExplanationHtml: """
                <p>iText Core 7.2.6 รองรับการแนบไฟล์ (Embedded File) เข้าไปใน PDF ได้ 2 รูปแบบ:</p>
                <ol>
                    <li><strong>Document-Level Attachment (<code>pdf.AddFileAttachment</code>):</strong> ไฟล์จะไปอยู่ในแถบ <em>Attachments (คลิปหนีบกระดาษ)</em> ด้านข้างของ Adobe Acrobat Reader — เป็นวิธีมาตรฐานที่ใช้แนบไฟล์ XML ในระบบ <strong>e-Tax Invoice &amp; e-Receipt</strong> ของไทย</li>
                    <li><strong>Page Annotation Attachment (<code>PdfFileAttachmentAnnotation</code>):</strong> วางไอคอนคลิปหนีบกระดาษไว้บนหน้ากระดาษตำแหน่งที่ต้องการ เพื่อให้ผู้ใช้ดับเบิลคลิกเปิด/บันทึกไฟล์แนบได้ทันที</li>
                </ol>
                """,
            KeyApis: "PdfFileSpec.CreateEmbeddedFileSpec(), pdf.AddFileAttachment(), PdfFileAttachmentAnnotation",
            SampleCode: """
                // บทเรียนที่ 26: File Attachment - การแนบไฟล์ XML และ CSV เข้าไปใน PDF
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    doc.Add(new Paragraph("บทเรียนที่ 26: การแนบไฟล์ในเอกสาร PDF (File Attachment)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(10));
                    doc.Add(new Paragraph("เอกสารฉบับนี้มีไฟล์แนบฝังอยู่ด้านใน 2 ไฟล์ (เปิดดูได้ในแถบ Attachments ของ Adobe Acrobat Reader หรือ PDF Viewer ที่รองรับ):").SetMarginBottom(12));

                    // 1. แนบไฟล์ XML ระดับเอกสาร (Document-Level Attachment — ใช้จริงใน e-Tax Invoice)
                    string xmlContent =
                        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                        "<ETaxInvoice>\n" +
                        "  <InvoiceNo>INV-2026-0099</InvoiceNo>\n" +
                        "  <Customer>บริษัท ตัวอย่าง จำกัด</Customer>\n" +
                        "  <GrandTotal currency=\"THB\">1500.00</GrandTotal>\n" +
                        "</ETaxInvoice>";
                    byte[] xmlBytes = Encoding.UTF8.GetBytes(xmlContent);

                    PdfFileSpec xmlSpec = PdfFileSpec.CreateEmbeddedFileSpec(
                        pdf,
                        xmlBytes,
                        "ข้อมูลใบกำกับภาษีอิเล็กทรอนิกส์ (XML)",
                        "ETDA-invoice.xml",
                        new PdfName("application/xml"),
                        null,
                        null);
                    pdf.AddFileAttachment("ETDA-invoice.xml", xmlSpec);

                    // 2. แนบไฟล์ CSV พร้อมวางไอคอนคลิปหนีบกระดาษบนหน้ากระดาษ (Annotation)
                    string csvContent = "No,Item,Price\n1,iText 7.2.6 Course,1500\n2,PDF Guide,450\n";
                    byte[] csvBytes = Encoding.UTF8.GetBytes(csvContent);

                    PdfFileSpec csvSpec = PdfFileSpec.CreateEmbeddedFileSpec(
                        pdf,
                        csvBytes,
                        "รายการสินค้า (CSV)",
                        "items-report.csv",
                        new PdfName("text/csv"),
                        null,
                        null);
                    pdf.AddFileAttachment("items-report.csv", csvSpec);

                    var annot = new PdfFileAttachmentAnnotation(new Rectangle(40, 615, 24, 24), csvSpec)
                        .SetContents("ดับเบิลคลิกเพื่อเปิดไฟล์ items-report.csv");
                    pdf.GetFirstPage().AddAnnotation(annot);

                    // แสดงรายละเอียดไฟล์ที่แนบไว้บนหน้าเอกสาร
                    var box = new Div()
                        .SetPadding(12)
                        .SetBackgroundColor(new DeviceRgb(248, 250, 252))
                        .SetBorder(new SolidBorder(new DeviceRgb(148, 163, 184), 1f));
                    box.Add(new Paragraph("1. ETDA-invoice.xml (application/xml) — แนบระดับเอกสาร (Document Attachment)").SetFont(bold));
                    box.Add(new Paragraph("2. items-report.csv (text/csv) — แนบระดับเอกสาร + ไอคอนคลิปหนีบกระดาษด้านล่างซ้าย").SetFont(bold));
                    doc.Add(box);

                    doc.ShowTextAligned(new Paragraph("← คลิกไอคอนไฟล์แนบ (items-report.csv) ที่ตำแหน่งนี้ใน Adobe Reader"),
                        74, 622, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                }
                return ms.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"File Attachment (แนบไฟล์ใน PDF)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการแนบไฟล์ XML และ CSV ด้วย PdfFileSpec"}]}]""",
            Tip: "การแนบไฟล์ XML ใน PDF (เช่น ETDA-invoice.xml) คือหัวใจของมาตรฐาน PDF/A-3 สำหรับใบกำกับภาษีอิเล็กทรอนิกส์ (e-Tax Invoice) ในประเทศไทย"
        ),

        new LessonItem(
            Id: "extract-attachment",
            Order: 28,
            Module: "Module 7: ฟอร์ม รวม/แยกไฟล์ และเอกสารจริง (Advanced)",
            Title: "26.2 Extract Attachment (ดึงไฟล์แนบออกจาก PDF)",
            ThaiSubtitle: "อ่านรายชื่อไฟล์แนบและดึง byte[] / เนื้อหาไฟล์ XML & CSV ออกจาก PDF ด้วย PdfNameTree",
            Summary: "เรียนรู้การสกัดไฟล์แนบ (Embedded Files) ออกจากเอกสาร PDF ด้วย catalog.GetNameTree(PdfName.EmbeddedFiles) สำหรับระบบรับเอกสารอัตโนมัติ (เช่น อ่าน XML จาก e-Tax Invoice)",
            ExplanationHtml: """
                <p>การดึงไฟล์ที่ถูกฝังไว้ใน PDF ใน <strong>iText Core 7.2.6</strong> ทำได้โดยอ่านโครงสร้าง <code>EmbeddedFiles</code> จาก <code>PdfCatalog</code>:</p>
                <ol>
                    <li>เปิดไฟล์ด้วย <code>new PdfDocument(new PdfReader(...))</code></li>
                    <li>ดึง Name Tree: <code>var names = pdf.GetCatalog().GetNameTree(PdfName.EmbeddedFiles).GetNames();</code></li>
                    <li>วนลูปอ่าน <code>PdfDictionary</code> ของแต่ละไฟล์ -> เข้าไปที่ <code>PdfName.EF</code> -> ดึง <code>PdfStream</code> (<code>PdfName.UF</code> หรือ <code>PdfName.F</code>)</li>
                    <li>เรียก <code>stream.GetBytes()</code> เพื่อได้ <code>byte[]</code> ของไฟล์ต้นฉบับที่แตกบีบอัดเรียบร้อยแล้ว!</li>
                </ol>
                """,
            KeyApis: "pdf.GetCatalog().GetNameTree(PdfName.EmbeddedFiles), PdfName.EF, PdfName.UF, PdfStream.GetBytes()",
            SampleCode: """
                // บทเรียนที่ 26.2: Extract Attachment - แนบไฟล์ XML/CSV แล้วดึงไฟล์แนบกลับออกมาอ่านเนื้อหา
                // ขั้นที่ 1: สร้าง PDF ต้นฉบับที่มีไฟล์แนบฝังอยู่ 2 ไฟล์
                byte[] pdfWithAttachments;
                using (var srcMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(srcMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.Add(new Paragraph("PDF with embedded XML & CSV"));

                        var xmlBytes = Encoding.UTF8.GetBytes("<ETaxInvoice><No>INV-2026-0099</No><Total>1500.00</Total></ETaxInvoice>");
                        var xmlSpec = PdfFileSpec.CreateEmbeddedFileSpec(p, xmlBytes, "e-Tax XML", "ETDA-invoice.xml", new PdfName("application/xml"), null, null);
                        p.AddFileAttachment("ETDA-invoice.xml", xmlSpec);

                        var csvBytes = Encoding.UTF8.GetBytes("No,Item,Price\n1,iText Core 7.2.6,1500\n2,PDF Handbook,450");
                        var csvSpec = PdfFileSpec.CreateEmbeddedFileSpec(p, csvBytes, "Items CSV", "items.csv", new PdfName("text/csv"), null, null);
                        p.AddFileAttachment("items.csv", csvSpec);
                    }
                    pdfWithAttachments = srcMs.ToArray();
                }

                // ขั้นที่ 2: ดึงไฟล์แนบทั้งหมดออกจาก PDF ด้วย PdfName.EmbeddedFiles
                var extractedFiles = new List<(string FileName, int SizeBytes, string Content)>();
                using (var readerPdf = new PdfDocument(new PdfReader(new MemoryStream(pdfWithAttachments))))
                {
                    var nameTree = readerPdf.GetCatalog().GetNameTree(PdfName.EmbeddedFiles);
                    foreach (var entry in nameTree.GetNames())
                    {
                        if (entry.Value is PdfDictionary fileSpec)
                        {
                            string fileName = fileSpec.GetAsString(PdfName.UF)?.ToUnicodeString()
                                ?? fileSpec.GetAsString(PdfName.F)?.GetValue()
                                ?? entry.Key;

                            var efDict = fileSpec.GetAsDictionary(PdfName.EF);
                            PdfStream stream = efDict?.GetAsStream(PdfName.UF) ?? efDict?.GetAsStream(PdfName.F);
                            if (stream != null)
                            {
                                byte[] bytes = stream.GetBytes(); // แตกบีบอัดให้อัตโนมัติ!
                                extractedFiles.Add((fileName, bytes.Length, Encoding.UTF8.GetString(bytes)));
                            }
                        }
                    }
                }

                // ขั้นที่ 3: สร้างเอกสารสรุปผลไฟล์ที่ดึงออกมาได้ทั้งหมด
                var outMs = new MemoryStream();
                using (var writer = new PdfWriter(outMs))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12.5f);

                    doc.Add(new Paragraph("บทเรียนที่ 26.2: ผลการดึงไฟล์แนบออกจาก PDF (Extract Attachment)")
                        .SetFont(bold).SetFontSize(18).SetFontColor(new DeviceRgb(30, 64, 175)).SetMarginBottom(8));
                    doc.Add(new Paragraph($"ตรวจพบและดึงไฟล์แนบออกมาได้ทั้งหมด {extractedFiles.Count} ไฟล์:").SetMarginBottom(12));

                    foreach (var (name, size, content) in extractedFiles)
                    {
                        var card = new Div()
                            .SetPadding(12)
                            .SetMarginBottom(12)
                            .SetBackgroundColor(new DeviceRgb(240, 253, 244))
                            .SetBorder(new SolidBorder(new DeviceRgb(22, 163, 74), 1.2f));
                        card.Add(new Paragraph($"📎 ชื่อไฟล์: {name}  ({size} bytes)")
                            .SetFont(bold).SetFontColor(new DeviceRgb(21, 128, 61)));
                        card.Add(new Paragraph("เนื้อหาที่สกัดได้:\n" + content)
                            .SetFontSize(11).SetFontColor(new DeviceRgb(30, 41, 59)).SetMarginTop(4));
                        doc.Add(card);
                    }
                }
                return outMs.ToArray();
                """,
            DefaultRichTextJson: """[{"type":"heading","headingLevel":2,"align":"left","runs":[{"text":"Extract Attachment (ดึงไฟล์แนบจาก PDF)","bold":true}]},{"type":"paragraph","align":"left","runs":[{"text":"สลับไปที่ C# Code Editor เพื่อดูการดึงไฟล์แนบ XML/CSV ออกจาก PDF ด้วย GetNameTree(PdfName.EmbeddedFiles)"}]}]""",
            Tip: "ควรเช็ก PdfName.UF (Unicode Filename) ก่อนแล้วค่อย fallback ไป PdfName.F เสมอ เพื่อรองรับชื่อไฟล์แนบที่เป็นภาษาไทยหรืออักขระพิเศษ"
        )
    };

    public List<QuizQuestion> GetQuizzes() => new()
    {
        new QuizQuestion(
            Id: "quiz-1",
            LessonId: "font",
            Module: "Module 1: พื้นฐานข้อความ",
            Question: "หากต้องการแสดงภาษาไทยใน iText Core 7.2.6 ด้วยไฟล์ .ttf ควรใช้ Encoding ตัวใด?",
            Options: new[]
            {
                "PdfEncodings.WINANSI",
                "PdfEncodings.IDENTITY_H",
                "PdfEncodings.UTF8",
                "StandardFonts.HELVETICA"
            },
            CorrectOptionIndex: 1,
            Explanation: "PdfEncodings.IDENTITY_H รองรับ Unicode ครบถ้วนรวมถึงอักขระภาษาไทย และควรใช้คู่กับ EmbeddingStrategy.PREFER_EMBEDDED",
            ChallengeTitle: "โจทย์ปฏิบัติ 1: สร้างหัวข้อภาษาไทยสีน้ำเงินตัวหนา",
            ChallengePrompt: "แก้ไขโค้ดให้สร้างหัวข้อภาษาไทยขนาด 20pt ตัวหนา สีน้ำเงิน จัดกึ่งกลาง พร้อมข้อความย่อหน้าที่มีคำสีแดงขีดเส้นใต้",
            StarterCode: """
                // โจทย์ปฏิบัติ 1: เติมโค้ดให้ครบตามเงื่อนไข
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(14);

                    // TODO: เพิ่มหัวข้อภาษาไทย ขนาด 20pt ตัวหนา สีน้ำเงิน จัดกึ่งกลาง
                    doc.Add(new Paragraph("หัวข้อของคุณที่นี่"));

                    // TODO: เพิ่มย่อหน้าที่มี Text สีแดงขีดเส้นใต้
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-2",
            LessonId: "div",
            Module: "Module 2: โครงสร้างหน้า",
            Question: "เมธอดใดของ Div ที่ช่วยป้องกันไม่ให้เนื้อหาภายในกล่องถูกตัดแบ่งข้ามหน้ากระดาษ?",
            Options: new[]
            {
                "div.SetFixedLayout()",
                "div.SetNoBreak(true)",
                "div.SetKeepTogether(true)",
                "div.SetPageBreak(false)"
            },
            CorrectOptionIndex: 2,
            Explanation: "SetKeepTogether(true) จะสั่งให้ iText ย้ายทั้งกล่อง Div ไปขึ้นหน้าใหม่แทนที่จะตัดแยกกลางกล่อง",
            ChallengeTitle: "โจทย์ปฏิบัติ 2: กล่อง Div + Footer เลขหน้า X จาก Y",
            ChallengePrompt: "สร้างเอกสาร 2 หน้า ที่มีกล่อง Div พื้นหลังสีฟ้าอ่อนในหน้าแรก และใส่ Footer 'หน้า X จาก 2' ที่มุมขวาล่างทุกหน้า",
            StarterCode: """
                // โจทย์ปฏิบัติ 2: Div + Page X of Y
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4, false))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(13);

                    // TODO: สร้าง Div พื้นหลังสีฟ้าอ่อนในหน้า 1
                    doc.Add(new Paragraph("หน้า 1"));
                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("หน้า 2"));

                    // TODO: วนลูปเติม "หน้า i จาก total" ที่มุมขวาล่างทุกหน้า
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-3",
            LessonId: "merge-cell",
            Module: "Module 3: ตารางขั้นสูง",
            Question: "คำสั่ง new Cell(2, 3) ใน iText 7.2.6 หมายถึงการผสานเซลล์แบบใด?",
            Options: new[]
            {
                "ผสาน 2 คอลัมน์ และ 3 แถว",
                "ผสาน 2 แถว (Rowspan=2) และ 3 คอลัมน์ (Colspan=3)",
                "กำหนดขนาดความกว้าง 2pt สูง 3pt",
                "เพิ่มระยะ Padding บน 2pt ล่าง 3pt"
            },
            CorrectOptionIndex: 1,
            Explanation: "Constructor ของ Cell คือ new Cell(int rowspan, int colspan) ดังนั้น (2, 3) คือรวม 2 แถวแนวตั้งและ 3 คอลัมน์แนวนอน",
            ChallengeTitle: "โจทย์ปฏิบัติ 3: ตารางใบเสร็จพร้อม Merge Cell",
            ChallengePrompt: "สร้างตาราง 3 คอลัมน์ ที่มีแถวหัวตารางผสาน 3 คอลัมน์ (Colspan=3) และแถวสรุปยอดรวมที่ผสาน 2 คอลัมน์แรก",
            StarterCode: """
                // โจทย์ปฏิบัติ 3: ตารางใบเสร็จที่มี Merge Cell
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 20, 55, 25 }))
                        .UseAllAvailableWidth();

                    // TODO: เพิ่มแถวหัวตาราง Colspan = 3
                    // TODO: เพิ่มรายการสินค้าอย่างน้อย 2 แถว
                    // TODO: เพิ่มแถวรวมยอด (Colspan = 2 + ช่องตัวเลขยอดรวม)

                    doc.Add(table);
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-4",
            LessonId: "encrypt",
            Module: "Module 4: ความปลอดภัย",
            Question: "คลาสใดที่ใช้ตั้งค่าการเข้ารหัส (Encrypt) และคลาสใดที่ใช้ส่งรหัสผ่านเพื่อถอดรหัส (Decrypt)?",
            Options: new[]
            {
                "PdfSecurity / PdfUnlock",
                "WriterProperties / ReaderProperties",
                "DocumentProperties / PageProperties",
                "StampingProperties / PdfSigner"
            },
            CorrectOptionIndex: 1,
            Explanation: "WriterProperties.SetStandardEncryption() ใช้ตอนเข้ารหัส และ ReaderProperties.SetPassword() ใช้ตอนเปิดอ่าน/ถอดรหัส",
            ChallengeTitle: "โจทย์ปฏิบัติ 4: เอกสารมี Watermark + เข้ารหัส",
            ChallengePrompt: "สร้างเอกสาร PDF ที่มีลายน้ำเอียง 45 องศา คำว่า 'TOP SECRET' และเข้ารหัสด้วยรหัสเปิดไฟล์ '2026'",
            StarterCode: """
                // โจทย์ปฏิบัติ 4: Watermark + Encrypt
                var ms = new MemoryStream();
                // TODO: ตั้งค่า WriterProperties เข้ารหัส User Password = "2026"
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    doc.SetFont(CreateThaiFont()).SetFontSize(14);
                    doc.Add(new Paragraph("เอกสารลับพร้อมลายน้ำ"));
                    // TODO: วาด Watermark "TOP SECRET" กลางหน้ากระดาษ
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-5",
            LessonId: "digital-sign",
            Module: "Module 5: ลายเซ็นดิจิทัล",
            Question: "คลาสใดใน iText 7.2.6 ที่ใช้ลงลายมือชื่อดิจิทัลด้วยไฟล์ .p12 และเมธอดใดใช้ลงนามแบบ Detached?",
            Options: new[]
            {
                "PdfWriter และ WriteSignature()",
                "PdfSigner และ SignDetached()",
                "PdfDocument และ AddCertificate()",
                "Pkcs12Store และ SignPdf()"
            },
            CorrectOptionIndex: 1,
            Explanation: "PdfSigner.SignDetached() ใช้ลงนามแบบ Detached Signature โดยรับ PrivateKeySignature และ Certificate Chain จากไฟล์ .p12",
            ChallengeTitle: "โจทย์ปฏิบัติ 5: ลงนามดิจิทัลพร้อมเหตุผลและสถานที่",
            ChallengePrompt: "สร้างเอกสารอนุมัติงบประมาณ แล้วเซ็นด้วย demo.p12 โดยระบุ Reason = 'อนุมัติตามเสนอ' และ Location = 'Chiang Mai, TH'",
            StarterCode: """
                // โจทย์ปฏิบัติ 5: Digital Sign ด้วย .p12
                byte[] rawPdf;
                using (var rawMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(rawMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.SetFont(CreateThaiFont()).SetFontSize(14);
                        d.Add(new Paragraph("ใบอนุมัติงบประมาณโครงการ").SetFont(CreateThaiBoldFont()).SetFontSize(18));
                    }
                    rawPdf = rawMs.ToArray();
                }

                // TODO: โหลด GetActiveP12Bytes() ด้วย Pkcs12Store และเซ็นด้วย PdfSigner
                return rawPdf;
                """
        ),

        new QuizQuestion(
            Id: "quiz-6",
            LessonId: "qrcode-barcode",
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด",
            Question: "เมธอดใดของ BarcodeQRCode ที่แปลง QR Code เป็น Vector เพื่อนำไปใส่ในคลาส Image ได้?",
            Options: new[]
            {
                "qr.ToPngBytes()",
                "qr.CreateFormXObject(ColorConstants.BLACK, pdf)",
                "qr.RenderToParagraph()",
                "ImageDataFactory.CreateQR()"
            },
            CorrectOptionIndex: 1,
            Explanation: "BarcodeQRCode.CreateFormXObject() จะสร้าง PdfFormXObject แบบ Vector คมชัดสูง แล้วส่งเข้า new Image(qrObj) เพื่อวางในเอกสารได้ทันที",
            ChallengeTitle: "โจทย์ปฏิบัติ 6: บัตรเชิญพร้อมโลโก้และ QR Code",
            ChallengePrompt: "สร้างการ์ด Div ที่มีรูปโลโก้ (SampleLogoPath), ข้อความหัวข้อ และ QR Code ลิงก์ไปยัง https://itextpdf.com",
            StarterCode: """
                // โจทย์ปฏิบัติ 6: โลโก้ + QR Code ในกล่อง Div
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    doc.SetFont(CreateThaiFont()).SetFontSize(13);
                    doc.Add(new Paragraph("บัตรเชิญเข้าร่วมงาน iText Workshop").SetFont(CreateThaiBoldFont()).SetFontSize(18));

                    // TODO: เพิ่มรูปจาก SampleLogoPath ด้วย ImageDataFactory.Create()
                    // TODO: สร้าง BarcodeQRCode("https://itextpdf.com") และเพิ่มลงเอกสาร
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-7",
            LessonId: "acroform",
            Module: "Module 7: ฟอร์มและรวมไฟล์",
            Question: "หากต้องการสร้างหน้ากระดาษ A4 แนวนอน (Landscape) ใน iText 7.2.6 ต้องส่งค่าใดให้ Document?",
            Options: new[]
            {
                "PageSize.A4_LANDSCAPE",
                "PageSize.A4.Rotate()",
                "new PageSize(Orientation.Landscape)",
                "doc.SetLandscape(true)"
            },
            CorrectOptionIndex: 1,
            Explanation: "PageSize.A4.Rotate() จะหมุนหน้ากระดาษ A4 เป็นแนวนอน (842 x 595 pt)",
            ChallengeTitle: "โจทย์ปฏิบัติ 7: ฟอร์มลงทะเบียนแนวนอน + TextField",
            ChallengePrompt: "สร้างเอกสาร A4 แนวนอน (PageSize.A4.Rotate()) พร้อมช่องกรอกข้อความ AcroForm ชื่อฟิลด์ 'email'",
            StarterCode: """
                // โจทย์ปฏิบัติ 7: A4 แนวนอน + ช่องกรอกอีเมล (AcroForm)
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4.Rotate()))
                {
                    doc.SetFont(CreateThaiFont()).SetFontSize(14);
                    doc.Add(new Paragraph("แบบฟอร์มลงทะเบียน (A4 Landscape)").SetFont(CreateThaiBoldFont()).SetFontSize(18));

                    // TODO: สร้าง PdfAcroForm.GetAcroForm(pdf, true) และเพิ่มฟิลด์ Text ชื่อ "email"
                }
                return ms.ToArray();
                """
        ),

        new QuizQuestion(
            Id: "quiz-8",
            LessonId: "merge-split",
            Module: "Module 7: ฟอร์มและรวมไฟล์",
            Question: "คลาสใดใน iText 7.2.6 ที่ใช้รวมไฟล์ PDF หลายไฟล์เข้าด้วยกัน?",
            Options: new[]
            {
                "PdfCombiner",
                "PdfMerger",
                "PdfJoiner",
                "PdfConcat"
            },
            CorrectOptionIndex: 1,
            Explanation: "PdfMerger (ใน namespace iText.Kernel.Utils) ใช้รวมหน้าจาก PdfDocument ต้นทางหลายไฟล์เข้าด้วยกันผ่าน merger.Merge()",
            ChallengeTitle: "โจทย์ปฏิบัติ 8: รวมเอกสาร 2 หน้า + สกัดข้อความจากหน้าแรก",
            ChallengePrompt: "สร้างเอกสารต้นฉบับ 1 หน้า แล้วใช้ PdfTextExtractor อ่านข้อความกลับมาแสดงในเอกสารใหม่",
            StarterCode: """
                // โจทย์ปฏิบัติ 8: สกัดข้อความด้วย PdfTextExtractor
                byte[] srcBytes;
                using (var s = new MemoryStream())
                {
                    using (var w = new PdfWriter(s))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.Add(new Paragraph("Hello iText Core 7.2.6!"));
                    }
                    srcBytes = s.ToArray();
                }

                // TODO: ใช้ PdfTextExtractor.GetTextFromPage() อ่านข้อความแล้วสร้าง PDF ใหม่แสดงผล
                return srcBytes;
                """
        )
    };

    public List<SolutionItem> GetSolutions() => new()
    {
        new SolutionItem(
            Id: "sol-1",
            LessonId: "font",
            QuizId: "quiz-1",
            Title: "เฉลยโจทย์ 1: หัวข้อภาษาไทย + Inline Text Styling",
            Module: "Module 1: พื้นฐานข้อความ",
            Explanation: "ใช้ CreateThaiBoldFont() กับ Paragraph ที่จัด TextAlignment.CENTER และผสม Text หลายสไตล์ในย่อหน้าเดียวกันด้วย SetFontColor และ SetUnderline",
            KeyTakeaways: "PdfEncodings.IDENTITY_H + TextAlignment.CENTER + Text.SetUnderline()",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 1: หัวข้อภาษาไทย + ข้อความสีแดงขีดเส้นใต้
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(14);

                    doc.Add(new Paragraph("ยินดีต้อนรับสู่คอร์ส iText Core 7.2.6")
                        .SetFont(bold)
                        .SetFontSize(20)
                        .SetFontColor(new DeviceRgb(30, 64, 175))
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetMarginBottom(14));

                    var body = new Paragraph()
                        .Add(new Text("เอกสารนี้สร้างด้วย iText 7.2.6 พร้อมเน้นคำสำคัญด้วย "))
                        .Add(new Text("ข้อความสีแดงขีดเส้นใต้")
                            .SetFont(bold)
                            .SetFontColor(ColorConstants.RED)
                            .SetUnderline(1.2f, -2f));
                    doc.Add(body);
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-2",
            LessonId: "div",
            QuizId: "quiz-2",
            Title: "เฉลยโจทย์ 2: กล่อง Div + Footer เลขหน้า X จาก Y",
            Module: "Module 2: โครงสร้างหน้า",
            Explanation: "สร้าง Document ด้วย immediateFlush = false เพื่อให้ย้อนวนลูปเติมเลขหน้ารวมหลังเพิ่มเนื้อหาครบทุกหน้าได้",
            KeyTakeaways: "Div.SetKeepTogether(true) + Document(pdf, PageSize.A4, false)",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 2: Div + Page X of Y
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4, false))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetMargins(40, 40, 55, 40);
                    doc.SetFont(regular).SetFontSize(13);

                    var box = new Div()
                        .SetPadding(14)
                        .SetBackgroundColor(new DeviceRgb(224, 242, 254))
                        .SetBorder(new SolidBorder(new DeviceRgb(2, 132, 199), 1.5f))
                        .SetBorderRadius(new BorderRadius(6))
                        .SetKeepTogether(true);
                    box.Add(new Paragraph("กล่องสรุปข้อมูล (Div Container)").SetFont(bold).SetFontSize(15));
                    box.Add(new Paragraph("หน้า 1: เนื้อหาภายในกล่องสีฟ้าอ่อน"));
                    doc.Add(box);

                    doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                    doc.Add(new Paragraph("หน้า 2: ตรวจสอบเลขหน้าด้านขวาล่าง").SetFont(bold));

                    int total = pdf.GetNumberOfPages();
                    for (int i = 1; i <= total; i++)
                    {
                        var size = pdf.GetPage(i).GetPageSize();
                        doc.ShowTextAligned(
                            new Paragraph($"หน้า {i} จาก {total}").SetFont(bold).SetFontSize(10),
                            size.GetWidth() - 40, 25, i, TextAlignment.RIGHT, VerticalAlignment.BOTTOM, 0);
                    }
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-3",
            LessonId: "merge-cell",
            QuizId: "quiz-3",
            Title: "เฉลยโจทย์ 3: ตารางใบเสร็จพร้อม Merge Cell",
            Module: "Module 3: ตารางขั้นสูง",
            Explanation: "ใช้ new Cell(1, 3) สำหรับหัวใบเสร็จ และ new Cell(1, 2) สำหรับช่อง 'รวมทั้งสิ้น' เพื่อให้ตัวเลขยอดรวมตรงกับคอลัมน์ราคา",
            KeyTakeaways: "new Cell(1, 3) สำหรับ Colspan 3 และ new Cell(1, 2) สำหรับแถวสรุปยอด",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 3: ตารางใบเสร็จพร้อม Merge Cell
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var regular = CreateThaiFont();
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(regular).SetFontSize(12);

                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 20, 55, 25 }))
                        .UseAllAvailableWidth();

                    table.AddHeaderCell(new Cell(1, 3)
                        .SetBackgroundColor(new DeviceRgb(30, 41, 59))
                        .SetFontColor(ColorConstants.WHITE)
                        .SetFont(bold).SetFontSize(14).SetPadding(8)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph("ใบเสร็จรับเงิน (RECEIPT)")));

                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("001")));
                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("อบรมเชิงปฏิบัติการ iText Core 7.2.6")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("2,500.00")));

                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("002")));
                    table.AddCell(new Cell().SetPadding(6).Add(new Paragraph("หนังสือคู่มือ PDF Security & Signing")));
                    table.AddCell(new Cell().SetPadding(6).SetTextAlignment(TextAlignment.RIGHT).Add(new Paragraph("500.00")));

                    table.AddCell(new Cell(1, 2)
                        .SetBackgroundColor(new DeviceRgb(241, 245, 249))
                        .SetFont(bold).SetPadding(7).SetTextAlignment(TextAlignment.RIGHT)
                        .Add(new Paragraph("ยอดรวมสุทธิ (บาท)")));
                    table.AddCell(new Cell()
                        .SetBackgroundColor(new DeviceRgb(220, 252, 231))
                        .SetFont(bold).SetPadding(7).SetTextAlignment(TextAlignment.RIGHT)
                        .Add(new Paragraph("3,000.00")));

                    doc.Add(table);
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-4",
            LessonId: "encrypt",
            QuizId: "quiz-4",
            Title: "เฉลยโจทย์ 4: เอกสารมี Watermark + เข้ารหัส AES-256",
            Module: "Module 4: ความปลอดภัย",
            Explanation: "ผสมผสาน WriterProperties.SetStandardEncryption() เข้ากับ PdfCanvas + PdfExtGState เพื่อใส่ลายน้ำและเข้ารหัสพร้อมกันในเอกสารเดียว",
            KeyTakeaways: "SetStandardEncryption(AES_256) + PdfExtGState(0.18f)",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 4: Watermark "TOP SECRET" + Encrypt (รหัส: 2026)
                var ms = new MemoryStream();
                var props = new WriterProperties().SetStandardEncryption(
                    Encoding.UTF8.GetBytes("2026"),
                    Encoding.UTF8.GetBytes("owner2026"),
                    EncryptionConstants.ALLOW_PRINTING,
                    EncryptionConstants.ENCRYPTION_AES_256);

                using (var writer = new PdfWriter(ms, props))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4, false))
                {
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(CreateThaiFont()).SetFontSize(14);
                    doc.Add(new Paragraph("เอกสารลับสุดยอด (รหัสเปิดไฟล์: 2026)").SetFont(bold).SetFontSize(18));
                    doc.Add(new Paragraph("เอกสารนี้มีทั้งการเข้ารหัส AES-256 และลายน้ำเอียง 45 องศา"));

                    var page = pdf.GetPage(1);
                    var size = page.GetPageSize();
                    var pdfCanvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), pdf);
                    pdfCanvas.SaveState().SetExtGState(new PdfExtGState().SetFillOpacity(0.18f));
                    using var c = new Canvas(pdfCanvas, size);
                    c.SetFont(bold).SetFontSize(62).SetFontColor(new DeviceRgb(220, 38, 38));
                    c.ShowTextAligned(new Paragraph("TOP SECRET"), size.GetWidth() / 2, size.GetHeight() / 2, 1,
                        TextAlignment.CENTER, VerticalAlignment.MIDDLE, (float)(Math.PI / 4));
                    pdfCanvas.RestoreState();
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-5",
            LessonId: "digital-sign",
            QuizId: "quiz-5",
            Title: "เฉลยโจทย์ 5: ลงลายมือชื่อดิจิทัลด้วยไฟล์ .p12",
            Module: "Module 5: ลายเซ็นดิจิทัล",
            Explanation: "โหลดคีย์ส่วนตัวจาก Pkcs12Store แล้วเรียก PdfSigner.SignDetached() พร้อมตั้งค่า Reason และ Location ตามโจทย์",
            KeyTakeaways: "Pkcs12Store + PdfSignatureAppearance + SignDetached(CryptoStandard.CMS)",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 5: Digital Sign ด้วย .p12
                byte[] rawPdf;
                using (var rawMs = new MemoryStream())
                {
                    using (var w = new PdfWriter(rawMs))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.SetFont(CreateThaiFont()).SetFontSize(14);
                        d.Add(new Paragraph("ใบอนุมัติงบประมาณโครงการ").SetFont(CreateThaiBoldFont()).SetFontSize(18));
                        d.Add(new Paragraph("ลงนามอนุมัติด้วยลายเซ็นดิจิทัลผ่านไฟล์ .p12 เรียบร้อยแล้ว"));
                    }
                    rawPdf = rawMs.ToArray();
                }

                var p12Stream = new MemoryStream(GetActiveP12Bytes());
                var store = new Pkcs12Store(p12Stream, GetActiveP12Password().ToCharArray());
                string alias = store.Aliases.Cast<string>().First(a => store.IsKeyEntry(a));
                ICipherParameters privateKey = store.GetKey(alias).Key;
                X509Certificate[] chain = store.GetCertificateChain(alias).Select(c => c.Certificate).ToArray();

                var signedMs = new MemoryStream();
                var reader = new PdfReader(new MemoryStream(rawPdf));
                var signer = new PdfSigner(reader, signedMs, new StampingProperties().UseAppendMode());
                signer.GetSignatureAppearance()
                    .SetReason("อนุมัติตามเสนอ")
                    .SetLocation("Chiang Mai, TH")
                    .SetSignatureGraphic(ImageDataFactory.Create(SampleSignaturePath))
                    .SetRenderingMode(PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION)
                    .SetLayer2Font(CreateThaiFont())
                    .SetLayer2FontSize(9.5f)
                    .SetLayer2Text("อนุมัติโดย: ผู้จัดการโครงการ\nเหตุผล: อนุมัติตามเสนอ\nสถานที่: Chiang Mai, TH")
                    .SetPageRect(new Rectangle(260, 80, 290, 85))
                    .SetPageNumber(1);
                signer.SetFieldName("ApprovalSignature");
                signer.SetSignDate(DateTime.Now);

                signer.SignDetached(
                    new PrivateKeySignature(privateKey, DigestAlgorithms.SHA256),
                    chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);

                return signedMs.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-6",
            LessonId: "qrcode-barcode",
            QuizId: "quiz-6",
            Title: "เฉลยโจทย์ 6: บัตรเชิญพร้อมโลโก้และ QR Code",
            Module: "Module 6: สื่อ กราฟิก และบาร์โค้ด",
            Explanation: "ใช้ ImageDataFactory.Create(SampleLogoPath) สำหรับโลโก้ และ BarcodeQRCode.CreateFormXObject() สำหรับ QR Code แล้วจัดวางรวมกันในกล่อง Div",
            KeyTakeaways: "ImageDataFactory.Create() + BarcodeQRCode.CreateFormXObject()",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 6: บัตรเชิญพร้อมโลโก้และ QR Code
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4))
                {
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(CreateThaiFont()).SetFontSize(13);

                    var card = new Div()
                        .SetPadding(16)
                        .SetBorder(new SolidBorder(new DeviceRgb(37, 99, 235), 1.5f))
                        .SetBorderRadius(new BorderRadius(8))
                        .SetBackgroundColor(new DeviceRgb(248, 250, 252));

                    card.Add(new Image(ImageDataFactory.Create(SampleLogoPath))
                        .ScaleToFit(140, 55).SetHorizontalAlignment(HorizontalAlignment.CENTER).SetMarginBottom(8));
                    card.Add(new Paragraph("บัตรเชิญเข้าร่วมงาน iText 7.2.6 Workshop")
                        .SetFont(bold).SetFontSize(18).SetTextAlignment(TextAlignment.CENTER));
                    card.Add(new Paragraph("สแกน QR Code ด้านล่างเพื่อลงทะเบียน")
                        .SetTextAlignment(TextAlignment.CENTER).SetMarginBottom(10));

                    var qrObj = new BarcodeQRCode("https://itextpdf.com").CreateFormXObject(ColorConstants.BLACK, pdf);
                    card.Add(new Image(qrObj).SetWidth(120).SetHeight(120).SetHorizontalAlignment(HorizontalAlignment.CENTER));

                    doc.Add(card);
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-7",
            LessonId: "acroform",
            QuizId: "quiz-7",
            Title: "เฉลยโจทย์ 7: ฟอร์มลงทะเบียน A4 แนวนอน + AcroForm",
            Module: "Module 7: ฟอร์มและรวมไฟล์",
            Explanation: "ใช้ PageSize.A4.Rotate() สำหรับหน้าแนวนอน และสร้างช่องกรอกข้อความด้วย PdfFormField.CreateText()",
            KeyTakeaways: "PageSize.A4.Rotate() + PdfAcroForm.GetAcroForm() + PdfFormField.CreateText()",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 7: ฟอร์มลงทะเบียน A4 แนวนอน + ช่องกรอกอีเมล
                var ms = new MemoryStream();
                using (var writer = new PdfWriter(ms))
                using (var pdf = new PdfDocument(writer))
                using (var doc = new Document(pdf, PageSize.A4.Rotate()))
                {
                    var bold = CreateThaiBoldFont();
                    doc.SetFont(CreateThaiFont()).SetFontSize(14);
                    doc.Add(new Paragraph("แบบฟอร์มลงทะเบียน (A4 Landscape)").SetFont(bold).SetFontSize(20).SetFontColor(new DeviceRgb(30, 64, 175)));

                    PdfAcroForm form = PdfAcroForm.GetAcroForm(pdf, true);
                    doc.ShowTextAligned(new Paragraph("อีเมลติดต่อ (Email):").SetFont(bold), 40, 465, 1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);

                    var emailField = PdfFormField.CreateText(pdf, new Rectangle(210, 460, 320, 26), "email", "learner@itextstudio.dev");
                    emailField.SetBackgroundColor(new DeviceRgb(239, 246, 255)).SetBorderColor(new DeviceRgb(37, 99, 235));
                    form.AddField(emailField);
                }
                return ms.ToArray();
                """
        ),

        new SolutionItem(
            Id: "sol-8",
            LessonId: "merge-split",
            QuizId: "quiz-8",
            Title: "เฉลยโจทย์ 8: สกัดข้อความด้วย PdfTextExtractor",
            Module: "Module 7: ฟอร์มและรวมไฟล์",
            Explanation: "เปิดไฟล์ต้นฉบับด้วย PdfDocument(new PdfReader(...)) แล้วใช้ PdfTextExtractor.GetTextFromPage() เพื่อดึงข้อความมาแสดงในเอกสารใหม่",
            KeyTakeaways: "PdfTextExtractor.GetTextFromPage(pdf.GetPage(1))",
            SolutionCode: """
                // เฉลยโจทย์ปฏิบัติ 8: สกัดข้อความด้วย PdfTextExtractor
                byte[] srcBytes;
                using (var s = new MemoryStream())
                {
                    using (var w = new PdfWriter(s))
                    using (var p = new PdfDocument(w))
                    using (var d = new Document(p, PageSize.A4))
                    {
                        d.Add(new Paragraph("Hello iText Core 7.2.6!"));
                    }
                    srcBytes = s.ToArray();
                }

                string extracted;
                using (var rp = new PdfDocument(new PdfReader(new MemoryStream(srcBytes))))
                {
                    extracted = PdfTextExtractor.GetTextFromPage(rp.GetPage(1));
                }

                var outMs = new MemoryStream();
                using (var w = new PdfWriter(outMs))
                using (var p = new PdfDocument(w))
                using (var d = new Document(p, PageSize.A4))
                {
                    d.SetFont(CreateThaiFont()).SetFontSize(14);
                    d.Add(new Paragraph("ผลการสกัดข้อความ (Extracted Text):").SetFont(CreateThaiBoldFont()).SetFontSize(17));
                    d.Add(new Paragraph(extracted).SetFontColor(new DeviceRgb(22, 163, 74)).SetFontSize(16));
                }
                return outMs.ToArray();
                """
        )
    };
}
