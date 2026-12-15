Option Strict On
Imports System.Globalization
Imports System.Text

''' <summary>
''' Builds a test pattern for tuning the drag knife's Tool Diameter (swivel compensation).
''' Every shape is a plain outline, so it is cut exactly as drawn:
''' - squares (3, 5, 10, 20 mm): corners show whether the swivel is right, and the 20 mm square checks overall size
''' - triangles with 15° to 90° tips: sharp points show over- or under-compensation first
''' - circles (3, 5, 10 mm) and a star: curves and alternating sharp inner/outer corners
''' - slots (1, 2, 3 mm wide): narrow features where the blade swivels 180°
''' Too little compensation rounds corners off; too much leaves loops or notches at them.
''' </summary>
Public Module DragKnifeCalibrationPattern

    Public Const Name As String = "Drag Knife Calibration"

    ''' <summary>Distance from the bed's left and front edges when it is placed automatically (mm).</summary>
    Public Const EdgeMargin As Double = 15

    Private Const Gap As Double = 6
    Private Const StrokeWidth As Double = 0.2

    Public ReadOnly Property Width As Double = 96
    Public ReadOnly Property Height As Double = 67

    Public Function BuildDocument() As Svg.SvgDocument
        Return Svg.SvgDocument.FromSvg(Of Svg.SvgDocument)(BuildSvg())
    End Function

    ''' <summary>Top-left canvas position that puts the pattern EdgeMargin mm in from the bed's left and front (bottom) edges.</summary>
    Public Function DefaultPosition(bedHeight As Double) As Point
        Return New Point(EdgeMargin, Math.Max(0, bedHeight - EdgeMargin - Height))
    End Function

    Public Function BuildSvg() As String
        Dim sb As New StringBuilder()
        sb.Append($"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{F(Width)}mm"" height=""{F(Height)}mm"" viewBox=""0 0 {F(Width)} {F(Height)}"">")
        sb.Append($"<g fill=""none"" stroke=""#000000"" stroke-width=""{F(StrokeWidth)}"">")

        ' Row 1: squares, bottom-aligned at y = 20
        Dim x = 0.0
        For Each size In {3.0, 5.0, 10.0, 20.0}
            sb.Append(Rect(x, 20 - size, size, size))
            x += size + Gap
        Next

        ' Row 2: isosceles triangles pointing up, 15 mm tall, tip angles 15° to 90°
        Const triTop As Double = 26, triHeight As Double = 15
        x = 0
        For Each tipAngle In {15.0, 30.0, 45.0, 60.0, 90.0}
            Dim halfBase = triHeight * Math.Tan(tipAngle * Math.PI / 360)
            sb.Append(Polygon({x + halfBase, triTop, x + 2 * halfBase, triTop + triHeight, x, triTop + triHeight}))
            x += 2 * halfBase + Gap
        Next

        ' Row 3: circles and a star centred on y = 57, then slots
        Const rowCentre As Double = 57
        x = 0
        For Each diameter In {3.0, 5.0, 10.0}
            sb.Append($"<circle cx=""{F(x + diameter / 2)}"" cy=""{F(rowCentre)}"" r=""{F(diameter / 2)}"" />")
            x += diameter + Gap
        Next

        Const starOuter As Double = 10, starInner As Double = 4
        Dim starCx = x + starOuter * Math.Cos(Math.PI / 10)
        Dim starPoints As New List(Of Double)
        For i = 0 To 9
            Dim r = If(i Mod 2 = 0, starOuter, starInner)
            Dim a = -Math.PI / 2 + i * Math.PI / 5
            starPoints.Add(starCx + r * Math.Cos(a))
            starPoints.Add(rowCentre + 1 + r * Math.Sin(a))
        Next
        sb.Append(Polygon(starPoints))
        x = starCx + starOuter * Math.Cos(Math.PI / 10) + Gap

        For Each slotWidth In {1.0, 2.0, 3.0}
            sb.Append(Rect(x, rowCentre - 10, slotWidth, 20))
            x += slotWidth + Gap
        Next

        sb.Append("</g></svg>")
        Return sb.ToString()
    End Function

    Private Function Rect(x As Double, y As Double, w As Double, h As Double) As String
        Return $"<rect x=""{F(x)}"" y=""{F(y)}"" width=""{F(w)}"" height=""{F(h)}"" />"
    End Function

    Private Function Polygon(coordinates As IEnumerable(Of Double)) As String
        Dim values = coordinates.ToList()
        Dim pairs = Enumerable.Range(0, values.Count \ 2).Select(Function(i) $"{F(values(2 * i))},{F(values(2 * i + 1))}")
        Return $"<polygon points=""{String.Join(" ", pairs)}"" />"
    End Function

    Private Function F(value As Double) As String
        Return value.ToString("0.###", CultureInfo.InvariantCulture)
    End Function

End Module
