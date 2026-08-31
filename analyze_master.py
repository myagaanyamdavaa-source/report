import openpyxl
from pathlib import Path

# Use a temporary ASCII-only path to avoid Windows unicode path issues during execution.
path = Path('c:/temp/report.xlsx')
wb = openpyxl.load_workbook(path, data_only=True)
print('SHEETS:', wb.sheetnames)
ws = wb['Мастер дата']
print('ROWS:', ws.max_row)
print('COLS:', ws.max_column)
print('HEADER:')
print([cell.value for cell in ws[1]])
for i in range(2, min(ws.max_row, 12) + 1):
    print(f'ROW {i}:', [cell.value for cell in ws[i]])
