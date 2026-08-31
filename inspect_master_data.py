from openpyxl import load_workbook
from pathlib import Path

path = Path(r'c:/Users/myagmarsuren.n/OneDrive - monos/Тайлангууд/AI хичээл/report/Тээврийн бүртгэл 2025 10сар 3.xlsx')
print('EXISTS:', path.exists())
wb = load_workbook(path, data_only=True)
print('SHEETS:', wb.sheetnames)
for name in wb.sheetnames:
    ws = wb[name]
    print(f'\nSHEET: {name} | ROWS: {ws.max_row} | COLS: {ws.max_column}')
    for row in ws.iter_rows(min_row=1, max_row=min(ws.max_row, 12), values_only=True):
        print(row)
