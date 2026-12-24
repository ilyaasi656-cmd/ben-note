' تشغيل دفتر ورق كتطبيق سطح مكتب (بلا نافذة أوامر)
Set fso = CreateObject("Scripting.FileSystemObject")
base = fso.GetParentFolderName(WScript.ScriptFullName)
parent = fso.GetParentFolderName(base)
electron = fso.BuildPath(parent, "ddmusic-pc\node_modules\electron\dist\electron.exe")
If Not fso.FileExists(electron) Then
  MsgBox "لم أجد Electron. شغّل npm install داخل مجلد paper-notes ثم أعد المحاولة.", 48, "دفتر ورق"
  WScript.Quit
End If
Set sh = CreateObject("WScript.Shell")
sh.Run """" & electron & """ """ & base & """", 1, False
