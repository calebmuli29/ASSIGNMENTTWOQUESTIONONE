Public Class Form1

    ' Array must be here at class level so all procedures can use it
    Dim sales(9) As Double ' Array for 10 salespersons

        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            GetSalesData()
        End Sub

        Private Sub GetSalesData()
            lstSales.Items.Clear()
            For i As Integer = 0 To 9
                Dim input As String = ""
                Do
                    input = InputBox("Enter sales figure for Salesperson " & (i + 1))
                    If input = "" Then
                        MessageBox.Show("Data entry cancelled")
                        Exit Sub ' user cancelled
                    End If
                Loop Until IsNumeric(input) AndAlso CDbl(input) >= 0

                sales(i) = CDbl(input)
                lstSales.Items.Add("Salesperson " & (i + 1) & ": " & sales(i).ToString("C2"))
            Next
        End Sub

        Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
            Dim total As Double = 0
            Dim highest As Double = sales(0)
            Dim lowest As Double = sales(0)
            Dim highestIndex As Integer = 0

            For i As Integer = 0 To 9
                total += sales(i)

                If sales(i) > highest Then
                    highest = sales(i)
                    highestIndex = i
                End If

                If sales(i) < lowest Then
                    lowest = sales(i)
                End If
            Next

            Dim average As Double = total / 10

            lblResults.Text = "Total Sales: " & total.ToString("C2") & vbCrLf &
                          "Average Sales: " & average.ToString("C2") & vbCrLf &
                          "Highest Sales: " & highest.ToString("C2") & vbCrLf &
                          "Lowest Sales: " & lowest.ToString("C2") & vbCrLf &
                          "Top Salesperson: Salesperson " & (highestIndex + 1)
        End Sub
    End Class

