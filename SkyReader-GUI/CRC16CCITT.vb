Imports System.Text
Imports SkyReader_GUI.FigureIO
Public Class CRC16CCITT

	'Our Checksum that will be generated.

	Public Shared Bytes() As Byte = Nothing
	Public Shared Counter As Integer = 0

	Public Shared Region0TypeTrapCRC As String
	Public Shared Region1TypeTrapCRC As String

	Public Shared Region0Type4CRC As String
	Public Shared Region1Type4CRC As String

	Public Shared Region0Type3CRC As String
	Public Shared Region1Type3CRC As String

	Public Shared Region0Type2CRC As String
	Public Shared Region1Type2CRC As String

	Public Shared Region0Type1CRC As String
	Public Shared Region1Type1CRC As String

	Public Shared Region0Type0CRC As String

	'Type 0 Checksum is all the bytes from 0x000 to 0x01D.
	'Type 1 Checksum is The Bytes from 0x080 to 0x08F, with the Bytes 0x08E and 0x08F being set to 05 and 00 respectively.
	'Type 2 Checksum is The NEXT Four Blocks (Though we are only reading three of them), Excluding the Block 0x0B if we are going from Offset 0x08 and block 0x270 if we are going from Block 0x240.
	'Type 3 Checksum is Like Type 2, but add 14 BLOCKS of Zero at the end of the Array.
	'Type 4 Checksum is The NEXT Four Blocks, after Type 2's Block.  It is like Type 2 except that the Inital Two bytes must be set to 06 and 01 respectively.

	'Traps and Crystals use their own Unique things.  Because of course they do.
	'Yes, Type 3 and Type 2 must be done first before we can do Type 1

	Public Shared Function GetCrc() As String
		Dim crc As Integer = &HFFFF ' Starting value 
		Dim Polynom As Integer = &H1021 ' As in X^16 + X^12 + X^5 + 1 

		Dim bit As Boolean
		Dim c15 As Boolean
		Dim i As Integer

		' Calculate the CRC: 
		For Each b As Byte In Bytes
			For i = 0 To 7
				bit = ((b >> (7 - i) And 1)) '= 1) 
				c15 = ((crc >> 15 And 1)) '= 1) 
				crc <<= 1
				If c15 Xor bit Then
					crc = crc Xor Polynom
				End If
			Next
		Next

		crc = crc And &HFFFF

		' De crc-variable is a decimal value. We return a Hex-value, so we need to convert this to hex. 
		' The 16 in the Convert-method means the Hex-base. 
		Dim retVal As String = Convert.ToString(crc, 16)

		If retVal.Length <> 4 Then
			Do Until retVal.Length = 4
				retVal = "0" & retVal
			Loop
		End If
		'MessageBox.Show(retVal)
		Return retVal

	End Function

	Shared Sub WriteCheckSums()
		Dim NewChecksumType0(1) As Byte
		Dim NewChecksumRegion0Type1(1) As Byte
		Dim NewChecksumRegion0Type2(1) As Byte
		Dim NewChecksumRegion0Type3(1) As Byte
		Dim NewChecksumRegion0Type4(1) As Byte

		Dim NewChecksumRegion1Type1(1) As Byte
		Dim NewChecksumRegion1Type2(1) As Byte
		Dim NewChecksumRegion1Type3(1) As Byte
		Dim NewChecksumRegion1Type4(1) As Byte


		'Since we are getting back a String value, I use the Function to convert that String back to a Byte Array.
		'Type 0
		CalculateSerialXOR()
		NewChecksumType0 = AES.StringToByteArray(CalculateType0)

		If blnTrap = False Then
			'Type 3
			NewChecksumRegion0Type3 = AES.StringToByteArray(CalculateRegion0Type3)
			NewChecksumRegion1Type3 = AES.StringToByteArray(CalculateRegion1Type3)

			'Type 3
			WholeFile(&H8A) = NewChecksumRegion0Type3(0)
			WholeFile(&H8B) = NewChecksumRegion0Type3(1)

			WholeFile(&H24A) = NewChecksumRegion1Type3(0)
			WholeFile(&H24B) = NewChecksumRegion1Type3(1)
		Else
			NewChecksumRegion0Type3 = AES.StringToByteArray(CalculateRegion0TypeTrap)
			NewChecksumRegion1Type3 = AES.StringToByteArray(CalculateRegion1TypeTrap)

			WholeFile(&H8A) = NewChecksumRegion0Type3(0)
			WholeFile(&H8B) = NewChecksumRegion0Type3(1)

			WholeFile(&H24A) = NewChecksumRegion1Type3(0)
			WholeFile(&H24B) = NewChecksumRegion1Type3(1)
		End If


		'Type 2
		NewChecksumRegion0Type2 = AES.StringToByteArray(CalculateRegion0Type2)
		NewChecksumRegion1Type2 = AES.StringToByteArray(CalculateRegion1Type2)

		If blnTrap = False Then
			'Type 4
			NewChecksumRegion0Type4 = AES.StringToByteArray(CalculateRegion0Type4)
			NewChecksumRegion1Type4 = AES.StringToByteArray(CalculateRegion1Type4)
			'Type 4
			WholeFile(&H110) = NewChecksumRegion0Type4(0)
			WholeFile(&H111) = NewChecksumRegion0Type4(1)


			WholeFile(&H2D0) = NewChecksumRegion1Type4(0)
			WholeFile(&H2D1) = NewChecksumRegion1Type4(1)
		Else
			'Don't do anything related to Type 4 if we are working with a Trap.
			'It will mangle/break the Third Villian in the Trap.
		End If

		'We Seek after we Generate the Checksum to set our position
		'We do this because we have been ALL over this file.

		'Type 0
		WholeFile(&H1E) = NewChecksumType0(0)
		WholeFile(&H1F) = NewChecksumType0(1)

		'Type 2
		WholeFile(&H8C) = NewChecksumRegion0Type2(0)
		WholeFile(&H8D) = NewChecksumRegion0Type2(1)

		WholeFile(&H24C) = NewChecksumRegion1Type2(0)
		WholeFile(&H24D) = NewChecksumRegion1Type2(1)

		'We calculate Type 1 last because of it's reliance on the other checksums
		'Type 1
		NewChecksumRegion0Type1 = AES.StringToByteArray(CalculateRegion0Type1)
		NewChecksumRegion1Type1 = AES.StringToByteArray(CalculateRegion1Type1)

		WholeFile(&H8E) = NewChecksumRegion0Type1(0)
		WholeFile(&H8F) = NewChecksumRegion0Type1(1)

		WholeFile(&H24E) = NewChecksumRegion1Type1(0)
		WholeFile(&H24F) = NewChecksumRegion1Type1(1)

		WriteCrc(&H8E, CalculateRegion0Type1())
		WriteCrc(&H24E, CalculateRegion1Type1())
	End Sub

	Shared Sub Checksums()
		'Get Type 0 Checksum
		VerifyRegion0Type0()
		VerifySerialXOR()
		'Get Type 3 Checksum
		VerifyRegion0Type3()
		VerifyRegion1Type3()

		'Get Type 2 Checksum
		VerifyRegion0Type2()
		VerifyRegion1Type2()

		'Get Type 1 Checksum
		VerifyRegion0Type1()
		VerifyRegion1Type1()

		'Get Type 4 Checksum
		VerifyRegion0Type4()
		VerifyRegion1Type4()
	End Sub

    Public Shared Function CanRepairCorruption() As Boolean
        Return (Region0CopyIsValid(0) Xor Region0CopyIsValid(1)) OrElse
           (Region1CopyIsValid(0) Xor Region1CopyIsValid(1))
    End Function

	Shared Function FixCorruption() As List(Of String)
		Dim changed As Boolean = False

		Dim region0Copy0Valid As Boolean = Region0CopyIsValid(0)
		Dim region0Copy1Valid As Boolean = Region0CopyIsValid(1)

		Dim region1Copy0Valid As Boolean = Region1CopyIsValid(0)
		Dim region1Copy1Valid As Boolean = Region1CopyIsValid(1)

		Dim repairLog As New List(Of String)

		If region0Copy0Valid AndAlso Not region0Copy1Valid Then

			CopyRegion0Copy0ToCopy1()
			IncrementRegion0Copy1CounterFromCopy0()
			changed = True
			repairLog.Add("Region0 Copy1 repaired from Copy0.")


		ElseIf region0Copy1Valid AndAlso Not region0Copy0Valid Then

			CopyRegion0Copy1ToCopy0()
			IncrementRegion0Copy0CounterFromCopy1()
			changed = True
			repairLog.Add("Region0 Copy0 repaired from Copy1.")

		ElseIf Not region0Copy0Valid AndAlso Not region0Copy1Valid Then
			Dim result As DialogResult = MessageBox.Show(
				"Both Region 0 save copies are invalid. Automatic repair is unsafe." & vbCrLf & vbCrLf &
				"Would you like to reset the save data so the figure can load as a fresh/empty save?",
				"Reset save data?",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning
			)

            If result = DialogResult.Yes Then
                ResetSaveDataToEmpty()
                changed = True
                repairLog.Add("Region0 reset to empty save data.")
            Else
                repairLog.Add("Repair aborted by user. No changes made.")
                Return repairLog
            End If
		End If

		If region1Copy0Valid AndAlso Not region1Copy1Valid Then

			CopyRegion1Copy0ToCopy1()
			IncrementRegion1Copy1CounterFromCopy0()
			changed = True
			repairLog.Add("Region1 Copy0 repaired from Copy1.")

		ElseIf region1Copy1Valid AndAlso Not region1Copy0Valid Then

			CopyRegion1Copy1ToCopy0()
			IncrementRegion1Copy0CounterFromCopy1()
			changed = True
			repairLog.Add("Region1 Copy1 repaired from Copy0.")

		ElseIf Not region1Copy0Valid AndAlso Not region1Copy1Valid Then

			Dim result As DialogResult = MessageBox.Show(
				"Both Region 1 save copies are invalid. Automatic repair is unsafe." & vbCrLf & vbCrLf &
				"Would you like to reset the save data so the figure can load as a fresh/empty save?",
				"Reset save data?",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning
			)

			If result = DialogResult.Yes Then
				ResetSaveDataToEmpty()
				changed = True
				repairLog.Add("Region1 reset to empty save data.")
			Else
				repairLog.Add("Repair aborted by user. No changes made.")
				Return repairLog
			End If

		End If

		If changed Then
			'WholeFile(&H89) = IncrementCounter(WholeFile(&H249))

			Checksums()

			WriteCrc(&H8E, CalculateRegion0Type1())
			WriteCrc(&H24E, CalculateRegion1Type1())
		End If

		If Not Region0CopyIsValid(0) Then
			AskResetAfterFailedRepair("Region0 Copy0")
			repairLog.Add("Region0 Copy0 validation failed after repair.")
			Return repairLog
		End If

		If Not Region0CopyIsValid(1) Then
			AskResetAfterFailedRepair("Region0 Copy1")
			repairLog.Add("Region0 Copy1 validation failed after repair.")
			Return repairLog
		End If

		If Not Region1CopyIsValid(0) Then
			AskResetAfterFailedRepair("Region1 Copy0")
			repairLog.Add("Region1 Copy0 validation failed after repair.")
			Return repairLog
		End If

		If Not Region1CopyIsValid(1) Then
			AskResetAfterFailedRepair("Region1 Copy1")
			repairLog.Add("Region1 Copy1 validation failed after repair.")
			Return repairLog
		End If
		Return repairLog
	End Function

#Region " Helper functions "

	Public Shared Function Region0CopyIsValid(ByVal copyNumber As Integer) As Boolean
		Select Case copyNumber

			Case 0
				Return CrcMatches("Region0 Copy0 Type1", &H8E, CalculateRegion0Type1()) AndAlso
				   CrcMatches("Region0 Copy0 Type2", &H8C, CalculateRegion0Type2()) AndAlso
				   CrcMatches("Region0 Copy0 Type3", &H8A, CalculateRegion0Type3())

			Case 1
				Return CrcMatches("Region0 Copy1 Type1", &H24E, CalculateRegion1Type1()) AndAlso
				   CrcMatches("Region0 Copy1 Type2", &H24C, CalculateRegion1Type2()) AndAlso
				   CrcMatches("Region0 Copy1 Type3", &H24A, CalculateRegion1Type3())

			Case Else
				Throw New ArgumentOutOfRangeException(NameOf(copyNumber))

		End Select
	End Function

	Public Shared Function Region1CopyIsValid(ByVal copyNumber As Integer) As Boolean
		Select Case copyNumber
			Case 0
				Return CrcMatches("Region1 Copy0 Type4", &H110, CalculateRegion0Type4())
			Case 1
				Return CrcMatches("Region1 Copy1 Type4", &H2D0, CalculateRegion1Type4())
			Case Else
				Throw New ArgumentOutOfRangeException(NameOf(copyNumber))

		End Select
	End Function

	Private Shared Function CrcMatches(
		ByVal label As String,
		ByVal storedCrcOffset As Integer,
		ByVal calculatedValue As String
	) As Boolean
		Dim matches As Boolean = ReadStoredCrc(storedCrcOffset) = calculatedValue

		If Not matches Then
			Debug.WriteLine(label & " mismatch. Stored=" & ReadStoredCrc(storedCrcOffset) & ", Calculated=" & calculatedValue)
		End If

		Return matches
	End Function

	Public Shared Function ReadStoredCrc(ByVal offset As Integer) As String
		Return WholeFile(offset).ToString("X2") & WholeFile(offset + 1).ToString("X2")
	End Function

	Private Shared Sub WriteCrc(ByVal offset As Integer, ByVal crcHex As String)
		WholeFile(offset) = Convert.ToByte(crcHex.Substring(0, 2), 16)
		WholeFile(offset + 1) = Convert.ToByte(crcHex.Substring(2, 2), 16)
	End Sub

	Public Shared Function IncrementCounter(ByVal counterValue As Byte) As Byte
		Return CByte((CInt(counterValue) + 1) And &HFF)
	End Function

	Public Shared Sub IncrementRegion0Copy1CounterFromCopy0()
		WholeFile(&H249) = IncrementCounter(WholeFile(&H89))
	End Sub

	Public Shared Sub IncrementRegion0Copy0CounterFromCopy1()
		WholeFile(&H89) = IncrementCounter(WholeFile(&H249))
	End Sub

	Public Shared Sub IncrementRegion1Copy1CounterFromCopy0()
		WholeFile(&H2D2) = IncrementCounter(WholeFile(&H112))
	End Sub

	Public Shared Sub IncrementRegion1Copy0CounterFromCopy1()
		WholeFile(&H112) = IncrementCounter(WholeFile(&H2D2))
	End Sub

	Public Shared Sub CopyRegion0Copy0ToCopy1()
		CopyBlock(&H8, &H24)
		CopyBlock(&H9, &H25)
		CopyBlock(&HA, &H26)
		CopyBlock(&HC, &H28)
		CopyBlock(&HD, &H29)
		CopyBlock(&HE, &H2A)
		CopyBlock(&H10, &H2C)
	End Sub

	Public Shared Sub CopyRegion0Copy1ToCopy0()
		CopyBlock(&H24, &H8)
		CopyBlock(&H25, &H9)
		CopyBlock(&H26, &HA)
		CopyBlock(&H28, &HC)
		CopyBlock(&H29, &HD)
		CopyBlock(&H2A, &HE)
		CopyBlock(&H2C, &H10)
	End Sub

	Public Shared Sub CopyRegion1Copy0ToCopy1()
		CopyBlock(&H11, &H2D)
		CopyBlock(&H12, &H2E)
		CopyBlock(&H14, &H30)
		CopyBlock(&H15, &H31)

	End Sub

	Public Shared Sub CopyRegion1Copy1ToCopy0()
		CopyBlock(&H2E, &H12)
		CopyBlock(&H30, &H14)
		CopyBlock(&H31, &H15)
	End Sub

	Private Shared Sub CopyBlock(ByVal sourceBlock As Integer, ByVal destinationBlock As Integer)
		Buffer.BlockCopy(
		WholeFile,
		sourceBlock * &H10,
		WholeFile,
		destinationBlock * &H10,
		&H10
	)
	End Sub

	Private Shared Function AskResetAfterFailedRepair(ByVal failedPart As String) As Boolean
		Dim result As DialogResult = MessageBox.Show(
		"Repair completed, but " & failedPart & " validation still failed." & vbCrLf & vbCrLf &
		"Would you like to reset the save data so the figure can load as a fresh/empty save?",
		"Repair failed",
		MessageBoxButtons.YesNo,
		MessageBoxIcon.Warning
	)

		If result = DialogResult.Yes Then
			ResetSaveDataToEmpty()
			Return True
		End If

		Return False

	End Function

	Private Shared Sub ClearBlock(ByVal blockNumber As Integer)

		Dim offset As Integer = blockNumber * &H10

		For i As Integer = 0 To &HF
			WholeFile(offset + i) = &H0
		Next

	End Sub

	Private Shared Sub ResetSaveDataToEmpty()

		' Region0 Copy0
		ClearBlock(&H8)
		ClearBlock(&H9)
		ClearBlock(&HA)
		ClearBlock(&HC)
		ClearBlock(&HD)
		ClearBlock(&HE)
		ClearBlock(&H10)

		' Region0 Copy1
		ClearBlock(&H24)
		ClearBlock(&H25)
		ClearBlock(&H26)
		ClearBlock(&H28)
		ClearBlock(&H29)
		ClearBlock(&H2A)
		ClearBlock(&H2C)

		' Region1 Copy0
		ClearBlock(&H11)
		ClearBlock(&H12)
		ClearBlock(&H14)
		ClearBlock(&H15)

		' Region1 Copy1
		ClearBlock(&H2D)
		ClearBlock(&H2E)
		ClearBlock(&H30)
		ClearBlock(&H31)

		' Give the two copies different counters.
		WholeFile(&H89) = &H0
		WholeFile(&H249) = &H1

		WholeFile(&H112) = &H0
		WholeFile(&H2D2) = &H1

		Checksums()

		' Force-write CRCs that Checksums may not rewrite correctly.
		WriteCrc(&H110, CalculateRegion0Type4())
		WriteCrc(&H2D0, CalculateRegion1Type4())

		WriteCrc(&H8E, CalculateRegion0Type1())
		WriteCrc(&H24E, CalculateRegion1Type1())

	End Sub

	Private Shared Function IsWholeFileBlockZero(offset As Integer) As Boolean
		For i As Integer = 0 To 15
			If WholeFile(offset + i) <> 0 Then
				Return False
			End If
		Next

		Return True
	End Function

#End Region

#Region " Traps "
	'These may be wrong.
	Public Shared Function CalculateRegion0TypeTrap() As String
		'Trap CRC is Special
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to Resize the Byte Array
		'Is this offsize?
		ReDim Bytes(33)

		Do Until LoopCounter = 32 'Gets 32 Bytes.
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H8D + LoopCounter)
			'Save As
			Counter += 1
			LoopCounter += 1
		Loop
		'Skipping the MiFare Block and getting the last two Bytes
		Dim TwoByte As Integer = 0
		Do Until LoopCounter = 34
			Bytes(Counter) = Buffer.GetByte(WholeFile, &HC0 + TwoByte)
			Counter += 1
			LoopCounter += 1
			TwoByte += 1
		Loop
		Region0TypeTrapCRC = GetCrc().ToUpper

		Return Region0TypeTrapCRC
	End Function
	Public Shared Function CalculateRegion1TypeTrap() As String
		'Trap CRC is Special
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to Resize the Byte Array
		'Is this offsize?
		ReDim Bytes(33)

		Do Until LoopCounter = 32 'Gets 32 Bytes.
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H24D + LoopCounter)
			'Save As
			Counter += 1
			LoopCounter += 1
		Loop
		'Skipping the MiFare Block and getting the last two Bytes
		Dim TwoByte As Integer = 0
		Do Until LoopCounter = 34
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H280 + TwoByte)
			Counter += 1
			LoopCounter += 1
			TwoByte += 1
		Loop
		Region1TypeTrapCRC = GetCrc().ToUpper
		Return Region1TypeTrapCRC
	End Function
#End Region

#Region " Type 4 "
	Public Shared Function CalculateRegion0Type4() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H110) Then
			Return "0000"
		End If

		'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(63)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H110 + LoopCounter)

			Counter += 1
			LoopCounter += 1
		Loop
		'MessageBox.Show(Hex(Bytes(31)))
		LoopCounter = 0
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H140 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'MessageBox.Show(Hex(Bytes(63)))
		'We manually set these two bytes
		Bytes(0) = &H6
		Bytes(1) = &H1
		'Get CRC based on the bytes.
		Region0Type4CRC = GetCrc().ToUpper
		Region0Type4CRC = Region0Type4CRC.Remove(0, 2) & Region0Type4CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region0Type4CRC
	End Function

	Public Shared Function VerifyRegion0Type4()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H110)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion0Type4() Then
			frmMain.picRegion0Type4.BackColor = Color.Red
		Else
			frmMain.picRegion0Type4.BackColor = Color.Green
		End If
		Return ""
	End Function

	Public Shared Function CalculateRegion1Type4() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H2D0) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(63)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H2D0 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop

		LoopCounter = 0
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H300 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'We manually set these two bytes
		Bytes(0) = &H6
		Bytes(1) = &H1
		'Get CRC based on the bytes.
		Region1Type4CRC = GetCrc().ToUpper
		Region1Type4CRC = Region1Type4CRC.Remove(0, 2) & Region1Type4CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region1Type4CRC
	End Function

	Public Shared Function VerifyRegion1Type4()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H2D0)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion1Type4() Then
			frmMain.picRegion1Type4.BackColor = Color.Red
		Else
			frmMain.picRegion1Type4.BackColor = Color.Green
		End If
		Return ""
	End Function
#End Region

#Region " Type 3 "
	Public Shared Function CalculateRegion0Type3() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&HD0) AndAlso
		   IsWholeFileBlockZero(&HE0) AndAlso
		   IsWholeFileBlockZero(&H100) Then
			Return "0000"
		End If      'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(271)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &HD0 + LoopCounter)

			Counter += 1
			LoopCounter += 1
		Loop
		LoopCounter = 0
		Do Until LoopCounter = 16
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H100 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'Get CRC based on the bytes.
		Region0Type3CRC = GetCrc().ToUpper
		Region0Type3CRC = Region0Type3CRC.Remove(0, 2) & Region0Type3CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region0Type3CRC
	End Function

	Public Shared Function VerifyRegion0Type3()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H8A)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion0Type3() Then
			'MessageBox.Show(OldCheckSum & " is Not " & CalculateRegion0Type3())
			frmMain.picRegion0Type3.BackColor = Color.Red
		Else
			frmMain.picRegion0Type3.BackColor = Color.Green
		End If
		Return ""
	End Function

	Public Shared Function CalculateRegion1Type3() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H290) AndAlso
		   IsWholeFileBlockZero(&H2A0) AndAlso
		   IsWholeFileBlockZero(&H2C0) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(271)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H290 + LoopCounter)

			Counter += 1
			LoopCounter += 1
		Loop
		LoopCounter = 0
		Do Until LoopCounter = 16
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H2C0 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'Get CRC based on the bytes.
		Region1Type3CRC = GetCrc().ToUpper
		Region1Type3CRC = Region1Type3CRC.Remove(0, 2) & Region1Type3CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region1Type3CRC
	End Function

	Public Shared Function VerifyRegion1Type3()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H24A)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion1Type3() Then
			'MessageBox.Show(OldCheckSum & " is Not " & CalculateRegion1Type3())
			frmMain.picRegion1Type3.BackColor = Color.Red
		Else
			frmMain.picRegion1Type3.BackColor = Color.Green
		End If
		Return ""
	End Function
#End Region

#Region " Type 2 "
	Public Shared Function CalculateRegion0Type2() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H90) AndAlso
		   IsWholeFileBlockZero(&HA0) AndAlso
		   IsWholeFileBlockZero(&HC0) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(47)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H90 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		LoopCounter = 0
		Do Until LoopCounter = 16
			Bytes(Counter) = Buffer.GetByte(WholeFile, &HC0 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'Get CRC based on the bytes.
		Region0Type2CRC = GetCrc().ToUpper
		Region0Type2CRC = Region0Type2CRC.Remove(0, 2) & Region0Type2CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region0Type2CRC
	End Function

	Public Shared Function VerifyRegion0Type2()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H8C)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion0Type2() Then
			'MessageBox.Show(OldCheckSum & " is Not " & Calculate0Type2())
			frmMain.picRegion0Type2.BackColor = Color.Red
		Else
			frmMain.picRegion0Type2.BackColor = Color.Green
		End If
		Return ""
	End Function

	Public Shared Function CalculateRegion1Type2() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H250) AndAlso
		   IsWholeFileBlockZero(&H260) AndAlso
		   IsWholeFileBlockZero(&H280) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		Dim LoopCounter As Integer = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(47)
		Do Until LoopCounter = 32
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H250 + LoopCounter)

			Counter += 1
			LoopCounter += 1
		Loop
		LoopCounter = 0
		Do Until LoopCounter = 16
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H280 + LoopCounter)
			Counter += 1
			LoopCounter += 1
		Loop
		'Get CRC based on the bytes.
		Region1Type2CRC = GetCrc().ToUpper
		Region1Type2CRC = Region1Type2CRC.Remove(0, 2) & Region1Type2CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region1Type2CRC
	End Function

	Public Shared Function VerifyRegion1Type2()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H24C)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion1Type2() Then
			'MessageBox.Show(OldCheckSum & " is Not " & Calculate1Type2())
			frmMain.picRegion1Type2.BackColor = Color.Red
		Else
			frmMain.picRegion1Type2.BackColor = Color.Green
		End If
		Return ""
	End Function
#End Region

#Region " Type 1 "
	Public Shared Function CalculateRegion0Type1() As String
		' return "0000" if the block is all zeros to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H80) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(15)
		Do Until Counter = 15
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H80 + Counter)
			Counter += 1
		Loop
		'We manually set these two bytes
		Bytes(14) = &H5
		Bytes(15) = &H0
		'Get CRC based on the bytes.
		Region0Type1CRC = GetCrc().ToUpper
		Region0Type1CRC = Region0Type1CRC.Remove(0, 2) & Region0Type1CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region0Type1CRC
	End Function

	Public Shared Function VerifyRegion0Type1()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H8E)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion0Type1() Then
			frmMain.picRegion0Type1.BackColor = Color.Red
		Else
			frmMain.picRegion0Type1.BackColor = Color.Green
		End If
		Return ""
	End Function

	Public Shared Function CalculateRegion1Type1() As String
		'If there's no value, return "0000" to avoid unnecessary calculations
		If IsWholeFileBlockZero(&H240) Then
			Return "0000"
		End If
		'Generate Type 1 Checksum
		Counter = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(15)
		Do Until Counter = 15
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H240 + Counter)
			Counter += 1
		Loop
		'We manually set these two bytes
		Bytes(14) = &H5
		Bytes(15) = &H0
		'Get CRC based on the bytes.
		Region1Type1CRC = GetCrc().ToUpper
		Region1Type1CRC = Region1Type1CRC.Remove(0, 2) & Region1Type1CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region1Type1CRC
	End Function

	Public Shared Function VerifyRegion1Type1()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H24E)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateRegion1Type1() Then
			frmMain.picRegion1Type1.BackColor = Color.Red
		Else
			frmMain.picRegion1Type1.BackColor = Color.Green
		End If
		Return ""
	End Function
#End Region

#Region " Type 0 "
	Public Shared Sub GenerateNewSerial()
		Dim Serial(3) As Byte
		Dim rnd As Random = New Random()

		rnd.NextBytes(Serial)
		WholeFile(0) = Serial(0)
		WholeFile(1) = Serial(1)
		WholeFile(2) = Serial(2)
		WholeFile(3) = Serial(3)

	End Sub
	Public Shared Sub CalculateSerialXOR()
		'Serial is first four bytes, and the XOR of them at Byte 5 0x4
		Dim Serial(3) As Byte
		Serial(0) = WholeFile(&H0)
		Serial(1) = WholeFile(&H1)
		Serial(2) = WholeFile(&H2)
		Serial(3) = WholeFile(&H3)
		Dim SerialXOR(0) As Byte
		SerialXOR(0) = Serial(0) Xor Serial(1) Xor Serial(2) Xor Serial(3)
		WholeFile(&H4) = SerialXOR(0)
	End Sub
	Public Shared Sub VerifySerialXOR()
		'This generally should be good.
		ReDim Bytes(3)
		Counter = 0
		Do Until Counter = 4
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H0 + Counter)
			Counter += 1
		Loop
		Dim SerialXOR(0) As Byte
		SerialXOR(0) = Bytes(0) Xor Bytes(1) Xor Bytes(2) Xor Bytes(3)
		Dim XORValue As Byte = Buffer.GetByte(WholeFile, &H0 + Counter)
		If SerialXOR(0) = XORValue Then
			frmMain.picSerial.BackColor = Color.Green
		Else
			frmMain.picSerial.BackColor = Color.Red
		End If
	End Sub
	Public Shared Function CalculateType0() As String
		'Generate Type 0 Checksum
		'Read in Thirty Bytes.  Which gives us the headers, and not the checksum.
		Counter = 0
		'We ReDim to resize our Bytes Array
		ReDim Bytes(29)
		Do Until Counter = 30
			Bytes(Counter) = Buffer.GetByte(WholeFile, &H0 + Counter)
			Counter += 1
		Loop
		'Get CRC based on the bytes.
		Region0Type0CRC = GetCrc().ToUpper
		Region0Type0CRC = Region0Type0CRC.Remove(0, 2) & Region0Type0CRC.Remove(2, 2)
		'Give back our Checksum
		Return Region0Type0CRC
	End Function

	Public Shared Function VerifyRegion0Type0()
		Dim OldCheckSum As String
		OldCheckSum = ReadStoredCrc(&H1E)
		'Now I need to get the Checksum
		If OldCheckSum <> CalculateType0() Then
			frmMain.picHeader.BackColor = Color.Red
		Else
			frmMain.picHeader.BackColor = Color.Green
		End If
		Return ""
	End Function
#End Region
End Class