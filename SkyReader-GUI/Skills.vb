Imports SkyReader_GUI.FigureIO
Public Class Skills
	Shared Sub GetSkillPath()
		Dim SkillPathRegion0(1) As Byte
		Dim SkillPathRegion1(1) As Byte

		SkillPathRegion0(0) = WholeFile(&H90)
		SkillPathRegion0(1) = WholeFile(&H91)

		SkillPathRegion1(0) = WholeFile(&H250)
		SkillPathRegion1(1) = WholeFile(&H251)

		If Figures.UseRegion0() Then
			If SkillPathRegion0(0) = &HFD Then
				frmMain.radLeft.Checked = True
			ElseIf SkillPathRegion0(0) = &HFF Then
				frmMain.radRight.Checked = True
			Else
				frmMain.radNone.Checked = True
			End If
		Else
			If SkillPathRegion1(0) = &HFD Then
				frmMain.radLeft.Checked = True
			ElseIf SkillPathRegion1(0) = &HFF Then
				frmMain.radRight.Checked = True
			Else
				frmMain.radNone.Checked = True
			End If
		End If
	End Sub

	Shared Sub WriteSkillPath()
		Dim SkillPath(1) As Byte
		'To Set the Skill Path to the Left it's, "FD 03"
		'To set the Skill Path to the Right it's "FF 03"
		If frmMain.radLeft.Checked = True Then
			SkillPath(0) = &HFD
			SkillPath(1) = &H3
		ElseIf frmMain.radRight.Checked = True Then
			SkillPath(0) = &HFF
			SkillPath(1) = &H3
		ElseIf frmMain.radNone.Checked = True Then
			SkillPath(0) = &H0
			SkillPath(1) = &HC
		End If

		'If Region0 > Region1 Then
		'Region 0 Skill Path
		WholeFile(&H90) = SkillPath(0)
		WholeFile(&H91) = SkillPath(1)
		'ElseIf Region1 > Region0 Then
		'Region 1 Skill Path
		WholeFile(&H250) = SkillPath(0)
		WholeFile(&H251) = SkillPath(1)
		'ElseIf Region0 = Region1 Then
		'Region 0 Skill Path
		'WholeFile(&H90) = SkillPath(0)
		'WholeFile(&H91) = SkillPath(1)
		'End If
	End Sub
End Class
