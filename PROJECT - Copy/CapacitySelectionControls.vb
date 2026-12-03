' Small shared helper for reading selected part sizes from drop-down boxes.
Imports System.Windows.Forms

Public Module CapacitySelectionControls
    ''' Purpose: Copies the chosen values from capacity boxes into a simple list. Add and Edit forms use it for RAM and drive sizes.
    Public Function GetSelectedValues(comboBoxes As ComboBox()) As String()
        Dim selectedValues(comboBoxes.Length - 1) As String

        For index = 0 To comboBoxes.Length - 1
            selectedValues(index) = comboBoxes(index).Text
        Next

        Return selectedValues
    End Function
End Module
