import { describe, it, expect } from 'vitest';
import { parseExcelFile } from './excelParser';
import ExcelJS from 'exceljs';

describe('excelParser', () => {
  it('should parse a valid Excel buffer into DTOs', async () => {
    const workbook = new ExcelJS.Workbook();
    const worksheet = workbook.addWorksheet('Profiles');
    
    // Add header
    worksheet.addRow(['Id', 'Name', 'Description', 'ProfileId']);
    
    // Add data
    worksheet.addRow([1, 'Test Name', 'Test Desc', 'P-001']);
    
    const buffer = await workbook.xlsx.writeBuffer();
    
    const result = await parseExcelFile(buffer as Buffer);
    
    expect(result).toHaveLength(1);
    expect(result[0]).toEqual({
      id: 1,
      name: 'Test Name',
      description: 'Test Desc',
      profileId: 'P-001'
    });
  });

  it('should return an empty array if the sheet is empty', async () => {
    const workbook = new ExcelJS.Workbook();
    workbook.addWorksheet('Profiles');
    const buffer = await workbook.xlsx.writeBuffer();
    
    const result = await parseExcelFile(buffer as Buffer);
    expect(result).toHaveLength(0);
  });
});
