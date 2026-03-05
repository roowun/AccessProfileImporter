import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import FileUpload from './FileUpload';
import * as excelParser from '../utils/excelParser';

vi.mock('../utils/excelParser', () => ({
  parseExcelFile: vi.fn()
}));

describe('FileUpload', () => {
  beforeEach(() => {
    vi.resetAllMocks();
    vi.stubGlobal('fetch', vi.fn());
  });

  it('renders the upload component', () => {
    render(<FileUpload />);
    expect(screen.getByText(/Upload Excel File/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /Upload/i })).toBeInTheDocument();
  });

  it('displays detailed success message with added and updated counts', async () => {
    // Arrange
    const dtos = [{ name: 'Test', profileId: 'P1' }];
    (excelParser.parseExcelFile as any).mockResolvedValue(dtos);
    
    const mockResponse = {
      ok: true,
      json: () => Promise.resolve({
        addedCount: 5,
        updatedCount: 3,
        message: 'Import completed.'
      })
    };
    (global.fetch as any).mockResolvedValue(mockResponse);

    render(<FileUpload />);
    
    // Simulate file selection
    const file = new File(['dummy content'], 'test.xlsx', { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
    const input = document.querySelector('input[type="file"]');
    fireEvent.change(input!, { target: { files: [file] } });

    // Act
    const uploadButton = screen.getByRole('button', { name: /Upload/i });
    fireEvent.click(uploadButton);

    // Assert
    await waitFor(() => {
      expect(screen.getByText(/Successfully uploaded! Added: 5, Updated: 3/i)).toBeInTheDocument();
    });
  });
});
