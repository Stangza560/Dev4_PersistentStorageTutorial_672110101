using Unity.Tutorials.Editor;
using static DG322.TutorialAuthoring.Spec;

namespace DG322.TutorialAuthoring
{
    public static class Lab2Content
    {
        public const string SceneName = "PersistentStorage - XML JSON Binary";

        public static Tutorial Build() => TutorialBuilder.CreateTutorial(
            "Assets/Tutorials/Lab2_XmlJsonBinary.asset",
            "แล็บที่ 2: บันทึกเป็นไฟล์ XML, JSON และ Binary",
            Differences(), DataAndInterface(), XmlJson(), Binary(), SceneSetup(), Manager(), Testing(), Summary());

        static PageSpec Differences() => Page("XML, JSON และ Binary ต่างกันอย่างไร",
            Text(@"• <b>XML และ JSON</b> เป็นไฟล์ข้อความ (Text file) เปิดด้วย text editor แล้วอ่านเข้าใจได้ มีโครงสร้างซ้อนชั้น ใช้ได้กับหลายภาษาโปรแกรม JSON สั้นกว่าเพราะไม่มีแท็กปิด และมี array ในตัว

• <b>Binary</b> เก็บข้อมูลเป็นไบต์ เปิดด้วย text editor แล้วอ่านไม่ออก ไฟล์เล็กและอ่านเร็ว แต่การอ่านไม่ออกไม่ใช่การรักษาความปลอดภัย คนที่ตั้งใจยังแกะได้

• ไฟล์ข้อความเหมาะกับงานแบบ <b>Data-driven</b> คือให้นักออกแบบเกมแก้ค่าในไฟล์ เช่น ความเร็ว อัตราการยิง จำนวนศัตรูต่อด่าน โดยไม่ต้องแก้โค้ด"),
            Text(@"<b>Serialisation</b> คือการแปลง instance ของคลาสเป็นลำดับข้อมูลเพื่อเขียนลงไฟล์หรือส่งผ่านเครือข่าย ส่วน <b>Deserialisation</b> คือการประกอบข้อมูลนั้นกลับเป็นวัตถุ"));

        static PageSpec DataAndInterface() => Page("คลาสข้อมูลและ interface",
            Text(@"สร้างสคริปต์สองไฟล์ในโฟลเดอร์ Assets/Scripts (คลิกขวาใน Project window เลือก Create > MonoBehaviour Script แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง) คลาส GamePreferencesData เก็บข้อมูลชุดเดียวกับแล็บที่ 1 ส่วน interface IPreferencesStorage บอกแค่ว่าที่เก็บทุกแบบต้อง Save และ Load ได้ ไม่บอกว่าทำอย่างไร"),
            Task("สร้าง GamePreferencesData.cs",
                "ชื่อไฟล์ต้องตรงกับชื่อคลาส",
                C.Script("GamePreferencesData")),
            Code(C.Source("GamePreferencesData.cs")),
            Task("สร้าง IPreferencesStorage.cs",
                "ไฟล์นี้เป็น interface ไม่ใช่ MonoBehaviour ให้แทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง",
                C.Script("IPreferencesStorage")),
            Code(C.Source("IPreferencesStorage.cs")),
            Text(@"คลาสสามคลาสต่อไปนี้ implement interface เดียวกัน แต่เขียนไฟล์คนละรูปแบบ ตัวจัดการ (Manager) จึงเรียก Save และ Load ผ่าน interface ได้โดยไม่ต้องรู้ว่าเป็นไฟล์แบบไหน นี่คือ <b>Polymorphism</b>

SaveLoadManager
      │  เรียก Save / Load
      ▼
«interface» IPreferencesStorage
      ▲            ▲             ▲
XmlStorage   JsonStorage   BinaryStorage
   .xml         .json          .bin"));

        static PageSpec XmlJson() => Page("คลาสสำหรับ XML และ JSON",
            Task("สร้าง XmlStorage.cs",
                "สร้างสคริปต์ชื่อ XmlStorage แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง",
                C.Script("XmlStorage")),
            Code(C.Source("XmlStorage.cs")),
            Task("สร้าง JsonStorage.cs",
                "สร้างสคริปต์ชื่อ JsonStorage แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง",
                C.Script("JsonStorage")),
            Code(C.Source("JsonStorage.cs")),
            Text(@"using var ปิดไฟล์ให้เองเมื่อจบเมธอด แม้จะเกิด exception กลางทาง จึงไม่ต้องเรียก Close() เอง XmlSerializer ต้องการคลาสที่มี public constructor แบบไม่มีพารามิเตอร์และ public field ส่วน JsonUtility ต้องการคลาสที่มี [Serializable]"));

        static PageSpec Binary() => Page("คลาสสำหรับ Binary",
            Task("สร้าง BinaryStorage.cs",
                "สร้างสคริปต์ชื่อ BinaryStorage แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง",
                C.Script("BinaryStorage")),
            Code(C.Source("BinaryStorage.cs")),
            Text(@"<b>ทำไมไม่ใช้ BinaryFormatter</b> ตัวอย่างเก่าหลายแห่งใช้ BinaryFormatter แต่ Unity Manual ระบุว่า API นี้ถูกเลิกใช้ใน .NET สมัยใหม่เพราะมีช่องโหว่ด้านความปลอดภัยร้ายแรง และจะไม่รองรับใน runtime ของ Unity ใบงานนี้จึงเขียนเองด้วย BinaryWriter และ BinaryReader ซึ่งต้องอ่านตามลำดับ field เดียวกับตอนเขียนเสมอ"));

        static PageSpec SceneSetup() => Page("สร้างฉากสำหรับแล็บที่ 2",
            Task("ทำสำเนา Scene ของแล็บที่ 1",
                $"ใน Project window เลือก Scene ของแล็บที่ 1 แล้วกด Ctrl+D (Duplicate) ตั้งชื่อใหม่ว่า <b>{SceneName}</b> แล้วดับเบิลคลิกเพื่อเปิด",
                C.Scene(SceneName)),
            Task("ลบวัตถุที่ไม่ใช้",
                "ลบ <b>ButtonClear</b> และ GameObject <b>PlayerPrefsManager</b> ออก (ฉากนี้ไม่ใช้)",
                C.Absent("ButtonClear", "PlayerPrefsManager")),
            Task("เพิ่ม Dropdown",
                "เพิ่ม UI (Canvas) > Dropdown - TextMeshPro ชื่อ <b>DropdownSaveType</b> แล้วแก้ Options เป็น XML, JSON, Binary ตามลำดับนี้ (ลำดับสำคัญ เพราะโค้ดใช้เลข 0, 1, 2)",
                C.Objects("DropdownSaveType"),
                C.Prop("DropdownSaveType", "TMP_Dropdown", "m_Options.m_Options.Array.size", "3"),
                C.Prop("DropdownSaveType", "TMP_Dropdown", "m_Options.m_Options.Array.data[0].m_Text", "XML"),
                C.Prop("DropdownSaveType", "TMP_Dropdown", "m_Options.m_Options.Array.data[1].m_Text", "JSON"),
                C.Prop("DropdownSaveType", "TMP_Dropdown", "m_Options.m_Options.Array.data[2].m_Text", "Binary")),
            Task("เพิ่มช่องชื่อไฟล์",
                "เพิ่ม Input Field - TextMeshPro ชื่อ <b>InputFieldFileName</b> ตั้งข้อความเริ่มต้น (Text) เป็น <b>PrefsSave</b>",
                C.Objects("InputFieldFileName"),
                C.Prop("InputFieldFileName", "TMP_InputField", "m_Text", "PrefsSave")),
            Task("สร้าง SaveLoadManager",
                "สร้าง GameObject เปล่าชื่อ <b>SaveLoadManager</b> (สคริปต์จะติดในหน้าถัดไป)",
                C.Objects("SaveLoadManager")),
            Text(@"<b>ผังหน้าจอแล็บที่ 2</b>
Save Type      [ Dropdown: XML ▼ ]
File Name      [ PrefsSave ]
Player Name    [ ช่องกรอกข้อความ ]
Score          [ ช่องกรอกข้อความ ]
Music Volume   [ Slider ]
SFX Volume     [ Slider ]
[ Save ]    [ Load ]"));

        static PageSpec Manager() => Page("เขียนสคริปต์ SaveLoadManager",
            Task("สร้าง SaveLoadManager.cs",
                "สร้างสคริปต์ชื่อ SaveLoadManager แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง",
                C.Script("SaveLoadManager")),
            Code(C.Source("SaveLoadManager.cs")),
            Task("ติดสคริปต์ที่ GameObject",
                "ลากสคริปต์ SaveLoadManager ไปวางที่ GameObject <b>SaveLoadManager</b>",
                C.Attached("SaveLoadManager", "SaveLoadManager")),
            Task("ผูก UI ให้ครบ",
                "ลาก UI ไปใส่ช่องของคอมโพเนนท์ SaveLoadManager เหมือนแล็บที่ 1 และใส่ DropdownSaveType กับ InputFieldFileName เพิ่มด้วย รวม 8 ช่อง",
                C.Filled("SaveLoadManager", "SaveLoadManager")),
            Text(@"<b>อธิบายโค้ด</b>

• Application.persistentDataPath คือโฟลเดอร์ที่ Unity จัดให้แต่ละแพลตฟอร์มสำหรับเขียนไฟล์ได้ บน Windows อยู่ใต้ AppData\LocalLow\[company]\[product]
• Resolve() เลือกคลาสและนามสกุลไฟล์จาก Dropdown ไว้ที่เดียว ทั้ง Save และ Load จึงใช้กติกาเดียวกัน
• Path.GetFileName ตัดส่วนโฟลเดอร์ออก กันผู้ใช้พิมพ์ชื่อแบบ ../ ที่พาไฟล์ออกนอกโฟลเดอร์ Saves
• File.Exists กันการโหลดไฟล์ที่ยังไม่เคยเซฟ ซึ่งจะทำให้เกิด exception"));

        static PageSpec Testing() => Page("ทดสอบและผลที่ควรได้",
            Task("เข้า Play Mode",
                "กดปุ่ม Play ที่ Toolbar",
                C.Playing(true)),
            Task("บันทึกทั้งสามรูปแบบ",
                "กรอกค่า เลือก XML แล้วกด Save จากนั้นเลือก JSON กด Save และเลือก Binary กด Save จนมีไฟล์ครบ ดู path เต็มใน Console แล้วเปิดโฟลเดอร์ Saves ควรมีสามไฟล์ คือ PrefsSave.xml, PrefsSave.json และ PrefsSave.bin",
                C.Log("Saved:"),
                C.Files("PrefsSave.xml", "PrefsSave.json", "PrefsSave.bin")),
            Text(@"เปิดทั้งสามไฟล์ด้วย text editor แล้วเทียบกัน ไฟล์ XML และ JSON ควรมีหน้าตาคล้ายตัวอย่างด้านล่าง (ค่าจริงขึ้นกับที่กรอก) ส่วนไฟล์ Binary อ่านไม่ออก ยกเว้นชื่อผู้เล่น"),
            Code(@"// PrefsSave.json
{
    ""playerName"": ""Alice"",
    ""score"": 120,
    ""musicVolume"": 75.0,
    ""sfxVolume"": 40.0
}"),
            Code(@"<!-- PrefsSave.xml (xmlns attributes omitted for readability) -->
<?xml version=""1.0"" encoding=""utf-8""?>
<GamePreferencesData>
  <playerName>Alice</playerName>
  <score>120</score>
  <musicVolume>75</musicVolume>
  <sfxVolume>40</sfxVolume>
</GamePreferencesData>"),
            Text(@"ไฟล์ PrefsSave.bin ของข้อมูลชุดนี้ควรมีขนาด 18 ไบต์ คือ ความยาวชื่อ 1 ไบต์ ตัวอักษร ""Alice"" 5 ไบต์ และตัวเลขอีกสามค่า ค่าละ 4 ไบต์"),
            Task("ทดสอบ Load",
                "ปิดเปิดเกม เลือกรูปแบบไฟล์ทีละแบบแล้วกด Load ค่าควรกลับมาครบทุกแบบ ดูข้อความ Loaded: ใน Console",
                C.Log("Loaded:")),
            Task("ทดสอบไฟล์ที่ไม่มีอยู่",
                "พิมพ์ชื่อไฟล์ที่ไม่มีอยู่ แล้วกด Load ควรเห็นคำเตือน No save file ใน Console และเกมไม่ค้าง",
                C.Log("No save file")),
            Task("ออกจาก Play Mode",
                "กดปุ่ม Play อีกครั้งเพื่อหยุด",
                C.Playing(false)));

        static PageSpec Summary() => Page("สรุปแล็บที่ 2",
            Text(@"ในแล็บนี้คุณเขียนข้อมูลชุดเดียวกันเป็นไฟล์สามรูปแบบผ่าน interface เดียว ตัวจัดการไม่ต้องรู้ว่าเป็นไฟล์แบบไหน เพิ่มรูปแบบใหม่ได้โดยเขียนคลาสที่ implement IPreferencesStorage เพิ่มเท่านั้น

กลับไปที่หน้าต่าง Tutorials แล้วเลือก ""คำถามและรายการส่งงาน"" เพื่อตอบคำถามและตรวจรายการที่ต้องส่ง"));
    }
}
