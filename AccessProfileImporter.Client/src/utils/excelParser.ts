import ExcelJS from 'exceljs';
import type { ProfileExcelDto } from '../types';

export const parseExcelFile = async (data: Buffer | ArrayBuffer): Promise<ProfileExcelDto[]> => {
  const workbook = new ExcelJS.Workbook();
  await workbook.xlsx.load(data);
  
  const worksheet = workbook.getWorksheet(1);
  if (!worksheet) return [];
  
  const profiles: ProfileExcelDto[] = [];
  
  worksheet.eachRow((row, rowNumber) => {
    // Skip header row
    if (rowNumber === 1) return;
    
    const id = row.getCell(1).value;
    const name = row.getCell(2).value;
    const description = row.getCell(3).value;
    const profileId = row.getCell(4).value;
    
    profiles.push({
      id: typeof id === 'number' ? id : (typeof id === 'string' ? parseInt(id) : undefined),
      name: name?.toString() || '',
      description: description?.toString() || '',
      profileId: profileId?.toString() || ''
    });
  });
  
  return profiles;
};
