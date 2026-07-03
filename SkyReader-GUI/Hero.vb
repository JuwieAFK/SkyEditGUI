Imports SkyReader_GUI.FigureIO
Public Class Hero
	Shared Sub GetHero()
		Dim HeroRegion0(1) As Byte
		Dim HeroValueRegion0 As Double
		Dim HeroRegion1(1) As Byte
		Dim HeroValueRegion1 As Double


		HeroRegion0(0) = WholeFile(&HDA)
		HeroRegion0(1) = WholeFile(&HDB)
		HeroRegion1(0) = WholeFile(&H29A)
		HeroRegion1(1) = WholeFile(&H29B)

		Try
			HeroValueRegion0 = BitConverter.ToInt16(HeroRegion0, 0)
		Catch ex As Exception
			HeroValueRegion0 = 0
		End Try
		Try
			HeroValueRegion1 = BitConverter.ToInt16(HeroRegion1, 0)
		Catch ex As Exception
			HeroValueRegion1 = 0
		End Try
		If HeroValueRegion0 > 100 Then
			HeroValueRegion0 = 100
		End If
		If HeroValueRegion1 > 100 Then
			HeroValueRegion1 = 100
		End If
		Try
			If Figures.UseRegion0() Then
				frmMain.numHero.Value = CDec(HeroValueRegion0)
			Else
				frmMain.numHero.Value = CDec(HeroValueRegion1)
			End If
		Catch ex As Exception
			frmMain.numHero.Value = 0
		End Try


	End Sub

	Shared Sub WriteHero()
		Dim intHero As Integer = frmMain.numHero.Value
		Dim Hero As Byte() = BitConverter.GetBytes(intHero)
		WholeFile(&HDA) = Hero(0)
		WholeFile(&HDB) = 0
		WholeFile(&H29A) = Hero(0)
		WholeFile(&H29B) = 0
	End Sub
End Class