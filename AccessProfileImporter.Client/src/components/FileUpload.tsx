import React, { useState } from 'react';
import { parseExcelFile } from '../utils/excelParser';

const FileUpload: React.FC = () => {
  const [file, setFile] = useState<File | null>(null);
  const [status, setStatus] = useState<string>('');
  const [isUploading, setIsUploading] = useState<boolean>(false);

  const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    if (event.target.files && event.target.files.length > 0) {
      setFile(event.target.files[0]);
    }
  };

  const handleUpload = async () => {
    if (!file) {
      setStatus('Please select a file first.');
      return;
    }

    setIsUploading(true);
    setStatus('Parsing Excel file...');

    try {
      const buffer = await file.arrayBuffer();
      const dtos = await parseExcelFile(buffer);

      if (dtos.length === 0) {
        setStatus('No valid data found in the Excel file.');
        setIsUploading(false);
        return;
      }

      // Basic client-side validation
      const invalidRows = dtos.filter(d => !d.name || !d.profileId);
      if (invalidRows.length > 0) {
        setStatus(`Validation failed: ${invalidRows.length} rows are missing required fields (Name or ProfileId).`);
        setIsUploading(false);
        return;
      }

      setStatus('Uploading data...');

      const response = await fetch('/api/profiles/upload', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(dtos),
      });

      if (response.ok) {
        const result = await response.json();
        setStatus(`Successfully uploaded! Added: ${result.addedCount}, Updated: ${result.updatedCount}`);
      } else {
        const error = await response.text();
        setStatus(`Upload failed: ${error}`);
      }
    } catch (error) {
      setStatus(`Error: ${error instanceof Error ? error.message : 'Unknown error'}`);
    } finally {
      setIsUploading(false);
    }
  };

  return (
    <div style={{ padding: '20px', border: '1px solid #ccc', borderRadius: '8px', marginBottom: '20px' }}>
      <h3>Upload Excel File</h3>
      <p>Please upload an .xlsx file with columns: Id, Name, Description, ProfileId</p>
      <input type="file" accept=".xlsx" onChange={handleFileChange} />
      <button 
        onClick={handleUpload} 
        disabled={isUploading || !file} 
        style={{ 
          marginLeft: '10px', 
          padding: '8px 16px', 
          backgroundColor: '#007bff', 
          color: 'white', 
          border: 'none', 
          borderRadius: '4px',
          cursor: isUploading || !file ? 'not-allowed' : 'pointer'
        }}
      >
        {isUploading ? 'Uploading...' : 'Upload'}
      </button>
      {status && (
        <div style={{ 
          marginTop: '15px', 
          padding: '10px', 
          borderRadius: '4px',
          backgroundColor: status.includes('failed') || status.includes('Error') ? '#f8d7da' : '#d4edda',
          color: status.includes('failed') || status.includes('Error') ? '#721c24' : '#155724',
          border: `1px solid ${status.includes('failed') || status.includes('Error') ? '#f5c6cb' : '#c3e6cb'}`
        }}>
          {status}
        </div>
      )}
    </div>
  );
};

export default FileUpload;
