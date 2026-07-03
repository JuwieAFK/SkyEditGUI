Imports SkyReader_GUI.FigureIO
Imports System.Text

Public Class Nickname

	Public Shared Function IsUnicode(input As String) As Boolean
		If input Is Nothing Then Return False

		For Each ch As Char In input
			Dim code = AscW(ch)

			If code <> 0 AndAlso (code < 32 OrElse code > 126) Then
				Return False
			End If
		Next

		Return True
	End Function

	Shared Sub GetNickname()
		Dim Name1 As String
		Dim Name2 As String
		Dim FullName0 As String
		Dim FullName1 As String
		Dim NameBytes(15) As Byte
		'Region0 Name
		Dim Counter As Integer = 0
		Do Until Counter = 16
			NameBytes(Counter) = WholeFile(&HA0 + Counter)
			Counter += 1
		Loop
		Counter = 0

		Name1 = Encoding.Unicode.GetString(NameBytes)
		ReDim NameBytes(15) 'Don't preserve.  We are going to overwrite it.
		Counter = 0
		Do Until Counter = 16
			NameBytes(Counter) = WholeFile(&HC0 + Counter)
			Counter += 1
		Loop

		Name2 = Encoding.Unicode.GetString(NameBytes)
		FullName0 = Name1 & Name2

		Counter = 0
		ReDim NameBytes(15) 'Don't preserve.  We are going to overwrite it.
		Do Until Counter = 16
			NameBytes(Counter) = WholeFile(&H260 + Counter)
			Counter += 1
		Loop
		Name1 = Encoding.Unicode.GetString(NameBytes)

		ReDim NameBytes(15) 'Don't preserve.  We are going to overwrite it.
		Counter = 0
		Do Until Counter = 16
			NameBytes(Counter) = WholeFile(&H280 + Counter)
			Counter += 1
		Loop
		Name2 = Encoding.Unicode.GetString(NameBytes)
		FullName1 = Name1 & Name2

		If Figures.UseRegion0() Then
			frmMain.txtName.Text = FullName0
		Else
			frmMain.txtName.Text = FullName1
		End If
	End Sub

	Shared Sub SetNickname()

		Dim nameText As String = frmMain.txtName.Text

		If nameText.Length > 16 Then
			nameText = nameText.Substring(0, 16)
		End If

		Dim namePart1 As String = ""
		Dim namePart2 As String = ""

		If nameText.Length > 8 Then
			namePart1 = nameText.Substring(0, 8)
			namePart2 = nameText.Substring(8)
		Else
			namePart1 = nameText
		End If

		' Region 0 copy A
		WriteFixedUnicodeString(&HA0, namePart1, &H10)
		WriteFixedUnicodeString(&HC0, namePart2, &H10)

		' Region 0 copy B
		WriteFixedUnicodeString(&H260, namePart1, &H10)
		WriteFixedUnicodeString(&H280, namePart2, &H10)
	End Sub

	Private Shared Sub WriteFixedUnicodeString(ByVal offset As Integer, ByVal text As String, ByVal fixedLength As Integer)

		Dim output(fixedLength - 1) As Byte
		Dim encoded As Byte() = Encoding.Unicode.GetBytes(text)

		Dim copyLength As Integer = Math.Min(encoded.Length, fixedLength)

		Buffer.BlockCopy(encoded, 0, output, 0, copyLength)
		Buffer.BlockCopy(output, 0, WholeFile, offset, fixedLength)

	End Sub
End Class
