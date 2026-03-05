import { describe, it, expect } from 'vitest';
import { generateExcelFile } from './excelGenerator';
import type { ProfileExcelDto } from '../types';
import ExcelJS from 'exceljs';

describe('excelGenerator', () => {
  it('should generate a valid Excel buffer from DTOs', async () => {
    const dtos: ProfileExcelDto[] = [
      { id: 1, name: 'Test Name', description: 'Test Desc', profileId: 'P-001' }
    ];
    
    const buffer = await generateExcelFile(dtos);
    
    expect(buffer).toBeDefined();
    expect(buffer.byteLength).toBeGreaterThan(0);
    
    const workbook = new ExcelJS.Workbook();
    await workbook.xlsx.load(buffer);
    const worksheet = workbook.getWorksheet('Profiles');
    
    expect(worksheet).toBeDefined();
    const row2 = worksheet!.getRow(2);
    expect(row2.getCell(1).value).toBe(1);
    expect(row2.getCell(2).value).toBe('Test Name');
    expect(row2.getCell(3).value).toBe('Test Desc');
    expect(row2.getCell(4).value).toBe('P-001');
  });
});
