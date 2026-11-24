Imports System.Windows.Forms

Public Module CapacitySelectionControls
    Public Function GetSelectedValues(comboBoxes As ComboBox()) As String()
        Dim selectedValues(comboBoxes.Length - 1) As String

        For index = 0 To comboBoxes.Length - 1
            selectedValues(index) = comboBoxes(index).Text
        Next

        Return selectedValues
    End Function
End Module
