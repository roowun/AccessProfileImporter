import React, { useState } from 'react';
import { generateExcelFile } from '../utils/excelGenerator';

const DownloadDashboard: React.FC = () => {
  const [isDownloading, setIsDownloading] = useState<boolean>(false);
  const [error, setError] = useState<string>('');
  const [success, setSuccess] = useState<string>('');

  const handleDownload = async () => {
    setIsDownloading(true);
    setError('');
    setSuccess('');

    try {
      const response = await fetch('/api/profiles/download');
      
      if (response.ok) {
        const dtos = await response.json();
        
        if (dtos.length === 0) {
          setError('No profiles found to download.');
          setIsDownloading(false);
          return;
        }

        const buffer = await generateExcelFile(dtos);
        const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'Profiles.xlsx';
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(url);
        
        setSuccess('Excel file generated and download started!');
      } else {
        const errorText = await response.text();
        setError(`Download failed: ${errorText}`);
      }
    } catch (err) {
      setError(`Error: ${err instanceof Error ? err.message : 'Unknown error'}`);
    } finally {
      setIsDownloading(false);
    }
  };

  return (
    <div style={{ padding: '20px', border: '1px solid #ccc', borderRadius: '8px' }}>
      <h3>Dashboard & Export</h3>
      <p>Download the current set of profiles as an Excel file.</p>
      <div style={{ marginBottom: '10px' }}>
        <button 
          onClick={handleDownload} 
          disabled={isDownloading}
          style={{ 
            padding: '10px 20px', 
            backgroundColor: isDownloading ? '#6c757d' : '#28a745', 
            color: 'white', 
            border: 'none', 
            borderRadius: '4px',
            cursor: isDownloading ? 'not-allowed' : 'pointer',
            fontSize: '16px'
          }}
        >
          {isDownloading ? (
            <span>
              <span className="spinner" style={{ marginRight: '8px' }}>⏳</span>
              Preparing Download...
            </span>
          ) : 'Download Current Profiles'}
        </button>
      </div>
      {error && (
        <div style={{ 
          marginTop: '15px', 
          padding: '10px', 
          borderRadius: '4px',
          backgroundColor: '#f8d7da',
          color: '#721c24',
          border: '1px solid #f5c6cb'
        }}>
          {error}
        </div>
      )}
      {success && (
        <div style={{ 
          marginTop: '15px', 
          padding: '10px', 
          borderRadius: '4px',
          backgroundColor: '#d4edda',
          color: '#155724',
          border: '1px solid #c3e6cb'
        }}>
          {success}
        </div>
      )}
    </div>
  );
};

export default DownloadDashboard;
