using Unity.Tutorials.Editor;
using static DG322.TutorialAuthoring.Spec;

namespace DG322.TutorialAuthoring
{
    public static class Lab1Content
    {
        public const string SceneName = "PersistentStorage - PlayerPrefs";

        public static Tutorial Build() => TutorialBuilder.CreateTutorial(
            "Assets/Tutorials/Lab1_PlayerPrefs.asset",
            "แล็บที่ 1: PlayerPrefs",
            Intro(), Review(), SceneAndCanvas(), Layout(), Script(), Binding(), Testing(), WhereStored(), Summary());

        static PageSpec Intro() => Page("แล็บที่ 1: PlayerPrefs",
            Text(@"<b>บทนำ (Introduction)</b>

เกมแทบทุกเกมต้องจำอะไรบางอย่างไว้หลังผู้เล่นปิดเกม เช่น ชื่อผู้เล่น คะแนน หรือระดับเสียงที่ตั้งไว้ ข้อมูลที่อยู่ในตัวแปรจะหายทันทีที่ปิดเกม เพราะอยู่ในหน่วยความจำหลัก (RAM) ถ้าอยากให้ข้อมูลอยู่ต่อ ต้องเขียนลงหน่วยความจำถาวร (Persistent Storage) เช่น ดิสก์ของเครื่อง"),
            Text(@"ใบงานนี้มีสองแล็บที่ใช้ข้อมูลชุดเดียวกัน ได้แก่ ชื่อผู้เล่น คะแนน ระดับเสียงเพลง และระดับเสียงประกอบ

• <b>แล็บที่ 1</b> เก็บข้อมูลด้วย PlayerPrefs ซึ่ง Unity เตรียมไว้ให้
• <b>แล็บที่ 2</b> เก็บข้อมูลเป็นไฟล์สามรูปแบบ คือ XML, JSON และ Binary แล้วเปรียบเทียบกัน"),
            Text(@"<b>สิ่งที่ควรรู้มาก่อน (Pre-requisites)</b>

1. การเขียนโปรแกรมเชิงวัตถุ โดยเฉพาะเรื่อง Interface และ Polymorphism
2. การสร้าง UI ด้วย Canvas และ TextMeshPro ใน Unity
3. โครงสร้างข้อมูล XML, JSON และ Binary เบื้องต้น

<b>วัตถุประสงค์ (Objectives)</b>

1. ใช้ Unity PlayerPrefs เก็บและอ่านค่าตั้งของผู้เล่นได้
2. บันทึกและอ่านข้อมูลเป็นไฟล์ XML, JSON และ Binary ผ่าน interface เดียวกันได้
3. อธิบายข้อดีข้อเสียของที่เก็บข้อมูลแต่ละแบบได้"),
            Text(@"<b>หมายเหตุ</b> ถ้า Unity ถามให้ Import TMP Essentials (TextMeshPro) ตอนสร้าง UI แรก ให้กด Import TMP Essentials แล้วทำต่อ"));

        static PageSpec Review() => Page("ทบทวน PlayerPrefs",
            Text(@"PlayerPrefs ใช้เก็บค่าตั้ง (Preferences) ของผู้เล่นบนเครื่องที่ติดตั้งเกม ทำงานแบบคู่ key กับ value คล้าย Dictionary เก็บได้สามชนิด คือ int, float และ string เมธอดทั้งหมดเป็น static จึงเรียกผ่านชื่อคลาสได้เลย"),
            Code(@"// write
PlayerPrefs.SetFloat(""Health"", 50.0f);
PlayerPrefs.SetInt(""SoundVolume"", 20);
PlayerPrefs.SetString(""PlayerName"", ""MyName"");
PlayerPrefs.Save();                 // write to disk now

// read (2nd argument = default value if the key is missing)
float health = PlayerPrefs.GetFloat(""Health"", 100f);
int volume = PlayerPrefs.GetInt(""SoundVolume"", 50);
string playerName = PlayerPrefs.GetString(""PlayerName"", """");

// check / delete
bool exists = PlayerPrefs.HasKey(""Health"");
PlayerPrefs.DeleteKey(""Health"");    // one key
PlayerPrefs.DeleteAll();            // every key of this game"),
            Text(@"<b>ข้อควรระวัง</b> PlayerPrefs ไม่เข้ารหัสข้อมูล ผู้เล่นเปิดอ่านและแก้ได้ จึงห้ามใช้เก็บรหัสผ่านหรือข้อมูลลับ และไม่ควรเรียก Save() ระหว่างเล่น เพราะอาจทำให้เกมกระตุก ถ้าไม่เรียก Unity จะเขียนให้เองตอนปิดเกม"));

        static PageSpec SceneAndCanvas() => Page("สร้างฉากและ Canvas",
            Task("สร้างและบันทึก Scene",
                $"สร้าง Scene ใหม่ด้วย File > New Scene แล้วบันทึกด้วย File > Save As ไว้ในโฟลเดอร์ Assets/Scenes ตั้งชื่อว่า <b>{SceneName}</b> (ต้องสะกดตรงทุกตัวอักษร)",
                C.Scene(SceneName)),
            Task("สร้าง Canvas และ Panel",
                "คลิกขวาใน Hierarchy เลือก UI (Canvas) > Canvas จากนั้นคลิกขวาที่ Canvas เลือก UI (Canvas) > Panel ตรวจว่ามี <b>EventSystem</b> ใน Hierarchy ด้วย ถ้าไม่มีให้เพิ่มจาก UI (Canvas) > Event System",
                C.Objects("Canvas", "Panel", "EventSystem")));

        static PageSpec Layout() => Page("จัดวาง UI",
            Text(@"วาง UI ใน Panel ตามผังด้านล่าง ใช้ InputField, Text, Slider และ Button แบบ TextMeshPro (เมนู UI (Canvas) ใน Hierarchy)

<b>ผังหน้าจอ</b>"),
            Image("Assets/Tutorials/Images/lab1_ui_layout.png"),
            Text(@"<b>ชื่อวัตถุใน Hierarchy</b> (ตั้งชื่อให้ตรงทุกตัวอักษร)

Canvas
  Panel
    TextPlayerName
    TextScoreLabel
    TextMusicVolume
    TextSFXVolume
    InputFieldPlayerName
    InputFieldScore
    SliderMusicVol
    SliderSFXVol
    ButtonSave
    ButtonLoad
    ButtonClear
EventSystem"),
            Task("สร้างและตั้งชื่อวัตถุ UI ให้ครบ",
                "สร้าง UI ทั้ง 11 ชิ้นใน Panel และตั้งชื่อตามผังด้านบน",
                C.Objects("TextPlayerName", "TextScoreLabel", "TextMusicVolume", "TextSFXVolume",
                    "InputFieldPlayerName", "InputFieldScore", "SliderMusicVol", "SliderSFXVol",
                    "ButtonSave", "ButtonLoad", "ButtonClear")),
            Task("ตั้งค่า Slider",
                "เลือก <b>SliderMusicVol</b> และ <b>SliderSFXVol</b> แล้วตั้ง Max Value เป็น 100",
                C.Prop("SliderMusicVol", "Slider", "m_MaxValue", "100"),
                C.Prop("SliderSFXVol", "Slider", "m_MaxValue", "100")),
            Task("ตั้งค่าช่องคะแนน",
                "เลือก <b>InputFieldScore</b> แล้วตั้ง Content Type เป็น Integer Number เพื่อให้กรอกได้เฉพาะตัวเลข",
                C.Prop("InputFieldScore", "TMP_InputField", "m_ContentType", "2")));

        static PageSpec Script() => Page("เขียนสคริปต์ PlayerPrefsManager",
            Task("สร้าง GameObject ว่าง",
                "คลิกขวาใน Hierarchy เลือก Create Empty ตั้งชื่อว่า <b>PlayerPrefsManager</b>",
                C.Objects("PlayerPrefsManager")),
            Task("สร้างสคริปต์",
                "ใน Project window คลิกขวาที่โฟลเดอร์ Assets/Scripts เลือก Create > MonoBehaviour Script ตั้งชื่อ <b>PlayerPrefsManager</b> เปิดไฟล์แล้วแทนที่โค้ดทั้งหมดด้วยโค้ดด้านล่าง (กดปุ่มคัดลอกที่มุมขวาบนของกล่องโค้ดได้) จากนั้นบันทึกไฟล์และรอให้ Unity คอมไพล์เสร็จ",
                C.Script("PlayerPrefsManager")),
            Code(C.Source("PlayerPrefsManager.cs")),
            Task("ติดสคริปต์ที่ GameObject",
                "ลากสคริปต์ PlayerPrefsManager ไปวางที่ GameObject <b>PlayerPrefsManager</b> ใน Hierarchy",
                C.Attached("PlayerPrefsManager", "PlayerPrefsManager")),
            Text(@"<b>อธิบายโค้ด</b>

• [SerializeField] ทำให้ฟิลด์ private โผล่ใน Inspector เพื่อลาก UI มาใส่ได้
• Start() ผูกปุ่มทั้งสามเข้ากับเมธอดที่ต้องทำเมื่อกด
• int.TryParse กันไม่ให้เกิด exception เมื่อช่องคะแนนว่าง
• HasKey กันกรณียังไม่เคย Save ถ้าไม่เช็ก GetString จะคืนสตริงว่างมาทับค่าบนจอ"));

        static PageSpec Binding() => Page("ผูก UI กับคอมโพเนนท์",
            Text(@"เลือก GameObject <b>PlayerPrefsManager</b> แล้วลากวัตถุจาก Hierarchy ไปใส่ช่องใน Inspector ตามตารางนี้ ช่องไหนว่าง (None) จะเกิด NullReferenceException ตอนกด Play

<b>ช่องใน Inspector  →  วัตถุใน Hierarchy</b>
Input Field Player Name  →  InputFieldPlayerName
Input Field Score  →  InputFieldScore
Slider Music Volume  →  SliderMusicVol
Slider SFX Volume  →  SliderSFXVol
Save Button  →  ButtonSave
Load Button  →  ButtonLoad
Clear Button  →  ButtonClear"),
            Task("ผูกให้ครบทุกช่อง",
                "ลากวัตถุใส่ทั้ง 7 ช่อง จนไม่มีช่องไหนเป็น None",
                C.Filled("PlayerPrefsManager", "PlayerPrefsManager")));

        static PageSpec Testing() => Page("ทดสอบและผลที่ควรได้",
            Text(@"ทดสอบตามลำดับในตารางนี้ คำว่า ""ปิดเปิดเกม"" หมายถึงกดปุ่ม Play เพื่อหยุด แล้วกด Play อีกครั้ง

<b>1.</b> กรอกชื่อ คะแนน เลื่อน Slider แล้วกด Save → หน้าจอไม่เปลี่ยน Console ขึ้น ""PlayerPrefs saved""
<b>2.</b> ปิดเปิดเกม → ช่องต่าง ๆ กลับเป็นค่าเริ่มต้น เพราะ UI ไม่ได้จำค่าเอง
<b>3.</b> กด Load → ค่าที่ Save ไว้ในขั้นที่ 1 กลับมาครบ
<b>4.</b> กด Clear → หน้าจอยังแสดงค่าเดิม เพราะ DeleteAll ลบเฉพาะค่าที่เก็บไว้
<b>5.</b> ปิดเปิดเกม → ช่องต่าง ๆ กลับเป็นค่าเริ่มต้น
<b>6.</b> กด Load → ไม่มีอะไรเปลี่ยน เพราะไม่มี key เหลือแล้ว"),
            Task("เข้า Play Mode",
                "กดปุ่ม Play ที่ Toolbar",
                C.Playing(true)),
            Task("ทดสอบ Save",
                "กรอกชื่อ คะแนน เลื่อน Slider ทั้งสองตัว แล้วกด Save ดูข้อความ PlayerPrefs saved ใน Console",
                C.Log("PlayerPrefs saved"),
                C.Prefs(true, "PlayerName", "Score", "MusicVolume", "SFXVolume")),
            Task("ทดสอบ Clear",
                "กด Clear แล้วดูข้อความ PlayerPrefs cleared ใน Console",
                C.Log("PlayerPrefs cleared"),
                C.Prefs(false, "PlayerName", "Score", "MusicVolume", "SFXVolume")),
            Text(@"ทำขั้นที่ 2 ถึง 6 ในตารางต่อเอง แล้วจดผลที่เห็นไว้ตอบคำถามในแล็บ ทำเสร็จแล้วกด Play อีกครั้งเพื่อหยุด"),
            Task("ออกจาก Play Mode",
                "กดปุ่ม Play อีกครั้งเพื่อหยุด",
                C.Playing(false)));

        static PageSpec WhereStored() => Page("PlayerPrefs เก็บไว้ที่ไหน",
            Text(@"ค่าไม่ได้อยู่ในโฟลเดอร์โปรเจกต์ แต่อยู่ในที่เก็บของระบบปฏิบัติการ ตำแหน่งตาม Unity Manual มีดังนี้

• <b>Windows</b> registry ใต้ HKCU\Software\[company name]\[product name]
  ตอนรันใน Editor อยู่ใต้ HKCU\Software\Unity\UnityEditor\[company name]\[product name]
• <b>macOS</b> ไฟล์ .plist ในโฟลเดอร์ ~/Library/Preferences
• <b>Android</b> SharedPreferences  <b>iOS</b> NSUserDefaults  <b>Web</b> IndexedDB

ชื่อ company และ product ตั้งได้ที่ Edit > Project Settings > Player"));

        static PageSpec Summary() => Page("สรุปแล็บที่ 1",
            Text(@"ในแล็บนี้คุณได้ใช้ PlayerPrefs เก็บและอ่านชื่อผู้เล่น คะแนน และระดับเสียง และเห็นว่าค่าเหล่านั้นอยู่ต่อหลังปิดเปิดเกม

ข้อจำกัดที่ควรจำ คือ PlayerPrefs เก็บได้แค่ int, float และ string ไม่เข้ารหัส และไม่เหมาะกับข้อมูลที่ซับซ้อน แล็บที่ 2 จะเก็บข้อมูลชุดเดียวกันเป็นไฟล์ XML, JSON และ Binary

กลับไปที่หน้าต่าง Tutorials แล้วเลือก ""แล็บที่ 2"" เพื่อทำต่อ"));
    }
}
