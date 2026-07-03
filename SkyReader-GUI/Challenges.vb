Imports SkyReader_GUI.FigureIO
Public Class Challenges
	Shared Sub GetChallenges()
		Dim HeroicChallengesRegion0(3) As Byte
		Dim HeroicChallengesValueRegion0 As Double
		Dim HeroicChallengesRegion1(3) As Byte
		Dim HeroicChallengesValueRegion1 As Double

		Dim Counter As Integer = 0
		Do Until Counter = 4
			HeroicChallengesRegion0(Counter) = WholeFile(&HD6 + Counter)
			Counter += 1
		Loop
		Try
			HeroicChallengesValueRegion0 = BitConverter.ToUInt32(HeroicChallengesRegion0, 0)
		Catch ex As Exception
			HeroicChallengesRegion0(0) = 0
			HeroicChallengesRegion0(1) = 0
			HeroicChallengesRegion0(2) = 0
			HeroicChallengesRegion0(3) = 0
		End Try
		Counter = 0
		Do Until Counter = 4
			HeroicChallengesRegion1(Counter) = WholeFile(&H296 + Counter)
			Counter += 1
		Loop
		Try
			HeroicChallengesValueRegion1 = BitConverter.ToUInt32(HeroicChallengesRegion1, 0)
		Catch ex As Exception
			HeroicChallengesRegion1(0) = 0
			HeroicChallengesRegion1(1) = 0
			HeroicChallengesRegion1(2) = 0
			HeroicChallengesRegion1(3) = 0
		End Try

		If HeroicChallengesValueRegion0 > 4294967295 Then
			HeroicChallengesValueRegion0 = 4294967295
		End If
		If HeroicChallengesValueRegion1 > 4294967295 Then
			HeroicChallengesValueRegion1 = 4294967295
		End If

		If Figures.UseRegion0() Then
			frmMain.numHeroicChallenges.Value = HeroicChallengesValueRegion0
		Else
			frmMain.numHeroicChallenges.Value = HeroicChallengesValueRegion1
		End If

	End Sub
	Shared Sub WriteChallenges()
		Dim intHeroicChallenges As Long = frmMain.numHeroicChallenges.Value
		Dim HeroicChallenges As Byte() = BitConverter.GetBytes(intHeroicChallenges)

		Dim Counter As Integer = 0

		'ReCheck this write

		Do Until Counter = 4
			WholeFile(&HD6 + Counter) = HeroicChallenges(Counter)
			Counter += 1
		Loop

		Counter = 0
		Do Until Counter = 4
			WholeFile(&H296 + Counter) = HeroicChallenges(Counter)
			Counter += 1
		Loop

	End Sub
End Class
