Imports SkyReader_GUI.FigureIO
'WARNING:
'We don't Try and Catch here.  Due to complexity of the values
Public Class Exp
	Shared Sub GetEXP()
		'00000-00999 is Level 1
		'01000-02199 is Level 2
		'02200-03799 is Level 3
		'03800-05999 is Level 4
		'06000-08999 is Level 5
		'09000-12999 is Level 6
		'13000-18199 is Level 7
		'18200-24799 is Level 8
		'24800-32999 is Level 9
		'33000-42699 is Level 10
		'42700-53899 is Level 11
		'53900-66599 is Level 12
		'66600-80799 is Level 13
		'80800-96499 is Level 14
		'96500-113699 is Level 15
		'113700-132399 is Level 16
		'132400-152599 is Level 17
		'152600-174299 is Level 18
		'174300-197499 is Level 19
		'197500 is Level 20
		Dim EXPRegion0(3) As Byte
		Dim EXPRegion0Value As ULong
		Dim EXPRegion0Offset113Value As ULong
		Dim EXPRegion1Offset113(3) As Byte
		Dim EXPRegion0Offset118Value As ULong
		Dim EXPRegion0Offset118(3) As Byte

		Dim EXPRegion1(3) As Byte
		Dim EXPRegion1Value As ULong
		Dim EXPRegion1Offset2D3Value As ULong
		Dim EXPRegion1Offset2D3(3) As Byte
		Dim EXPRegion1Offset2D8Value As ULong
		Dim EXPRegion1Offset2D8(3) As Byte

		Dim TotalEXP As ULong

		'Remember all values are offset 1C0
		Dim Counter As Integer = 0
		Do Until Counter = 2
			EXPRegion0(Counter) = WholeFile(&H80 + Counter)
			Counter += 1
		Loop

		'EXPRegion0(2) = 0
		'EXPRegion0(3) = 0
		'UInt32 must be 4 bytes.
		EXPRegion0Value = BitConverter.ToUInt32(EXPRegion0, 0)

		Counter = 0
		Do Until Counter = 2
			EXPRegion1Offset113(Counter) = WholeFile(&H113 + Counter)
			Counter += 1
		Loop
		'EXPRegion1(2) = 0
		'EXPRegion1(3) = 0
		EXPRegion0Offset113Value = BitConverter.ToUInt32(EXPRegion1Offset113, 0)

		Counter = 0
		Do Until Counter = 3
			EXPRegion0Offset118(Counter) = WholeFile(&H118 + Counter)
			Counter += 1
		Loop
		'EXPRegion1Offset2D3(2) = 0
		'EXPRegion1Offset2D3(3) = 0
		EXPRegion0Offset118Value = BitConverter.ToUInt32(EXPRegion0Offset118, 0)



		'Region1
		Counter = 0
		Do Until Counter = 2
			EXPRegion1(Counter) = WholeFile(&H240 + Counter)
			Counter += 1
		Loop
		'EXPRegion1(2) = 0
		'EXPRegion1(3) = 0
		EXPRegion1Value = BitConverter.ToUInt32(EXPRegion1, 0)


		Counter = 0
		Do Until Counter = 2
			EXPRegion1Offset2D3(Counter) = WholeFile(&H2D3 + Counter)
			Counter += 1
		Loop
		'EXPRegion1Offset2D3(2) = 0
		'EXPRegion1Offset2D3(3) = 0
		EXPRegion1Offset2D3Value = BitConverter.ToUInt32(EXPRegion1Offset2D3, 0)


		Counter = 0
		Do Until Counter = 3
			EXPRegion1Offset2D8(Counter) = WholeFile(&H2D8 + Counter)
			Counter += 1
		Loop
		'EXPRegion1Offset2D8(3) = 0
		EXPRegion1Offset2D8Value = BitConverter.ToUInt32(EXPRegion1Offset2D8, 0)

		If Figures.UseRegion0() Then
			TotalEXP = EXPRegion0Value + EXPRegion0Offset113Value + EXPRegion0Offset118Value
		Else
			TotalEXP = EXPRegion1Value + EXPRegion1Offset2D3Value + EXPRegion1Offset2D8Value
		End If

		Select Case TotalEXP
			Case 0 To 999
				frmMain.numLevel.Value = 1
			Case 1000 To 2199
				frmMain.numLevel.Value = 2
			Case 2200 To 3799
				' Is Level 3
				frmMain.numLevel.Value = 3
			Case 3800 To 5999
				' Is Level 4
				frmMain.numLevel.Value = 4
			Case 6000 To 8999
				'Is Level 5
				frmMain.numLevel.Value = 5
			Case 9000 To 12999
				'Is Level 6
				frmMain.numLevel.Value = 6
			Case 13000 To 18199
				'Is Level 7
				frmMain.numLevel.Value = 7
			Case 18200 To 24799
				'Is Level 8
				frmMain.numLevel.Value = 8
			Case 24800 To 32999
				'Is Level 9
				frmMain.numLevel.Value = 9
			Case 33000 To 42699
				'Is Level 10
				frmMain.numLevel.Value = 10
			Case 42700 To 53899
				'Is Level 11
				frmMain.numLevel.Value = 11
			Case 53900 To 66599
				'Is Level 12
				frmMain.numLevel.Value = 12
			Case 66600 To 80799
				'Is Level 13
				frmMain.numLevel.Value = 13
			Case 80800 To 96499
				'Is Level 14
				frmMain.numLevel.Value = 14
			Case 96500 To 113699
				'Is Level 15
				frmMain.numLevel.Value = 15
			Case 113700 To 132399
				'Is Level 16
				frmMain.numLevel.Value = 16
			Case 132400 To 152599
				'Is Level 17
				frmMain.numLevel.Value = 17
			Case 152600 To 174299
				'Is Level 18
				frmMain.numLevel.Value = 18
			Case 174300 To 197499
				'Is Level 19
				frmMain.numLevel.Value = 19
			Case 197500 To 9999999
				'Is Level 20
				frmMain.numLevel.Value = 20
		End Select
		'MessageBox.Show(TotalEXP)
	End Sub
	Shared Sub WriteEXP()
		'We need to setup THREE Byte arrays
		Dim EXP1 As Byte() = BitConverter.GetBytes(0)
		Dim EXP2 As Byte() = BitConverter.GetBytes(0)
		Dim EXP3 As Byte() = BitConverter.GetBytes(0)

		Select Case frmMain.numLevel.Value
			Case 1
				'00000-00999 is Level 1
				EXP1 = BitConverter.GetBytes(0)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 2
				'01000-02199 is Level 2
				EXP1 = BitConverter.GetBytes(1000)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 3
				'02200-03799 is Level 3
				EXP1 = BitConverter.GetBytes(2200)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 4
				'03800-05999 is Level 4
				EXP1 = BitConverter.GetBytes(3800)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 5
				'06000-08999 is Level 5
				EXP1 = BitConverter.GetBytes(6000)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 6
				'09000-12999 is Level 6
				EXP1 = BitConverter.GetBytes(9000)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 7
				'13000-18199 is Level 7
				EXP1 = BitConverter.GetBytes(13000)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 8
				'18200-24799 is Level 8
				EXP1 = BitConverter.GetBytes(18200)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 9
				'24800-32999 is Level 9
				EXP1 = BitConverter.GetBytes(24800)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 10
				'33000-42699 is Level 10
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(0)
				EXP3 = BitConverter.GetBytes(0)
			Case 11
				'42700-53899 is Level 11
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(9700)
				EXP3 = BitConverter.GetBytes(0)
			Case 12
				'53900-66599 is Level 12
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(20900)
				EXP3 = BitConverter.GetBytes(0)
			Case 13
				'66600-80799 is Level 13
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(33000)
				EXP3 = BitConverter.GetBytes(0)
			Case 14
				'80800-96499 is Level 14
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(47800)
				EXP3 = BitConverter.GetBytes(0)
			Case 15
				'96500-113699 is Level 15
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(0)
			Case 16
				'113700-132399 is Level 16
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(17200)
			Case 17
				'132400-152599 is Level 17
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(35900)
			Case 18
				'152600-174299 is Level 18
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(56100)
			Case 19
				'174300-197499 is Level 19
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(77800)
			Case 20
				'197500 is Level 20
				EXP1 = BitConverter.GetBytes(33000)
				EXP2 = BitConverter.GetBytes(63500)
				EXP3 = BitConverter.GetBytes(101000)
		End Select

		' Region 0
		WriteExpToRegion(
			exp1Offset:=&H80,
			exp2Offset:=&H113,
			exp3Offset:=&H118,
			EXP1:=EXP1,
			EXP2:=EXP2,
			EXP3:=EXP3
		)

		' Region 1
		WriteExpToRegion(
			exp1Offset:=&H240,
			exp2Offset:=&H2D3,
			exp3Offset:=&H2D8,
			EXP1:=EXP1,
			EXP2:=EXP2,
			EXP3:=EXP3
		)
	End Sub

	Private Shared Sub WriteExpToRegion(
		ByVal exp1Offset As Integer,
		ByVal exp2Offset As Integer,
		ByVal exp3Offset As Integer,
		ByVal EXP1 As Byte(),
		ByVal EXP2 As Byte(),
		ByVal EXP3 As Byte()
	)

		' Clear all EXP fields first.
		WholeFile(exp1Offset) = &H0
		WholeFile(exp1Offset + 1) = &H0

		WholeFile(exp2Offset) = &H0
		WholeFile(exp2Offset + 1) = &H0

		WholeFile(exp3Offset) = &H0
		WholeFile(exp3Offset + 1) = &H0
		WholeFile(exp3Offset + 2) = &H0

		' EXP1 is always used.
		WholeFile(exp1Offset) = EXP1(0)
		WholeFile(exp1Offset + 1) = EXP1(1)

		' EXP2 only matters for level 11+.
		If frmMain.numLevel.Value > 10 Then
			WholeFile(exp2Offset) = EXP2(0)
			WholeFile(exp2Offset + 1) = EXP2(1)
		End If

		' EXP3 only matters for level 16+.
		If frmMain.numLevel.Value > 15 Then
			WholeFile(exp3Offset) = EXP3(0)
			WholeFile(exp3Offset + 1) = EXP3(1)
			WholeFile(exp3Offset + 2) = EXP3(2)
		End If

	End Sub
End Class

