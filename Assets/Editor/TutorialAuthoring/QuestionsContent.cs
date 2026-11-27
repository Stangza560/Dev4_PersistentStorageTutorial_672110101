using Unity.Tutorials.Editor;
using static DG322.TutorialAuthoring.Spec;

namespace DG322.TutorialAuthoring
{
    public static class QuestionsContent
    {
        public static Tutorial Build() => TutorialBuilder.CreateTutorial(
            "Assets/Tutorials/Questions_Submission.asset",
            "คำถามและรายการส่งงาน",
            Lab1Questions(), Lab2Questions(), Pros(), Checklist(), References());

        static PageSpec Lab1Questions() => Page("คำถามสำหรับแล็บที่ 1",
            Text(@"<b>ทดสอบการทำงานตามลำดับ แล้วเขียนสรุปว่าแต่ละขั้นเกิดอะไรขึ้น และเพราะอะไร</b>

1. ป้อนค่าแล้วกด Save
2. หยุดโปรแกรม แล้วเปิดใหม่อีกครั้ง
3. กด Load
4. กด Clear
5. หยุดโปรแกรม แล้วเปิดใหม่อีกครั้ง
6. กด Load"),
            Text(@"เขียนคำตอบในเอกสารส่งงานตามที่ผู้สอนกำหนด"));

        static PageSpec Lab2Questions() => Page("คำถามสำหรับแล็บที่ 2",
            Text(@"<b>เขียนสรุป เปรียบเทียบข้อแตกต่าง ข้อดี และข้อเสียของ PlayerPrefs, XML, JSON และ Binary โดยรวม</b>"));

        static PageSpec Pros() => Page("ข้อดีและข้อเสียของที่เก็บข้อมูลแต่ละแบบ",
            Text(@"เขียนคำตอบทีละหัวข้อ

1. ลักษณะ ข้อดี และข้อเสียของ <b>PlayerPrefs</b>
2. ลักษณะของไฟล์ <b>XML</b> ข้อดี และข้อเสียของ XML
3. ลักษณะของไฟล์ <b>JSON</b> ข้อดี และข้อเสียของ JSON
4. ลักษณะของไฟล์ <b>Binary</b> ข้อดี และข้อเสียของ Binary"));

        static PageSpec Checklist() => Page("สิ่งที่ต้องส่งและรายการตรวจ",
            Text(@"☐ ภาพหน้าจอฉากแล็บที่ 1 ขณะ Load ค่าที่บันทึกไว้หลังปิดเปิดเกม
☐ ภาพหน้าจอ Inspector ของ PlayerPrefsManager ที่ผูก UI ครบทุกช่อง
☐ ไฟล์ PrefsSave.xml, PrefsSave.json และ PrefsSave.bin จากแล็บที่ 2
☐ ภาพหน้าจอ text editor ที่เปิดไฟล์ทั้งสามเทียบกัน
☐ ภาพหน้าจอ Console ที่แสดงคำเตือน No save file เมื่อโหลดชื่อไฟล์ที่ไม่มี
☐ สคริปต์ทั้งหมด: PlayerPrefsManager.cs, GamePreferencesData.cs, IPreferencesStorage.cs, XmlStorage.cs, JsonStorage.cs, BinaryStorage.cs, SaveLoadManager.cs
☐ คำตอบใน Quiz"));

        static PageSpec References() => Page("เอกสารอ้างอิง",
            Text(@"• Unity Technologies. Scripting API: PlayerPrefs
  https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerPrefs.html
• Unity Technologies. Scripting API: Application.persistentDataPath
  https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application-persistentDataPath.html
• Unity Technologies. Manual: JSON serialization
  https://docs.unity.com/en-us/engine/6000.0/manual/programming-environment/code-reload-serialization/script-serialization/json-serialization
• Unity Technologies. Manual: Incompatible .NET API reference (BinaryFormatter)
  https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/overview-of-dot-net-in-unity/dotnet-incompatible-api
• Microsoft. BinaryWriter Class
  https://learn.microsoft.com/en-us/dotnet/api/system.io.binarywriter
• W3Schools. JSON vs XML
  https://www.w3schools.com/js/js_json_xml.asp"));
    }
}
