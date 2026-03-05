import ExcelJS from 'exceljs';
import type { ProfileExcelDto } from '../types';

export const generateExcelFile = async (dtos: ProfileExcelDto[]): Promise<ArrayBuffer> => {
  const workbook = new ExcelJS.Workbook();
  const worksheet = workbook.addWorksheet('Profiles');
  
  worksheet.columns = [
    { header: 'Id', key: 'id' },
    { header: 'Name', key: 'name' },
    { header: 'Description', key: 'description' },
    { header: 'ProfileId', key: 'profileId' }
  ];
  
  dtos.forEach(dto => {
    worksheet.addRow(dto);
  });
  
  return await workbook.xlsx.writeBuffer();
};
